import sys

def remove_duplicates_and_chars(input_file, output_file, chars_to_remove):
    """
    Reads a text file, removes duplicate lines (preserving order),
    removes specified characters, and writes the result to a new file.
    """
    seen = set()
    unique_lines = []

    with open(input_file, 'r', encoding='utf-8') as f_in:
        for line in f_in:
            # Strip trailing newline for duplicate check
            stripped = line.rstrip('\n\r')
            if stripped not in seen:
                seen.add(stripped)
                unique_lines.append(line)  # keep original line with newline

    # Remove specified characters from each line
    cleaned_lines = [
        ''.join(c for c in line if c not in chars_to_remove)
        for line in unique_lines
    ]

    with open(output_file, 'w', encoding='utf-8') as f_out:
        for line in cleaned_lines:
            f_out.write(line)

    print(f"Processed {len(unique_lines)} unique lines, removed {len(chars_to_remove)} characters.")

# Example usage:
if __name__ == "__main__":
    input_path = "input.txt"
    output_path = "output.txt"
    # Example: remove spaces, tabs, and newlines (newlines handled separately)
    chars_to_remove = " \t"

    remove_duplicates_and_chars(input_path, output_path, chars_to_remove)
