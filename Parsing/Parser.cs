using System.Collections.Generic;
using TranspilerCore.Syntax;
using TranspilerCore.Lexing;

namespace TranspilerCore.Parsing
{
    public sealed class Parser
    {
        
        private readonly List<Token> _tokens; //list of tokens produced by the lexer
        private int _position; //current token

        public Parser(List<Token> tokens)
        {
            _tokens = tokens;
        }

        private Token Current => Peek(0);

        private Token Peek(int offset)
        {
            int index = _position + offset;

            if (index >= _tokens.Count)
                return _tokens[_tokens.Count - 1];

            return _tokens[index];
        }

        private Token NextToken()
        {
            Token current = Current;
            _position++;
            return current;
        }

        private Token Match(TokenKind kind)
        {
            if (Current.Kind == kind) //kind is the expected token
                return NextToken();

            return new Token(kind, "", null, Current.Position, Current.Line, Current.Column);
        }


        public CompilationUnitSyntax ParseCompilationUnit()
        {
            var functions = new List<FunctionDeclarationSyntax>();
            var statements = new List<StatementSyntax>();

            while (Current.Kind != TokenKind.EndOfFile)
            {
                if (IsFunctionDeclaration())
                    functions.Add(ParseFunctionDeclaration());
                else
                    statements.Add(ParseStatement());
            }

            return new CompilationUnitSyntax(functions, statements);
        }


        private StatementSyntax ParseStatement()
        {
            if (Current.Kind == TokenKind.LBrace)
                return ParseBlockStatement();

            if (Current.Kind == TokenKind.KwFor)
                return ParseForStatement();

            if (Current.Kind == TokenKind.KwWhile)
                return ParseWhileStatement();

            if (Current.Kind == TokenKind.KwDo)
                return ParseDoWhileStatement();

            if (Current.Kind == TokenKind.KwReturn)
                return ParseReturnStatement();

            if (Current.Kind == TokenKind.KwInt ||
                Current.Kind == TokenKind.KwDouble ||
                Current.Kind == TokenKind.KwBool)
                return ParseVariableDeclarationStatement();

            return ParseExpressionStatement();
        }

        private bool IsFunctionDeclaration()
        {
            bool isType =
                Current.Kind == TokenKind.KwInt ||
                Current.Kind == TokenKind.KwDouble ||
                Current.Kind == TokenKind.KwBool ||
                Current.Kind == TokenKind.KwVoid;

            if (!isType)
                return false;

            if (Peek(1).Kind != TokenKind.Identifier)
                return false;

            return Peek(2).Kind == TokenKind.LParen;
        }

        private FunctionDeclarationSyntax ParseFunctionDeclaration()
        {

            //
            var returnTypeToken = NextToken();
            var nameToken = Match(TokenKind.Identifier);

            Match(TokenKind.LParen);
            var parameters = ParseParametersList();
            Match(TokenKind.RParen);

            var body = (BlockStatementSyntax)ParseBlockStatement();

            return new FunctionDeclarationSyntax(
                returnTypeToken.Text,
                nameToken.Text,
                parameters,
                body);
        }

        private List<ParameterSyntax> ParseParametersList()
        {
            var parameters = new List<ParameterSyntax>();
            if(Current.Kind == TokenKind.RParen)
            {
                return parameters;
            }

            parameters.Add(ParseParameter());

            while(Current.Kind == TokenKind.Comma)
            {
                Match(TokenKind.Comma);
                parameters.Add(ParseParameter());
            }

            return parameters;
        }

        private ParameterSyntax ParseParameter()
        {
            var type = NextToken();
            var name = Match(TokenKind.Identifier);
            return new ParameterSyntax(type.Text, name.Text);
        }

        private StatementSyntax ParseDoWhileStatement()
        {
            Match(TokenKind.KwDo);
            var body = ParseStatement();
            Match(TokenKind.KwWhile);
            Match(TokenKind.LParen);
            var condition = ParseExpression();
            Match(TokenKind.RParen);
            Match(TokenKind.Semicolon);

            return new DoWhileStatementSyntax(body, condition);
        }

        private StatementSyntax ParseForStatement()
        {
            Match(TokenKind.KwFor);
            Match(TokenKind.LParen);

            var initializer = ParseExpression();
            Match(TokenKind.Semicolon);

            var condition = ParseExpression();
            Match(TokenKind.Semicolon);

            var increment = ParseExpression();
            Match(TokenKind.RParen);

            var body = ParseStatement();

            return new ForStatementSyntax(initializer, condition, increment, body);
        }

        private StatementSyntax ParseReturnStatement()
        {
            Match(TokenKind.KwReturn);
            var expression = ParseExpression();
            Match(TokenKind.Semicolon);

            return new ReturnStatementSyntax(expression);
        }

        private StatementSyntax ParseWhileStatement()
        {
            Match(TokenKind.KwWhile);
            Match(TokenKind.LParen);
            var condition = ParseExpression();
            Match(TokenKind.RParen);
            var body = ParseStatement();

            return new WhileStatementSyntax(condition, body);
        }

        private StatementSyntax ParseVariableDeclarationStatement()
        {
            var typeToken = NextToken();
            var nameToken = Match(TokenKind.Identifier);
            Match(TokenKind.Assign);
            var initializer = ParseExpression();
            Match(TokenKind.Semicolon);

            return new VariableDeclarationStatementSyntax(
                typeToken.Text,
                nameToken.Text,
                initializer);
        }

