using System;
using System.Collections.Generic;

namespace Компилятор
{
    class LexicalAnalyzer
    {
        public const byte
            star = 21, slash = 60, equal = 16, comma = 20, semicolon = 14, colon = 5, point = 61,
            arrow = 62, leftpar = 9, rightpar = 4, lbracket = 11, rbracket = 12, flpar = 63,
            frpar = 64, later = 65, greater = 66, laterequal = 67, greaterequal = 68,
            latergreater = 69, plus = 70, minus = 71, assign = 51, twopoints = 74, ident = 2,
            intc = 15, casesy = 31, elsesy = 32, filesy = 57, gotosy = 33, thensy = 52,
            typesy = 34, untilsy = 53, dosy = 54, withsy = 37, ifsy = 56, insy = 100,
            ofsy = 101, orsy = 102, tosy = 103, endsy = 104, varsy = 105, divsy = 106,
            andsy = 107, notsy = 108, forsy = 109, modsy = 110, nilsy = 111, setsy = 112,
            beginsy = 113, whilesy = 114, arraysy = 115, constsy = 116, labelsy = 117,
            downtosy = 118, packedsy = 119, recordsy = 120, repeatsy = 121, programsy = 122,
            functionsy = 123, procedurensy = 124;

        public byte sym;
        public TextPosition tok;
        public string addrName;
        public int nmbInt;
        private Keywords kDict;
        public List<byte> outCodes;
        public Dictionary<uint, List<byte>> codesByLine;

        public LexicalAnalyzer()
        {
            sym = 0;
            tok = new TextPosition(0, 0);
            addrName = "";
            nmbInt = 0;
            kDict = new Keywords();
            outCodes = new List<byte>();
            codesByLine = new Dictionary<uint, List<byte>>();
        }

        private byte GetKeywordCode(string s)
        {
            string low = s.ToLower();
            byte len = (byte)low.Length;
            if (kDict.kw.ContainsKey(len))
            {
                if (kDict.kw[len].ContainsKey(low)) return kDict.kw[len][low];
            }
            return 0;
        }

        private bool IsLetter(char c)
        {
            return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_';
        }

        private bool IsDigit(char c)
        {
            return c >= '0' && c <= '9';
        }

        private void SaveCode(byte cd)
        {
            outCodes.Add(cd);
            uint ln = tok.LineNumber;
            if (!codesByLine.ContainsKey(ln))
            {
                codesByLine[ln] = new List<byte>();
            }
            codesByLine[ln].Add(cd);
        }

        private void SkipComment1()
        {
            InputOutput.NextCh();
            InputOutput.NextCh();
            while (true)
            {
                if (InputOutput.ch == '\0')
                {
                    InputOutput.AddError(InputOutput.posNow.LineNumber, InputOutput.posNow.CharNumber, 250);
                    return;
                }
                if (InputOutput.ch == '*')
                {
                    InputOutput.NextCh();
                    if (InputOutput.ch == ')')
                    {
                        InputOutput.NextCh();
                        return;
                    }
                }
                else
                {
                    InputOutput.NextCh();
                }
            }
        }

        private void SkipComment2()
        {
            InputOutput.NextCh();
            while (true)
            {
                if (InputOutput.ch == '\0')
                {
                    InputOutput.AddError(InputOutput.posNow.LineNumber, InputOutput.posNow.CharNumber, 250);
                    return;
                }
                if (InputOutput.ch == '}')
                {
                    InputOutput.NextCh();
                    return;
                }
                InputOutput.NextCh();
            }
        }

        public byte NextSym()
        {
            while (InputOutput.ch == ' ' || InputOutput.ch == '\t' || InputOutput.ch == '\n' || InputOutput.ch == '\r')
            {
                InputOutput.NextCh();
            }

            tok.LineNumber = InputOutput.posNow.LineNumber;
            tok.CharNumber = InputOutput.posNow.CharNumber;

            char curCh = InputOutput.ch;
            if (curCh == '\0')
            {
                sym = 0;
                return 0;
            }

            if (IsLetter(curCh))
            {
                string s = "";
                while (IsLetter(InputOutput.ch) || IsDigit(InputOutput.ch))
                {
                    s += InputOutput.ch;
                    InputOutput.NextCh();
                }
                byte code = GetKeywordCode(s);
                sym = code > 0 ? code : ident;
                addrName = s;
                SaveCode(sym);
                return sym;
            }

            if (IsDigit(curCh))
            {
                nmbInt = 0;
                int max = short.MaxValue;
                while (IsDigit(InputOutput.ch))
                {
                    byte d = (byte)(InputOutput.ch - '0');
                    if (nmbInt < max / 10 || (nmbInt == max / 10 && d <= max % 10))
                    {
                        nmbInt = 10 * nmbInt + d;
                    }
                    else
                    {
                        InputOutput.AddError(tok.LineNumber, tok.CharNumber, 203);
                        nmbInt = 0;
                        while (IsDigit(InputOutput.ch)) InputOutput.NextCh();
                        break;
                    }
                    InputOutput.NextCh();
                }
                sym = intc;
                SaveCode(sym);
                return sym;
            }

            InputOutput.NextCh();
            switch (curCh)
            {
                case '+': sym = plus; break;
                case '-': sym = minus; break;
                case '*': sym = star; break;
                case '/': sym = slash; break;
                case '=': sym = equal; break;
                case ',': sym = comma; break;
                case ';': sym = semicolon; break;
                case '^': sym = arrow; break;
                case '(':
                    if (InputOutput.ch == '*') { SkipComment1(); return NextSym(); }
                    sym = leftpar; break;
                case ')': sym = rightpar; break;
                case '[': sym = lbracket; break;
                case ']': sym = rbracket; break;
                case '{': SkipComment2(); return NextSym();
                case '}': sym = frpar; break;
                case ':':
                    if (InputOutput.ch == '=') { InputOutput.NextCh(); sym = assign; }
                    else sym = colon; break;
                case '.':
                    if (InputOutput.ch == '.') { InputOutput.NextCh(); sym = twopoints; }
                    else sym = point; break;
                case '<':
                    if (InputOutput.ch == '=') { InputOutput.NextCh(); sym = laterequal; }
                    else if (InputOutput.ch == '>') { InputOutput.NextCh(); sym = latergreater; }
                    else sym = later; break;
                case '>':
                    if (InputOutput.ch == '=') { InputOutput.NextCh(); sym = greaterequal; }
                    else sym = greater; break;
                default:
                    InputOutput.AddError(tok.LineNumber, tok.CharNumber, 50);
                    return NextSym();
            }

            SaveCode(sym);
            return sym;
        }

        public void PrintCodes()
        {
            Console.WriteLine("\nКоды по строкам:");
            foreach (var pair in codesByLine)
            {
                Console.Write("Строка " + pair.Key + ": ");
                foreach (byte cd in pair.Value)
                {
                    Console.Write(cd + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
