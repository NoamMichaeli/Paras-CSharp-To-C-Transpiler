using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Linq;

namespace TranspilerCore.Lexing
{
    public sealed class Lexer
    {
        private static readonly Dictionary<(LexState, CharClass), Transition> _transitions = new();
        private static readonly CharClass[] AllChars = Enum.GetValues<CharClass>();

        private readonly string _text;
        private int _pos;
        private int _line = 1;
        private int _col = 1;
        private char Current => _pos >= _text.Length ? '\0' : _text[_pos];


        public Lexer(string text)
        {
            _text = text ?? "";
        }
        static Lexer()
        {
            Add(LexState.Start, CharClass.Letter, LexState.Identifier, true, EmitAction.None);
            Add(LexState.Start, CharClass.Underscore, LexState.Identifier, true, EmitAction.None);

            Add(LexState.Start, CharClass.Digit, LexState.NumberInt, true, EmitAction.None);


            Add(LexState.Identifier, CharClass.Letter, LexState.Identifier, true, EmitAction.None);
            Add(LexState.Identifier, CharClass.Digit, LexState.Identifier, true, EmitAction.None);
            Add(LexState.Identifier, CharClass.Underscore, LexState.Identifier, true, EmitAction.None);

            AddIdentifierBoundaries();

            AddNumberTransitions();

            AddPotentialDoubleOperator(CharClass.Equal, CharClass.Equal, LexState.Equal, EmitAction.EmitAssign, EmitAction.EmitEqualsEquals);
            AddPotentialDoubleOperator(CharClass.Bang, CharClass.Equal, LexState.Bang, EmitAction.EmitBang, EmitAction.EmitBangEquals);
            AddPotentialDoubleOperator(CharClass.Plus, CharClass.Plus, LexState.Plus, EmitAction.EmitPlus, EmitAction.EmitPlusPlus);
            AddPotentialDoubleOperator(CharClass.Minus, CharClass.Minus, LexState.Minus, EmitAction.EmitMinus, EmitAction.EmitMinusMinus);
            AddPotentialDoubleOperator(CharClass.Less, CharClass.Equal, LexState.Less, EmitAction.EmitLess, EmitAction.EmitLessEquals);
            AddPotentialDoubleOperator(CharClass.Greater, CharClass.Equal, LexState.Greater, EmitAction.EmitGreater, EmitAction.EmitGreaterEquals);
            AddPotentialDoubleOperator(CharClass.Ampersand, CharClass.Ampersand, LexState.Ampersand, EmitAction.None, EmitAction.EmitAndAnd);
            AddPotentialDoubleOperator(CharClass.Pipe, CharClass.Pipe, LexState.Pipe, EmitAction.None, EmitAction.EmitOrOr);

            Add(LexState.Start, CharClass.Star, LexState.Done, true, EmitAction.EmitStar);
            Add(LexState.Start, CharClass.Slash, LexState.Done, true, EmitAction.EmitSlash);
            Add(LexState.Start, CharClass.Percent, LexState.Done, true, EmitAction.EmitPercent);
            Add(LexState.Start, CharClass.LParen, LexState.Done, true, EmitAction.EmitLParen);
            Add(LexState.Start, CharClass.RParen, LexState.Done, true, EmitAction.EmitRParen);
            Add(LexState.Start, CharClass.LBrace, LexState.Done, true, EmitAction.EmitLBrace);
            Add(LexState.Start, CharClass.RBrace, LexState.Done, true, EmitAction.EmitRBrace);
            Add(LexState.Start, CharClass.Semicolon, LexState.Done, true, EmitAction.EmitSemicolon);
            Add(LexState.Start, CharClass.Comma, LexState.Done, true, EmitAction.EmitComma);
        }

        
        private static void Add(LexState state, CharClass cc, LexState next, bool consume, EmitAction emit)
            => _transitions[(state, cc)] = new Transition(next, consume, emit);

        private static void AddIdentifierBoundaries()
        {
            var validInternal = new[] { CharClass.Letter, CharClass.Digit, CharClass.Underscore };
            foreach (var cc in AllChars)
                if (!validInternal.Contains(cc))
                    Add(LexState.Identifier, cc, LexState.Done, false, EmitAction.EmitIdentifierOrKeyword);
        }

