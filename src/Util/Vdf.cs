using System;
using System.Collections.Generic;
using System.Text;

namespace TG3ModLoader.Util
{
    /// <summary>
    /// Reader for Valve's KeyValues text format (.vdf / .acf files of Steam). Values are strings or nested blocks
    /// (<see cref="Dictionary{TKey, TValue}"/> with case-insensitive keys).
    /// </summary>
    public static class Vdf
    {
        public static Dictionary<string, object> Parse(string text)
        {
            int i = 0;
            return Block(text ?? "", ref i, false);
        }

        /// <summary>The nested block <paramref name="key"/> of <paramref name="block"/>, or null.</summary>
        public static Dictionary<string, object> Child(this Dictionary<string, object> block, string key) =>
            block != null && block.TryGetValue(key, out var v) ? v as Dictionary<string, object> : null;

        /// <summary>The string value <paramref name="key"/> of <paramref name="block"/>, or null.</summary>
        public static string Value(this Dictionary<string, object> block, string key) =>
            block != null && block.TryGetValue(key, out var v) ? v as string : null;

        static Dictionary<string, object> Block(string s, ref int i, bool nested)
        {
            var d = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            while (true)
            {
                var key = Next(s, ref i, out bool keyBrace);
                if (key == null)
                {
                    if (nested) throw new FormatException("Unexpected end of the file.");
                    return d;
                }
                if (keyBrace)
                {
                    if (key == "}" && nested) return d;
                    throw new FormatException("Unexpected '" + key + "'.");
                }
                var value = Next(s, ref i, out bool valueBrace);
                if (value == null) throw new FormatException("Missing value for '" + key + "'.");
                if (valueBrace)
                {
                    if (value != "{") throw new FormatException("Unexpected '}' after '" + key + "'.");
                    d[key] = Block(s, ref i, true);
                }
                else d[key] = value;
            }
        }

        /// <summary>Next token: a quoted or plain string, or a brace (<paramref name="brace"/>). Null at the end.</summary>
        static string Next(string s, ref int i, out bool brace)
        {
            brace = false;
            while (i < s.Length)
            {
                char c = s[i];
                if (char.IsWhiteSpace(c)) { i++; continue; }
                if (c == '/' && i + 1 < s.Length && s[i + 1] == '/')
                {
                    while (i < s.Length && s[i] != '\n') i++;
                    continue;
                }
                break;
            }
            if (i >= s.Length) return null;
            if (s[i] == '{' || s[i] == '}') { brace = true; return s[i++].ToString(); }
            var sb = new StringBuilder();
            if (s[i] == '"')
            {
                i++;
                while (i < s.Length && s[i] != '"')
                {
                    char c = s[i++];
                    if (c == '\\' && i < s.Length)
                    {
                        char e = s[i++];
                        sb.Append(e == 'n' ? '\n' : e == 't' ? '\t' : e);
                    }
                    else sb.Append(c);
                }
                i++; // closing quote
                return sb.ToString();
            }
            while (i < s.Length && !char.IsWhiteSpace(s[i]) && s[i] != '"' && s[i] != '{' && s[i] != '}') sb.Append(s[i++]);
            return sb.ToString();
        }
    }
}
