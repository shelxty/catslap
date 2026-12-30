import mido  # reads MIDI files

notes = []  # [time, note number] pairs
time = 0  # seconds so far
for msg in mido.MidiFile("all_major_seventh_midi.mid"):  # every MIDI message, in order
    time += msg.time  # seconds since the previous message
    if msg.type == "note_on" and msg.velocity >= 45:  # a note starting, not too faint
        n = msg.note  # its note number
        in_song = 1.9 <= time <= 46.8  # skip the intro and the ending
        in_melody = 67 <= n <= 81 or (62 <= n < 67 and 22.9 <= time <= 26)  # one passage dips lower
        if in_song and in_melody:  # keep likely melody notes
            if notes and time - notes[-1][0] < 0.12:  # starts almost with the last one?
                notes[-1][1] = max(notes[-1][1], n)  # keep the higher note
            else:  # otherwise it's a new note
                notes.append([time, n])  # store it

spaced = []  # notes that are far enough apart
for t, n in notes:
    # compare the times as they'll appear in the JSON (2 decimal places)
    if not spaced or round(round(t, 2) - round(spaced[-1][0], 2), 2) >= 0.35:
        spaced.append([t, n])  # keep it; otherwise it's dropped
notes = spaced

lines = [f"  [{t:.2f}, {n - 67}]" for t, n in notes]  # [time, semitones from G]
# N - 67 GUYS OMG OMG OGM OGMOGM OGM OGM 67 67676767676767 67767676767676767 67 6767 676776677676 
with open("saseendran_full_melody.json", "w") as f:  # create the output file
    f.write("[\n" + ",\n".join(lines) + "\n]\n")  # save as JSON