        private static void AddNumberTransitions()
        {
            Add(LexState.NumberInt, CharClass.Digit, LexState.NumberInt, true, EmitAction.None);
            Add(LexState.NumberInt, CharClass.Dot, LexState.NumberFraction, true, EmitAction.None);
            Add(LexState.NumberFraction, CharClass.Digit, LexState.NumberFraction, true, EmitAction.None);

            foreach (var cc in AllChars)
            {
                if (cc != CharClass.Digit && cc != CharClass.Dot)
                    Add(LexState.NumberInt, cc, LexState.Done, false, EmitAction.EmitIntLiteral);
                if (cc != CharClass.Digit)
                    Add(LexState.NumberFraction, cc, LexState.Done, false, EmitAction.EmitDoubleLiteral);
            }
        }
        private static void AddPotentialDoubleOperator(CharClass first, CharClass second, LexState inter, EmitAction single, EmitAction doubleEmit)
        {
            Add(LexState.Start, first, inter, true, EmitAction.None);
            Add(inter, second, LexState.Done, true, doubleEmit);
            foreach (var cc in AllChars)
                if (cc != second)
                    Add(inter, cc, LexState.Done, false, single);
        }

        private void Advance()
        {

            if (Current == '\0')
                return;

            if (Current == '\n')
            {
                _pos++;
                _line++;
                _col = 1;
                return;
            }

            _pos++;
            _col++;
        }

        private static readonly Dictionary<char, CharClass> SymbolMap = new()
        {
            ['\0'] = CharClass.Eof,
            ['_'] = CharClass.Underscore,
            ['.'] = CharClass.Dot,
            ['+'] = CharClass.Plus,
            ['-'] = CharClass.Minus,
            ['='] = CharClass.Equal,
            ['!'] = CharClass.Bang,
            ['<'] = CharClass.Less,
            ['>'] = CharClass.Greater,
            ['&'] = CharClass.Ampersand,
            ['|'] = CharClass.Pipe,
            ['*'] = CharClass.Star,
            ['/'] = CharClass.Slash,
            ['%'] = CharClass.Percent,
            ['('] = CharClass.LParen,
            [')'] = CharClass.RParen,
            ['{'] = CharClass.LBrace,
            ['}'] = CharClass.RBrace,
            [';'] = CharClass.Semicolon,
            [','] = CharClass.Comma

        };

        private static CharClass Classify(char c)
        {
            //check if the char is i a specific symbol
            if (SymbolMap.TryGetValue(c, out var cc))
                return cc;
            //check general categories
            if (char.IsWhiteSpace(c))
                return CharClass.Whitespace;
            if (char.IsLetter(c))
                return CharClass.Letter;
            if (char.IsDigit(c))
                return CharClass.Digit;
            // if did not identified
            return CharClass.Other;
        }

        public Token NextToken()
        {
            while (char.IsWhiteSpace(Current))
                //skip whitespaces
                Advance();

            int startPos = _pos;
            int startLine = _line;
            int startCol = _col;


            if (Current == '\0')
                return new Token(TokenKind.EndOfFile, "", null, startPos, startLine, startCol);

            //currenty in the start of identifying the token
            var state = LexState.Start;
            var sb = new StringBuilder();

            while (true)
            {
                var cc = Classify(Current);


                if (!_transitions.TryGetValue((state, cc), out var tr)) //put the result in tr
                    break;

                //if current character is part of the current token
                //if Current is not null terminator, do not append NULL to the token
                //check to not append a whiteSpace, clean data
                if (tr.Consume && Current != '\0' && !char.IsWhiteSpace(Current))
                    sb.Append(Current);

                // consume - there are more chars left
                // else, reached to an end of a token
                if (tr.Consume)
                    Advance();

                if (tr.Emit != EmitAction.None)
                {
                    string text = sb.ToString();
                    return ProduceToken(tr.Emit, text, startPos, startLine, startCol);
                }
                state = tr.NextState;

                if (state == LexState.Error)
                    break;
            }


            char bad = Current;
            Advance();
            return new Token(TokenKind.BadToken, bad.ToString(), null, startPos, startLine, startCol);
        }

