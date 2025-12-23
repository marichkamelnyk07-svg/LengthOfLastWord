using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Введіть фразу:");
string input = Console.ReadLine();
Console.WriteLine(LengthOfLastWord(input));
static int LengthOfLastWord(string s)
{
    s = s.Trim();

    int length = 0;
    for (int i = s.Length - 1; i >= 0; i--)
    {
        if (s[i] != ' ')
        {
            length++;
        }
        else if (length > 0)
        {
            break;
        }
    }

    return length;
}
