/*
 *      Copyright (C) 2026-2027 ApkInfoViewer Team
 *      Copyright (C) 2026-2027 kongfl888
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 */


using System;
using System.Collections.Generic;
using System.Text;

namespace ApkInfoViewer.Objects
{

    internal enum JKind { Null, Bool, Number, String, Array, Object }

    internal class JVal
    {
        public JKind Kind;
        public string Text;                       // String / Number / Bool 的原文
        public List<JVal> Items;                  // Array
        public Dictionary<string, JVal> Props;    // Object
    }

    internal class JsonReader
    {
        private const int MaxDepth = 64;
        private readonly string s;
        private int i;

        public JsonReader(string text)
        {
            s = text ?? string.Empty;
        }

        public JVal Parse()
        {
            SkipWs();
            JVal v = ParseValue(0);
            SkipWs();
            if (i < s.Length)
                throw new FormatException("JSON 结尾存在多余内容（位置 " + i + "）");
            return v;
        }

        private JVal ParseValue(int depth)
        {
            if (depth > MaxDepth) throw new FormatException("JSON 嵌套过深");

            SkipWs();
            if (i >= s.Length) throw new FormatException("JSON 意外结束");

            char c = s[i];
            switch (c)
            {
                case '{': return ParseObject(depth);
                case '[': return ParseArray(depth);
                case '"': return MakeString(ParseString());
                case 't': Expect("true"); return MakeBool("true");
                case 'f': Expect("false"); return MakeBool("false");
                case 'n': Expect("null"); return new JVal { Kind = JKind.Null, Text = "null" };
                default: return ParseNumber();
            }
        }

        private JVal ParseObject(int depth)
        {
            i++;   // '{'
            JVal obj = new JVal { Kind = JKind.Object, Props = new Dictionary<string, JVal>(StringComparer.Ordinal) };

            SkipWs();
            if (Peek() == '}') { i++; return obj; }

            while (true)
            {
                SkipWs();
                if (Peek() != '"') throw new FormatException("JSON 对象的键必须是字符串（位置 " + i + "）");

                string key = ParseString();
                SkipWs();
                if (Peek() != ':') throw new FormatException("JSON 对象缺少冒号（位置 " + i + "）");
                i++;

                obj.Props[key] = ParseValue(depth + 1);   // 重复键以后者为准

                SkipWs();
                char c = Peek();
                if (c == ',')
                {
                    i++;
                    SkipWs();
                    if (Peek() == '}') { i++; break; }    // 容忍尾逗号
                    continue;
                }
                if (c == '}') { i++; break; }
                throw new FormatException("JSON 对象缺少逗号或右花括号（位置 " + i + "）");
            }
            return obj;
        }

        private JVal ParseArray(int depth)
        {
            i++;   // '['
            JVal arr = new JVal { Kind = JKind.Array, Items = new List<JVal>() };

            SkipWs();
            if (Peek() == ']') { i++; return arr; }

            while (true)
            {
                arr.Items.Add(ParseValue(depth + 1));

                SkipWs();
                char c = Peek();
                if (c == ',')
                {
                    i++;
                    SkipWs();
                    if (Peek() == ']') { i++; break; }    // 容忍尾逗号
                    continue;
                }
                if (c == ']') { i++; break; }
                throw new FormatException("JSON 数组缺少逗号或右方括号（位置 " + i + "）");
            }
            return arr;
        }

        private string ParseString()
        {
            i++;   // 开引号
            StringBuilder sb = new StringBuilder();

            while (true)
            {
                if (i >= s.Length) throw new FormatException("JSON 字符串未闭合");

                char c = s[i++];
                if (c == '"') break;

                if (c == '\\')
                {
                    if (i >= s.Length) throw new FormatException("JSON 转义未闭合");

                    char e = s[i++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (i + 4 > s.Length) throw new FormatException("\\u 转义不完整");
                            int code;
                            try { code = Convert.ToInt32(s.Substring(i, 4), 16); }
                            catch (Exception) { throw new FormatException("\\u 转义非法（位置 " + i + "）"); }
                            i += 4;
                            sb.Append((char)code);      // 代理对也是逐字符追加，不会破坏
                            break;
                        default: sb.Append(e); break;   // 未知转义原样保留
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private JVal ParseNumber()
        {
            int start = i;
            while (i < s.Length && "-+.0123456789eE".IndexOf(s[i]) >= 0) i++;

            if (i == start)
                throw new FormatException("无法识别的 JSON 值（位置 " + start + "）");

            return new JVal { Kind = JKind.Number, Text = s.Substring(start, i - start) };
        }

        private void SkipWs()
        {
            while (i < s.Length)
            {
                char c = s[i];

                if (c == ' ' || c == '\t' || c == '\r' || c == '\n' || c == '\uFEFF')
                {
                    i++;
                    continue;
                }

                if (c == '/' && i + 1 < s.Length && s[i + 1] == '/')   // 行注释
                {
                    i += 2;
                    while (i < s.Length && s[i] != '\n') i++;
                    continue;
                }

                if (c == '/' && i + 1 < s.Length && s[i + 1] == '*')   // 块注释
                {
                    i += 2;
                    while (i + 1 < s.Length && !(s[i] == '*' && s[i + 1] == '/')) i++;
                    i = Math.Min(i + 2, s.Length);
                    continue;
                }

                break;
            }
        }

        private char Peek()
        {
            return i < s.Length ? s[i] : '\0';
        }

        private void Expect(string word)
        {
            if (i + word.Length > s.Length ||
                string.CompareOrdinal(s, i, word, 0, word.Length) != 0)
                throw new FormatException("JSON 值非法（位置 " + i + "）");

            i += word.Length;
        }

        private static JVal MakeString(string text)
        {
            return new JVal { Kind = JKind.String, Text = text };
        }

        private static JVal MakeBool(string text)
        {
            return new JVal { Kind = JKind.Bool, Text = text };
        }
    }
}
