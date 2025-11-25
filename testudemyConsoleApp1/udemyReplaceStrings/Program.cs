using System;
using System.Text;

namespace udemyReplaceStrings
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] testSentences = { "4 score and 7 years ago, 8 men had the same PIN code: 6571", //"four score and seven years ago, eight men had the same PIN code: six five seven one"
                "there was never 3 times only 11 times",
                "the number 6 and 7 are adjacent",
                "0 1 2 3 45 6 7890"};
            for (int i = 0; i < testSentences.Length; i++)
            {
                Console.WriteLine(testSentences[i]);
                var str = ReplaceDigits(testSentences[i]);
                Console.WriteLine(str);

            }
        }

        public static string ReplaceDigits(string sentence)
        {
            string[] words = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = new StringBuilder(1000);
            for (var index = 0; index < sentence.Length; index++)
            {
                var c = sentence[index];
                if (Char.IsDigit(c))
                {
                    int digit = (int)Char.GetNumericValue(c);
                    result.Append(words[digit]);
                    if (index < sentence.Length - 1 && !Char.IsWhiteSpace(sentence[index + 1]))
                        result.Append(' ');
                }
                else
                    result.Append(c);
            }
            return result.ToString();
        }
    }
}
