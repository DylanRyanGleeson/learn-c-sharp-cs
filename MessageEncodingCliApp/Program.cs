using System.Text;

namespace MessageEncodingCliApp;

internal class Program
{
    static void Main(string[] args)
    {
        var stringBuilder = new StringBuilder();
        string example = "This is an example";
        string[] words = example.Split(' ');
        Array.Reverse(words);

        //1. Reverse the order of the words in the sentence
        foreach (string word in words)
        {
            char[] reversedWordChars = word.ToCharArray();
            Array.Reverse(reversedWordChars);
            _=stringBuilder.Append(reversedWordChars)
            .Append(' ');
        }
        Console.WriteLine("step 1: ");
        Console.WriteLine(stringBuilder);

        //2. Reverse each word individually
        string step2 = stringBuilder.ToString().TrimEnd();
        stringBuilder.Clear();
        string[] words2 = step2.Split(' ');
        foreach (string s in words2)
        {
            char[] revword = s.ToCharArray();
            Array.Reverse(revword);
            _ = stringBuilder.Append(revword)
            .Append(' ');
        }
        Console.WriteLine("step 2: ");
        Console.WriteLine(stringBuilder);

        //3.Apply a Caesar shift of +5 to every letter.
        string step3 = stringBuilder.ToString().TrimEnd();
        stringBuilder.Clear();
        foreach (char c in step3)
        {
            if (char.IsLetter(c))
            {
                char shifted = (char)(c + 5);
                if (char.IsLower(c) && shifted > 'z')
                {
                    shifted = (char)(shifted - 26);
                }
                else if (char.IsUpper(c) && shifted > 'Z')
                {
                    shifted = (char)(shifted - 26);
                }
                stringBuilder.Append(shifted);
            }
            else
            {
                stringBuilder.Append(c);
            }
        }
        Console.WriteLine("step 3: ");
        Console.WriteLine(stringBuilder);

        //4.Insert a random dummy character(#, $, %, &, *) after every 3rd character.
        char[] randomSym = { '#', '$', '%', '&', '*' };
        Random rand = new Random();
        StringBuilder step4 = new StringBuilder();
        foreach (char c in stringBuilder.ToString())
        {
            step4.Append(c);
            if (step4.Length % 3 == 0)
            {
                char dummy = randomSym[rand.Next(randomSym.Length)];
                step4.Append(dummy);
            }
        }
        Console.WriteLine("step 4: ");
        Console.WriteLine(step4);

        /*string step4 = sb.ToString().TrimEnd();
        sb.Clear();
        Random rand = new Random();
        char[] dummyChars = { '#', '$', '%', '&', '*' };
        foreach (char c in step4)
        {
            sb.Append(c);
            if ((sb.Length) % 4 == 0) // After every 3rd character (0-based index)
            {
                char dummy = dummyChars[rand.Next(dummyChars.Length)];
                sb.Append(dummy);
            }
        }*/

        //5. Flip the case of every letter (uppercase → lowercase, lowercase → uppercase).
        StringBuilder step5 = new StringBuilder();
        foreach (char c in step4.ToString())
        {
            if (char.IsLetter(c))
            {
                if (char.IsUpper(c))
                {
                    step5.Append(char.ToLower(c));
                }
                else
                {
                    step5.Append(char.ToUpper(c));
                }
            }
            else
            {
                step5.Append(c);
            }
        }
        Console.WriteLine("step 5: ");
        Console.WriteLine(step5);

        //6. Replace vowels (applies to both uppercase & lowercase):
        /*-a → 4(lowercase), A → @ (uppercase)
         *- e → 3(lowercase), E → € (uppercase) 
         *- i → 1(lowercase), I → !(uppercase) 
         *- o → 0(lowercase), O → ° (uppercase)
         *- u → 9(lowercase), U → µ(uppercase)
         */

        //7.Append a key in the form: | [MessageLength in HEX] - [Checksum]
        //- Message length = number of characters in original input.
        //-Checksum = sum of ASCII values of original input characters mod 97.
    }
}
