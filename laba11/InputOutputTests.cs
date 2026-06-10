using System;
using System.IO;

namespace Компилятор
{
    static class InputOutputTests
    {
        private static string CreateTestFile(string name, string txt)
        {
            string p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name);
            File.WriteAllText(p, txt);
            return p;
        }

        private static void TestLexer()
        {
            Console.WriteLine("=== ТЕСТ АНАЛИЗАТОРА ===");
            string src = "program example;\nvar a, b : integer;\nbegin\na := 10;\nend.";
            string path = CreateTestFile("test1.pas", src);
            InputOutput.OpenFile(path);

            string[] lines = src.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine((i + 1) + " | " + lines[i]);
            }

            LexicalAnalyzer lex = new LexicalAnalyzer();
            byte s;
            do
            {
                s = lex.NextSym();
                if (s != 0)
                {
                    Console.WriteLine("Код: " + s + " | Стр: " + lex.tok.LineNumber + " Поз: " + lex.tok.CharNumber);
                }
            } while (s != 0);

            lex.PrintCodes();
            InputOutput.CloseFile();
        }

        private static void TestErrors()
        {
            Console.WriteLine("\n=== ТЕСТ С ОШИБКАМИ ===");
            string src = "program error_test;\nbegin\nx := 888888;\nx := @;\nend.";
            string path = CreateTestFile("test2.pas", src);
            InputOutput.OpenFile(path);

            LexicalAnalyzer lex = new LexicalAnalyzer();
            byte s;
            do
            {
                s = lex.NextSym();
            } while (s != 0);

            lex.PrintCodes();
            InputOutput.CloseFile();
        }

        public static void RunAllTests()
        {
            TestLexer();
            TestErrors();
        }
    }
}

