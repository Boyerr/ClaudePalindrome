Console.Write("Enter a string: ");
string input = Console.ReadLine() ?? string.Empty;

string cleaned = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLower();
bool isPalindrome = cleaned == new string(cleaned.Reverse().ToArray());

Console.WriteLine(isPalindrome
    ? $"\"{input}\" is a palindrome."
    : $"\"{input}\" is not a palindrome.");
