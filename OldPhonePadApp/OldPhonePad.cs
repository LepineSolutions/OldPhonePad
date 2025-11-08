using System.Text;

namespace OldPhonePadApp;

public class OldPhonePad
{
    // Map the keys with their corresponding letters
    private static readonly Dictionary<char, string> keypadMap = new()
    {
        { '0', " " },
        { '1', "&'" },
        { '2', "ABC" },
        { '3', "DEF" },
        { '4', "GHI" },
        { '5', "JKL" },
        { '6', "MNO" },
        { '7', "PQRS" },
        { '8', "TUV" },
        { '9', "WXYZ" }
    };

    /// <summary>
    /// Validates user input. Throws an ArgumentException if invalid.
    /// </summary>
    public static void ValidateInput(string input)
    {
        if (string.IsNullOrEmpty(input))
            throw new ArgumentException("Input cannot be null or empty.");

        if (input[^1] != '#')
            throw new ArgumentException("Input must end with '#' to indicate sending the message.");
    }

    /// <summary>
    /// Converts old phone keypad input into text output.
    /// </summary>
    public static string OldPhonePadInput(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        StringBuilder result = new();
        StringBuilder currentSequence = new();
        char? lastButton = null;

        foreach (char c in input)
        {
            if (c == '#')
            {
                ProcessSequence(currentSequence.ToString(), result);
                break;
            }
            else if (c == '*')
            {
                ProcessSequence(currentSequence.ToString(), result);
                currentSequence.Clear();
                lastButton = null;
                if (result.Length > 0)
                    result.Length--;
            }
            else if (c == ' ')
            {
                ProcessSequence(currentSequence.ToString(), result);
                currentSequence.Clear();
                lastButton = null;
            }
            else if (char.IsDigit(c))
            {
                if (lastButton.HasValue && lastButton.Value != c)
                {
                    ProcessSequence(currentSequence.ToString(), result);
                    currentSequence.Clear();
                }

                currentSequence.Append(c);
                lastButton = c;
            }
        }

        return result.ToString();
    }

    /// <summary>
    /// Processes a sequence of repeated keypad button presses and appends the corresponding character
    /// to the result based on the classic mobile phone multi-tap input method.
    /// </summary>
    /// <param name="sequence">
    /// A string representing repeated presses of the same keypad button (e.g., "222" for 'C').
    /// </param>
    /// <param name="result">
    /// A <see cref="StringBuilder"/> to which the resolved character will be appended.
    /// </param>
    /// <remarks>
    /// - If the sequence is null or empty, the method does nothing.
    /// - The character is selected by cycling through the mapped letters using the number of presses.
    /// </remarks>
    private static void ProcessSequence(string sequence, StringBuilder result)
    {
        if (string.IsNullOrEmpty(sequence))
            return;

        char button = sequence[0];
        int pressCount = sequence.Length;

        if (keypadMap.TryGetValue(button, out string? characters))
        {
            int index = (pressCount - 1) % characters.Length;
            result.Append(characters[index]);
        }
    }

    public static void Main()
    {
        Console.Write("Enter keypad input: ");
        string? input = Console.ReadLine();

        ValidateInput(input!);
        string result = OldPhonePadInput(input!);

        Console.WriteLine($"Decoded message: {result}");
    }
}