        private static readonly Dictionary<EmitAction, TokenKind> ActionToKindMap = new()
        {
            //Math operators
            [EmitAction.EmitAssign] = TokenKind.Assign,
            [EmitAction.EmitPlus] = TokenKind.Plus,
            [EmitAction.EmitPlusPlus] = TokenKind.PlusPlus,
            [EmitAction.EmitMinus] = TokenKind.Minus,
            [EmitAction.EmitMinusMinus] = TokenKind.MinusMinus,
            [EmitAction.EmitStar] = TokenKind.Star,
            [EmitAction.EmitSlash] = TokenKind.Slash,
            [EmitAction.EmitPercent] = TokenKind.Percent,


            //IfOperators
            [EmitAction.EmitEqualsEquals] = TokenKind.EqualEqual,
            [EmitAction.EmitBangEquals] = TokenKind.BangEqual,
            [EmitAction.EmitLess] = TokenKind.Less,
            [EmitAction.EmitLessEquals] = TokenKind.LessEqual,
            [EmitAction.EmitGreater] = TokenKind.Greater,
            [EmitAction.EmitGreaterEquals] = TokenKind.GreaterEqual,
            [EmitAction.EmitAndAnd] = TokenKind.AndAnd,
            [EmitAction.EmitOrOr] = TokenKind.OrOr,


            //Punctuation marks
            [EmitAction.EmitSemicolon] = TokenKind.Semicolon,
            [EmitAction.EmitLParen] = TokenKind.LParen,
            [EmitAction.EmitRParen] = TokenKind.RParen,
            [EmitAction.EmitLBrace] = TokenKind.LBrace,
            [EmitAction.EmitRBrace] = TokenKind.RBrace,
            [EmitAction.EmitComma] = TokenKind.Comma
        };

        private Token ProduceToken(EmitAction action, string text, int pos, int line, int col)
        {
            // 1. טיפול במקרים מיוחדים הדורשים לוגיקה (Parsing או Keywords)
            if (action == EmitAction.EmitIdentifierOrKeyword)
                return new Token(KeywordOrIdentifier(text), text, GetBoolValue(text), pos, line, col);

            if (action == EmitAction.EmitIntLiteral)
                return new Token(TokenKind.IntLiteral, text, int.Parse(text), pos, line, col);

            if (action == EmitAction.EmitDoubleLiteral)
                return new Token(TokenKind.DoubleLiteral, text, double.Parse(text), pos, line, col);

            // 2. כל שאר האופרטורים והסימנים נשלפים מהמילון בשורה אחת!
            if (ActionToKindMap.TryGetValue(action, out var kind))
            {
                return new Token(kind, text, null, pos, line, col);
            }

            return new Token(TokenKind.BadToken, text, null, pos, line, col);
        }

        private object? GetBoolValue(string text) => text switch { "true" => true, "false" => false, _ => null };


        public List<Token> LexAll()
        {
            // create a list to hold the data of each token
            var tokens = new List<Token>();

            while (true)
            {
                var token = NextToken();
                tokens.Add(token);

                if (token.Kind == TokenKind.EndOfFile)
                    return tokens;
            }
        }

        private static readonly Dictionary<string, TokenKind> TokenMap = new()
        {
            ["int"] = TokenKind.KwInt,
            ["double"] = TokenKind.KwDouble,
            ["bool"] = TokenKind.KwBool,
            ["void"] = TokenKind.KwVoid,
            ["for"] = TokenKind.KwFor,
            ["while"] = TokenKind.KwWhile,
            ["do"] = TokenKind.KwDo,
            ["return"] = TokenKind.KwReturn,
            ["true"] = TokenKind.KwTrue,
            ["false"] = TokenKind.KwFalse,
            ["_"] = TokenKind.Identifier,
        };

        private static TokenKind KeywordOrIdentifier(string text)
        {
            // Check our dictionary. If it's in there, return the Keyword kind.
            if (TokenMap.TryGetValue(text, out var kind))
                return kind;

            // If it's not a keyword, it's just a regular variable name (Identifier).
            return TokenKind.Identifier;
        }
    }
}