        private StatementSyntax ParseBlockStatement()
        {
            var statements = new List<StatementSyntax>();

            Match(TokenKind.LBrace);

            while (Current.Kind != TokenKind.RBrace &&
                   Current.Kind != TokenKind.EndOfFile)
            {
                statements.Add(ParseStatement());
            }

            Match(TokenKind.RBrace);

            return new BlockStatementSyntax(statements);
        }

        private StatementSyntax ParseExpressionStatement()
        {
            var expression = ParseExpression();
            Match(TokenKind.Semicolon);

            return new ExpressionStatementSyntax(expression);
        }

        private ExpressionSyntax ParseExpression()
        {
            return ParseAssignmentExpression();
        }

        private ExpressionSyntax ParseAssignmentExpression()
        {
            if (Current.Kind == TokenKind.Identifier && Peek(1).Kind == TokenKind.Assign)
            {
                var identifier = NextToken();
                Match(TokenKind.Assign);
                var right = ParseAssignmentExpression();

                return new AssignmentExpressionSyntax(identifier.Text, right);
            }
            return ParseLogicalOrExpression();
        }

        private ExpressionSyntax ParseLogicalOrExpression()
        {
            var left = ParseLogicalAndExpression();

            while (Current.Kind == TokenKind.OrOr)
            {
                var op = NextToken(); //operator
                var right = ParseLogicalAndExpression();
                left = new BinaryExpressionSyntax(left, op.Text, right);
            }

            return left;
        }

        private ExpressionSyntax ParseLogicalAndExpression()
        {
            var left = ParseEqualityExpression();

            while (Current.Kind == TokenKind.AndAnd)
            {
                var op = NextToken();
                var right = ParseEqualityExpression();
                left = new BinaryExpressionSyntax(left, op.Text, right);
            }

            return left;
        }

        private ExpressionSyntax ParseEqualityExpression()
        {
            var left = ParseRelationalExpression();

            while (Current.Kind == TokenKind.EqualEqual ||
                   Current.Kind == TokenKind.BangEqual)
            {
                var op = NextToken();
                var right = ParseRelationalExpression();
                left = new BinaryExpressionSyntax(left, op.Text, right);
            }

            return left;
        }

        private ExpressionSyntax ParseRelationalExpression()
        {
            var left = ParseAdditiveExpression();

            while (Current.Kind == TokenKind.Less ||
                   Current.Kind == TokenKind.LessEqual ||
                   Current.Kind == TokenKind.Greater ||
                   Current.Kind == TokenKind.GreaterEqual)
            {
                var op = NextToken();
                var right = ParseAdditiveExpression();
                left = new BinaryExpressionSyntax(left, op.Text, right);
            }

            return left;
        }

        private ExpressionSyntax ParseAdditiveExpression()
        {
            var left = ParseMultiplicativeExpression();

            while (Current.Kind == TokenKind.Plus ||
                   Current.Kind == TokenKind.Minus)
            {
                var op = NextToken();
                var right = ParseMultiplicativeExpression();
                left = new BinaryExpressionSyntax(left, op.Text, right);
            }

            return left;
        }

        private ExpressionSyntax ParseMultiplicativeExpression()
        {
            var left = ParsePrimaryExpression();

            while (Current.Kind == TokenKind.Star ||
                   Current.Kind == TokenKind.Slash ||
                   Current.Kind == TokenKind.Percent)
            {
                var op = NextToken();
                var right = ParsePrimaryExpression();
                left = new BinaryExpressionSyntax(left, op.Text, right);
            }

            return left;
        }

        private ExpressionSyntax ParsePrimaryExpression()
        {
            if (Current.Kind == TokenKind.LParen)
            {
                Match(TokenKind.LParen);
                var expression = ParseExpression();
                Match(TokenKind.RParen);

                return new ParenthesizedExpressionSyntax(expression);
            }

            
            if(Current.Kind == TokenKind.Identifier)
            {
                if(Peek(1).Kind == TokenKind.LParen)
                {
                    return ParseCallExpression();
                }
                var identifier = NextToken();
                return new IdentifierExpressionSyntax(identifier.Text);
            }
                
            

            if (Current.Kind == TokenKind.IntLiteral ||
                Current.Kind == TokenKind.DoubleLiteral ||
                Current.Kind == TokenKind.KwTrue ||
                Current.Kind == TokenKind.KwFalse)
            {
                var literal = NextToken();
                return new LiteralExpressionSyntax(literal.Value);
            }

            NextToken();
            return new LiteralExpressionSyntax(null);
        }

        private ExpressionSyntax ParseCallExpression()
        {
            var nameToken = Match(TokenKind.Identifier);
            Match(TokenKind.LParen);
            var arguments = ParseArgumentList();
            Match(TokenKind.RParen);
            return new CallExpressionSyntax(nameToken.Text, arguments);
        }

        private List<ExpressionSyntax> ParseArgumentList()
        {
            var arguments = new List<ExpressionSyntax>();
            if (Current.Kind == TokenKind.RParen)
            {
                return arguments;
            }

            arguments.Add(ParseExpression());

            while (Current.Kind == TokenKind.Comma)
            {
                Match(TokenKind.Comma);
                arguments.Add(ParseExpression());
            }

            return arguments;
        }
    }

    
}