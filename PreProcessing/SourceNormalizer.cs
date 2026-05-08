using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace TranspilerCore.Preprocessing
{
    public static class SourceNormalizer
    {
        
        private static readonly HashSet<string> MethodModifiers = new(StringComparer.Ordinal)
        {
            "public", "private", "static", "void"
        };

        public static string Normalize(string source)
        {
            if (string.IsNullOrWhiteSpace(source)) return string.Empty;

            var functions = new StringBuilder();
            var topLevelStatements = new StringBuilder();

            NormalizeRange(source, 0, source.Length, functions, topLevelStatements);

            var result = new StringBuilder();
            if (functions.Length > 0) result.AppendLine(functions.ToString().Trim());
            if (functions.Length > 0 && topLevelStatements.Length > 0) result.AppendLine();
            if (topLevelStatements.Length > 0) result.AppendLine(topLevelStatements.ToString().Trim());

            return result.ToString().Trim();
        }

        private static void NormalizeRange(string source, int start, int end, StringBuilder functions, StringBuilder topLevelStatements)
        {
            int i = start;
            while (i < end)
            {
                //skip white spaces at the beginning
                while (i < end && char.IsWhiteSpace(source[i])) i++;
                if (i >= end) break;

                // 1. כניסה לבלוקים (Namespace/Class)
                if (StartsWithKeyword(source, i, end, "namespace") || StartsWithKeyword(source, i, end, "class"))
                {
                    if (TryGetWrappedBlock(source, i, end, out int bodyStart, out int bodyEnd, out int nextIndex))
                    {
                        NormalizeRange(source, bodyStart, bodyEnd, functions, topLevelStatements);
                        i = nextIndex;
                        continue;
                    }
                }

                // 2. זיהוי פונקציות
                if (TryParseMethod(source, i, end, out MethodInfo method))
                {
                    if (method.Name == "Main")
                        AppendMainBody(topLevelStatements, method.BodyInnerText);
                    else
                        AppendFunction(functions, method);

                    i = method.NextIndex;
                    continue;
                }

                // 3. אם זה לא פונקציה ולא קלאס - פשוט מתקדמים (מדלגים על שורות בודדות כמו using)
                i = SkipToNextRelevant(source, i, end);
            }
        }

        //here
        private static bool TryParseMethod(string source, int start, int end, out MethodInfo method)
        {
            method = default;
            int parenOpen = source.IndexOf('(', start, end - start);
            if (parenOpen < 0) return false;

            // בדיקה שאין סגירת בלוק או פסיק לפני הסוגריים (שלא נחשוב שזו פקודה רגילה)
            for (int k = start; k < parenOpen; k++)
                if (source[k] == ';' || source[k] == '}') return false;

            int parenClose = FindMatchingChar(source, parenOpen, end, '(', ')');
            if (parenClose < 0) return false;

            int bodyOpen = parenClose + 1;
            while (bodyOpen < end && char.IsWhiteSpace(source[bodyOpen])) bodyOpen++;
            if (bodyOpen >= end || source[bodyOpen] != '{') return false;

            int bodyClose = FindMatchingChar(source, bodyOpen, end, '{', '}');
            if (bodyClose < 0) return false;

            // חילוץ שם וטיפוס
            string header = source.Substring(start, parenOpen - start).Trim();
            string[] parts = header.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return false;

            string name = parts[parts.Length - 1];
            if (IsControlKeyword(name))
                return false;
            string returnType = parts[parts.Length - 2];

            string @params = source.Substring(parenOpen + 1, parenClose - parenOpen - 1).Trim();
            string body = source.Substring(bodyOpen + 1, bodyClose - bodyOpen - 1).Trim();

            method = new MethodInfo(name, returnType, @params, body, bodyClose + 1);
            return true;
        }

        private static int FindMatchingChar(string source, int start, int end, char open, char close)
        {
            int depth = 0;
            for (int i = start; i < end; i++)
            {
                if (source[i] == open) depth++;
                else if (source[i] == close)
                {
                    depth--;
                    if (depth == 0) return i;
                }
            }
            return -1;
        }

        private static bool IsControlKeyword(string word)
        {
            return word == "for" ||
                   word == "while" ||
                   word == "if" ||
                   word == "switch" ||
                   word == "catch";
        }

        private static bool TryGetWrappedBlock(string source, int start, int end, out int bStart, out int bEnd, out int next)
        {
            //if returns false, have valid values
            bStart = bEnd = -1; next = start;

            int open = source.IndexOf('{', start, end - start);
            if (open < 0) return false;
            int close = FindMatchingChar(source, open, end, '{', '}');
            if (close < 0) return false;
            bStart = open + 1; bEnd = close; next = close + 1;
            return true;
        }

        private static int SkipToNextRelevant(string source, int i, int end)
        {
            while (i < end && source[i] != ';' && source[i] != '}') i++;
            return i + 1;
        }

        private static void AppendFunction(StringBuilder sb, MethodInfo m)
        {
            sb.AppendLine($"{m.ReturnType} {m.Name}({m.ParameterListText})\n{{\n{m.BodyInnerText}\n}}");
        }

        private static void AppendMainBody(StringBuilder sb, string body)
        {
            if (!string.IsNullOrWhiteSpace(body)) sb.AppendLine(body);
        }

        private static bool StartsWithKeyword(string source, int i, int end, string kw)
        {
            if (i + kw.Length > end) return false;

            
            if (source.Substring(i, kw.Length) != kw)
                return false;

            //if (i + kw.Length == end)
                //return true;

            char next = source[i + kw.Length];

            // For namespace/class, require a real separator after the keyword
            return char.IsWhiteSpace(next);

        }

        private readonly struct MethodInfo
        {
            public MethodInfo(string n, string r, string p, string b, int idx)
            { Name = n; ReturnType = r; ParameterListText = p; BodyInnerText = b; NextIndex = idx; }
            public string Name { get; }
            public string ReturnType { get; }
            public string ParameterListText { get; }
            public string BodyInnerText { get; }
            public int NextIndex { get; }
        }
    }
}