using System;
using System.Collections.Generic;
using System.IO;

namespace Компилятор
{
    struct TextPosition
    {
        public uint LineNumber;
        public byte CharNumber;

        public TextPosition(uint ln = 0, byte c = 0)
        {
            LineNumber = ln;
            CharNumber = c;
        }
    }

    struct Err
    {
        public TextPosition ErrorPosition;
        public byte ErrorCode;

        public Err(TextPosition errorPosition, byte errorCode)
        {
            ErrorPosition = errorPosition;
            ErrorCode = errorCode;
        }
    }

    class InputOutput
    {
        public static char ch;
        public static TextPosition posNow;
        public static string line;
        public static byte lastInLine;
        public static List<Err> errList;
        public static StreamReader f;
        public static uint errCount;
        public static bool isEof;
        public static Dictionary<byte, string> errTable;
        public static Dictionary<uint, List<Err>> errorsByLine;

        static InputOutput()
        {
            ch = '\0';
            posNow = new TextPosition(0, 0);
            line = "";
            lastInLine = 0;
            errList = new List<Err>();
            f = null;
            errCount = 0;
            isEof = false;
            errorsByLine = new Dictionary<uint, List<Err>>();

            errTable = new Dictionary<byte, string>();
            errTable.Add(1, "ошибка ввода-вывода");
            errTable.Add(2, "слишком many ошибок в строке");
            errTable.Add(50, "неверный символ в программе");
            errTable.Add(51, "пропущен идентификатор");
            errTable.Add(52, "пропущена точка с запятой");
            errTable.Add(53, "пропущена точка");
            errTable.Add(54, "пропущено двоеточие");
            errTable.Add(55, "пропущена запятая");
            errTable.Add(56, "пропущена левая скобка");
            errTable.Add(57, "пропущена правая скобка");
            errTable.Add(58, "пропущен оператор присваивания :=");
            errTable.Add(100, "использование имени не соответствует описанию");
            errTable.Add(101, "ожидалось ключевое слово begin");
            errTable.Add(102, "ожидалось ключевое слово end");
            errTable.Add(103, "пропущено ключевое слово program");
            errTable.Add(147, "тип метки не совпадает с типом выбирающего выражения");
            errTable.Add(200, "целочисленная константа вне диапазона");
            errTable.Add(201, "вещественная константа вне диапазона");
            errTable.Add(202, "недопустимый символ в строке");
            errTable.Add(203, "константа превышает допустимый предел");
            errTable.Add(250, "неожиданный конец файла");
        }

        public static void OpenFile(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден: " + path);
                return;
            }

            f = new StreamReader(path);
            errCount = 0;
            isEof = false;
            posNow = new TextPosition(1, 0);
            errorsByLine = new Dictionary<uint, List<Err>>();

            ReadNextLine();

            if (line != null && line.Length > 0)
            {
                ch = line[0];
                lastInLine = (byte)(line.Length - 1);
            }
            else
            {
                ch = '\0';
                lastInLine = 0;
                isEof = true;
                End();
            }
        }

        public static void CloseFile()
        {
            if (f != null)
            {
                f.Close();
                f = null;
            }
        }

        public static void NextCh()
        {
            if (isEof) return;

            if (posNow.CharNumber >= lastInLine)
            {
                ListThisLine();
                ListErrorsForLine(posNow.LineNumber);
                ReadNextLine();

                if (isEof)
                {
                    ch = '\0';
                    End();
                    return;
                }

                posNow.LineNumber = posNow.LineNumber + 1;
                posNow.CharNumber = 0;
            }
            else
            {
                posNow.CharNumber = (byte)(posNow.CharNumber + 1);
            }

            if (!isEof && line != null && posNow.CharNumber < line.Length)
            {
                ch = line[posNow.CharNumber];
            }
            else
            {
                ch = '\0';
            }
        }

        private static void ListThisLine()
        {
            if (line != null)
            {
                string numStr = posNow.LineNumber.ToString();
                while (numStr.Length < 4)
                {
                    numStr = " " + numStr;
                }
                Console.WriteLine(numStr + " " + line);
            }
        }

        private static void ReadNextLine()
        {
            if (f != null && !f.EndOfStream)
            {
                line = f.ReadLine();
                if (line == null)
                {
                    line = "";
                    isEof = true;
                }
                else
                {
                    lastInLine = line.Length > 0 ? (byte)(line.Length - 1) : (byte)0;
                }
            }
            else
            {
                line = "";
                lastInLine = 0;
                isEof = true;
            }
        }

        static void End()
        {
            Console.WriteLine();
            Console.WriteLine("Компиляция окончена: ошибок - " + errCount + " !");
            isEof = true;
            ch = '\0';
            CloseFile();
        }

        public static void AddError(uint ln, byte cl, byte cd)
        {
            TextPosition p = new TextPosition(ln, cl);
            Err e = new Err(p, cd);
            errList.Add(e);

            if (!errorsByLine.ContainsKey(ln))
            {
                errorsByLine[ln] = new List<Err>();
            }
            errorsByLine[ln].Add(e);
        }

        private static void ListErrorsForLine(uint ln)
        {
            if (!errorsByLine.ContainsKey(ln)) return;

            List<Err> errs = errorsByLine[ln];
            foreach (Err item in errs)
            {
                errCount++;
                string eNum = errCount.ToString();
                if (eNum.Length < 2) eNum = "0" + eNum;

                string msg = errTable.ContainsKey(item.ErrorCode) ? errTable[item.ErrorCode] : "Неизвестный сбой";
                Console.WriteLine("**" + eNum + "** Ошибка на поз. " + item.ErrorPosition.CharNumber + ": " + msg);
            }
        }
    }
}
