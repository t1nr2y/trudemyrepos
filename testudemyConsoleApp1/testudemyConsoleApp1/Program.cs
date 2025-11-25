using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace testudemyConsoleApp1
{
    // next time, lets do io/file operations and then db operations

    
    class Program
    {
        public const int numElements = 5000000;

        public static ArrayList arrayList = new ArrayList(numElements);
        public static List<string> genericList = new List<string>(numElements);
        public static string[] array = new string[numElements];

        public static string[] controlarray = new string[numElements];

        //public static Dictionary<string, string> nums = new Dictionary<string, string>();
        static void Main(string[] args)
        {
            //Console.WriteLine("------------------------------ Hello World! ---------------------------------");
            //var stopWatch = new Stopwatch();
            //stopWatch.Start();
            //for (int i = 0; i < 10; i++)
            //{
            //    runTests();
            //}
            //stopWatch.Stop();
            //var ti = stopWatch.ElapsedMilliseconds;
            //Console.WriteLine($"------------------------------ all tests took: {ti} ---------------------------------");
            replaceStringsQuest();
        }

        static void replaceStringsQuest()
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

        /*
         * 
Coding.Exercise.UnitTests.FirstTestSuite.FirstTest
Your code failed this test
Error details
  The method insert a trailing spaces at the end of the sentence
  Expected: not equal to "one "
  But was:  "one "
at Coding.Exercise.UnitTests.FirstTestSuite.FirstTest() in /eval/test/Exercise.Tests/Evaluate.cs:line 26
         * */
        public static string ReplaceDigits(string sentence)
        {
            //string[] words = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            Dictionary<string, string> words = new Dictionary<string, string>
            {
                { "0", "zero" }, { "1", "one" },{ "2", "two" },{ "3", "three" },
                { "4", "four" },{ "5", "five" },{ "6", "six" },{ "7", "seven" },
                { "8", "eight" },{ "9", "nine" }
            };
            //StringBuilder sb = new StringBuilder(sentence);
            for (var i = 0; i < sentence.Length - 1; i++)
            {
                if (char.IsDigit(sentence[i]))
                {
                    if (1 + 1 <= sentence.Length - 1)
                    {
                        // todo - need to add space if next char is digit, but need to not do it at end of sentence
                        if (char.IsDigit(sentence[i + 1]))
                        {
                            sentence = sentence.Replace(sentence[i].ToString(), words[sentence[i].ToString()] + " ");
                        }
                        else
                        {
                            sentence = sentence.Replace(sentence[i].ToString(), words[sentence[i].ToString()]);
                        }
                    } 
                }

                

            }
            //need to add space only when 
            //foreach (KeyValuePair<string, string> kvp in words)
            //{

            //    sentence = sentence.Replace(kvp.Key, kvp.Value);
            //}


            return sentence;
        }

        static void runTests()
        {
            //Console.WriteLine("---------------- running tests --------------------");
            //arrayList = new ArrayList(numElements);
            //genericList = new List<string>(numElements);
            //array = new string[numElements];
            ////need to separate control list prep and then each one, each with timer
            //Console.WriteLine("preparing....");
            //var initializestringstime = mine.initializestrings();
            //var loadarrtime = mine.loadarray();
            //var loadarrlisttime = mine.loadarraylist();
            //var loadlisttime = mine.loadlist();
            //Console.WriteLine("done preparing");

            //mine.PrepareList();
            //mine.MeasureA1();
            //mine.MeasureA2();
            //mine.MeasureB1();
            //mine.MeasureB2();
            //mine.MeasureC1();
            //mine.MeasureC2();
            //Console.WriteLine("measuring accessing each....");
            //var resultA1 = mine.MeasureA1();
            //var resultA2 = mine.MeasureA2();
            //var resultB1 = mine.MeasureB1();
            //var resultB2 = mine.MeasureB2();
            //var resultC1 = mine.MeasureC1();
            //var resultC2 = mine.MeasureC2();
            //Console.WriteLine("done measuring accessing each");

            //Console.WriteLine("measuring substring each....");
            //var resultA1sub = mine.MeasureA1sub();
            //var resultA2sub = mine.MeasureA2sub();
            //var resultB1sub = mine.MeasureB1sub();
            //var resultB2sub = mine.MeasureB2sub();
            //var resultC1sub = mine.MeasureC1sub();
            //var resultC2sub = mine.MeasureC2sub();
            //Console.WriteLine("done measuring substring each");

            //Console.WriteLine("------- results -------");

            //Console.WriteLine("- loads -");
            //Console.WriteLine($"loadArrayList {loadarrlisttime} ms");
            //Console.WriteLine($"loadList {loadlisttime} ms");
            //Console.WriteLine($"loadarray {loadarrtime} ms");

            //Console.WriteLine("-- 1. measures --");
            //Console.WriteLine($"ArrayList For {resultA1} ms");
            //Console.WriteLine($"ArrayList Foreach {resultA2} ms");
            //Console.WriteLine($"List<string> For {resultB1} ms");
            //Console.WriteLine($"List<string> Foreach {resultB2} ms");
            //Console.WriteLine($"string[] For {resultC1} ms");
            //Console.WriteLine($"string[] Foreach {resultC2} ms");


            //Console.WriteLine("-- 2. substrings --");
            //Console.WriteLine($"ArrayList For {resultA1sub} ms");
            //Console.WriteLine($"ArrayList Foreach {resultA2sub} ms");
            //Console.WriteLine($"List<string> For {resultB1sub} ms");
            //Console.WriteLine($"List<string> Foreach {resultB2sub} ms");
            //Console.WriteLine($"string[] For {resultC1sub} ms");
            //Console.WriteLine($"string[] Foreach {resultC2sub} ms");
        }
    
    }
    public static class mine
    {

        //public static void PrepareList()
        //{

        //    for (int i = 0; i < Program.numElements; i++)
        //    {
        //       // string number = GetRandomString();
        //        Program.arrayList.Add(number);
        //        Program.genericList.Add(number);
        //        Program.array[i] = number;
        //    }
        //}

        public static long loadarraylist() {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            for (int i = 0; i < Program.controlarray.Length; i++)
            {
                Program.arrayList.Add(Program.controlarray[i]);
            }
            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long loadarray()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            for (int i = 0; i < Program.controlarray.Length; i++)
            {
                Program.array[i] = Program.controlarray[i];
            }
            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long loadlist()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            for (int i = 0; i < Program.controlarray.Length; i++)
            {
                Program.genericList.Add(Program.controlarray[i]);
            }
            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long initializestrings()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            const string AllowedChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz#@$^*()";
            Random rng = new Random();
            var idx = 0;
            foreach (string randomString in rng.NextStrings(AllowedChars, (10, 50), Program.numElements))
            {
                Program.controlarray[idx] = randomString;
                //Program.arrayList.Add(randomString);
                //Program.genericList.Add(randomString);
                //Program.array[idx] = randomString;
                idx++;
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        private static IEnumerable<string> NextStrings(
            this Random rnd,
            string allowedChars,
            (int Min, int Max) length,
            int count)
        {
            ISet<string> usedRandomStrings = new HashSet<string>();
            (int min, int max) = length;
            char[] chars = new char[max];
            int setLength = allowedChars.Length;

            while (count-- > 0)
            {
                int stringLength = rnd.Next(min, max + 1);

                for (int i = 0; i < stringLength; ++i)
                {
                    chars[i] = allowedChars[rnd.Next(setLength)];
                }

                string randomString = new string(chars, 0, stringLength);

                if (usedRandomStrings.Add(randomString))
                {
                    yield return randomString;
                }
                else
                {
                    count++;
                }
            }
        }

        //private static string GetRandomString()
        //{
        //    throw new NotImplementedException();
        //}

        public static long MeasureA1()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int i = 0; i < Program.numElements; i++)
            {
                string result = (string)Program.arrayList[i];
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureA2()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            foreach (string i in Program.arrayList)
            {
                string result = i;
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureB1()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int i = 0; i < Program.numElements; i++)
            {
                string result = Program.genericList[i];
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureB2()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            foreach (string i in Program.genericList)
            {
                string result = i;
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureC1()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int i = 0; i < Program.numElements; i++)
            {
                string result = Program.array[i];
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureC2()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            foreach (string i in Program.array)
            {
                string result = i;
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureA1sub()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int i = 0; i < Program.numElements; i++)
            {
                string result = (string)Program.arrayList[i];
                string subbed = result.Substring(0, 4);
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureA2sub()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            foreach (string i in Program.arrayList)
            {
                string result = i;
                string subbed = result.Substring(0, 8);
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureB1sub()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int i = 0; i < Program.numElements; i++)
            {
                string result = Program.genericList[i];
                string subbed = result.Substring(0, 8);
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureB2sub()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            foreach (string i in Program.genericList)
            {
                string result = i;
                string subbed = result.Substring(0, 8);
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureC1sub()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int i = 0; i < Program.numElements; i++)
            {
                string result = Program.array[i];
                string subbed = result.Substring(0, 8);
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }

        public static long MeasureC2sub()
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            foreach (string i in Program.array)
            {
                string result = i;
                string subbed = result.Substring(0, 8);
            }

            stopWatch.Stop();

            return stopWatch.ElapsedMilliseconds;
        }
    }
}
