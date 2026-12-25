"""Remove duplicate values and unwanted characters from a text file."""

# okay icl for this i did use ai because i couldnt be bothered lolz
# this is just for convenience to remvoe duplicates and custom characters from the timestamps that i exported from audacity
# becuase it was taking so long to remove each duplicate by hand yk

# oh also it changes the timestamps to all be a set number apart
# so like you can't have a timestamp of 3.13 and then 3.14; it has to be 0.3 apart (3.13, and the next timestamp must be 3.43 or higher yk)

from decimal import Decimal

# ---- SETTINGS: edit these ----
INPUT_FILE = "CarolOfTheBellsBeatTimestamps2.txt"    # the file to clean
OUTPUT_FILE = "CarolOfTheBellsBeatTimestamps3.txt"  # the cleaned copy (the original isn't changed)

# Text to delete. Each item can be one character or a longer string.
# Examples: " " is a space, "\t" is a tab.
REMOVE = ["B"]

# Smallest allowed gap between one kept number and the next
MIN_GAP = Decimal("0.3")
# ------------------------------


def clean_line(line):
    """Drop repeated values within a line, then delete the REMOVE items."""
    # Split the line into columns at any spaces or tabs
    fields = line.split()

    # dict.fromkeys keeps the first copy of each value, in the original order
    unique_fields = dict.fromkeys(fields)

    # Put the columns back together, separated by tabs
    result = "\t".join(unique_fields)

    # Delete each unwanted character or string
    for item in REMOVE:
        result = result.replace(item, "")

    # Trim any leftover tabs or spaces at the ends
    return result.strip()


def space_out(lines):
    """Keep a line only if its number is MIN_GAP or more from the last kept one."""
    # Pair each non-empty line with its first column, read as a number
    numbered = [(Decimal(line.split()[0]), line) for line in lines if line.strip()]

    # Sort from smallest to largest number
    numbered.sort(key=lambda pair: pair[0])

    kept = []
    last = None  # the most recent number we kept
    for number, line in numbered:
        if last is None or number - last >= MIN_GAP:
            kept.append(line)
            last = number
    return kept


def main():
    # Read the whole file as a list of lines
    with open(INPUT_FILE, "r", encoding="utf-8-sig") as f:
        lines = f.read().splitlines()

    # Apply the spacing rule first, while the columns are still intact,
    # then clean every line that survived
    cleaned = [clean_line(line) for line in space_out(lines)]

    # Remove repeated lines (keeping order) and empty lines
    unique_lines = [line for line in dict.fromkeys(cleaned) if line]

    # Save the result, one entry per line, each followed by a comma
    with open(OUTPUT_FILE, "w", encoding="utf-8") as f:
        f.writelines(line + ",\n" for line in unique_lines)

    print(f"Read {len(lines)} lines, wrote {len(unique_lines)} to {OUTPUT_FILE}")


# Only run when the script is executed directly
if __name__ == "__main__":
    main()