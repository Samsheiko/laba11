using System.Collections.Generic;

namespace Компилятор
{
    class Keywords
    {
        public Dictionary<byte, Dictionary<string, byte>> kw = new Dictionary<byte, Dictionary<string, byte>>();

        public Keywords()
        {
            Dictionary<string, byte> t2 = new Dictionary<string, byte>();
            t2.Add("do", LexicalAnalyzer.dosy);
            t2.Add("if", LexicalAnalyzer.ifsy);
            t2.Add("in", LexicalAnalyzer.insy);
            t2.Add("of", LexicalAnalyzer.ofsy);
            t2.Add("or", LexicalAnalyzer.orsy);
            t2.Add("to", LexicalAnalyzer.tosy);
            kw.Add(2, t2);

            Dictionary<string, byte> t3 = new Dictionary<string, byte>();
            t3.Add("end", LexicalAnalyzer.endsy);
            t3.Add("var", LexicalAnalyzer.varsy);
            t3.Add("div", LexicalAnalyzer.divsy);
            t3.Add("and", LexicalAnalyzer.andsy);
            t3.Add("not", LexicalAnalyzer.notsy);
            t3.Add("for", LexicalAnalyzer.forsy);
            t3.Add("mod", LexicalAnalyzer.modsy);
            t3.Add("nil", LexicalAnalyzer.nilsy);
            t3.Add("set", LexicalAnalyzer.setsy);
            kw.Add(3, t3);

            Dictionary<string, byte> t4 = new Dictionary<string, byte>();
            t4.Add("then", LexicalAnalyzer.thensy);
            t4.Add("else", LexicalAnalyzer.elsesy);
            t4.Add("case", LexicalAnalyzer.casesy);
            t4.Add("file", LexicalAnalyzer.filesy);
            t4.Add("goto", LexicalAnalyzer.gotosy);
            t4.Add("type", LexicalAnalyzer.typesy);
            t4.Add("with", LexicalAnalyzer.withsy);
            kw.Add(4, t4);

            Dictionary<string, byte> t5 = new Dictionary<string, byte>();
            t5.Add("begin", LexicalAnalyzer.beginsy);
            t5.Add("while", LexicalAnalyzer.whilesy);
            t5.Add("array", LexicalAnalyzer.arraysy);
            t5.Add("const", LexicalAnalyzer.constsy);
            t5.Add("label", LexicalAnalyzer.labelsy);
            t5.Add("until", LexicalAnalyzer.untilsy);
            kw.Add(5, t5);

            Dictionary<string, byte> t6 = new Dictionary<string, byte>();
            t6.Add("downto", LexicalAnalyzer.downtosy);
            t6.Add("packed", LexicalAnalyzer.packedsy);
            t6.Add("record", LexicalAnalyzer.recordsy);
            t6.Add("repeat", LexicalAnalyzer.repeatsy);
            kw.Add(6, t6);

            Dictionary<string, byte> t7 = new Dictionary<string, byte>();
            t7.Add("program", LexicalAnalyzer.programsy);
            kw.Add(7, t7);

            Dictionary<string, byte> t8 = new Dictionary<string, byte>();
            t8.Add("function", LexicalAnalyzer.functionsy);
            kw.Add(8, t8);

            Dictionary<string, byte> t9 = new Dictionary<string, byte>();
            t9.Add("procedure", LexicalAnalyzer.procedurensy);
            kw.Add(9, t9);
        }
    }
}
