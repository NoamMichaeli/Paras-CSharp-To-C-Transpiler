using System.Text;
using TranspilerCore.Syntax;

namespace TranspilerCore.CodeGen
{
    public sealed class CCodeGenerator
    {
        private readonly StringBuilder _sb = new();
        private int _indentLevel = 0;

        public string Generate(CompilationUnitSyntax root)
        {
            _sb.Clear();
            _indentLevel = 0;

            WriteLine("#include <stdio.h>");
            WriteLine();

            foreach (var function in root.Functions)
            {
                GenerateFunction(function);
                WriteLine();
            }

            WriteLine("int main(void)");
            WriteLine("{");
            Indent();

            foreach (var statement in root.Statements)
            {
                GenerateStatement(statement);
            }

            WriteLine("return 0;");
            Unindent();
            WriteLine("}");

            return _sb.ToString();
        }

        private void Write(string text)
        {
            _sb.Append(text);
        }

        private void WriteLine(string text = "")
        {
            if (text.Length == 0)
            {
                _sb.AppendLine();
                return;
            }

            _sb.Append(new string(' ', _indentLevel * 4));
            _sb.AppendLine(text);
        }

        private void Indent()
        {
            _indentLevel++;
        }

        private void Unindent()
        {
            if (_indentLevel > 0)
                _indentLevel--;
        }

        private void GenerateFunction(FunctionDeclarationSyntax function)
        {
            string parametersText = GenerateParameterList(function.Parameters);

            WriteLine($"{function.ReturnType} {function.Name}({parametersText})");
            GenerateBlockStatement(function.Body);
        }

        private string GenerateParameterList(List<ParameterSyntax> parameters)
        {
            var parts = new List<string>();

            foreach (var parameter in parameters)
            {
                parts.Add($"{parameter.TypeName} {parameter.Name}");
            }

            return string.Join(", ", parts);
        }

        private void GenerateStatement(StatementSyntax statement)
        {
            if (statement is VariableDeclarationStatementSyntax variableDeclaration)
            {
                GenerateVariableDeclarationStatement(variableDeclaration);
                return;
            }
            if (statement is ReturnStatementSyntax returnStatement)
            {
                GenerateReturnStatement(returnStatement);
                return;
            }

            if (statement is BlockStatementSyntax blockStatement)
            {
                GenerateBlockStatement(blockStatement);
                return;
            }

            if (statement is ExpressionStatementSyntax expressionStatement)
            {
                GenerateExpressionStatement(expressionStatement);
                return;
            }

            WriteLine("/* unsupported statement */");
        }

        private void GenerateVariableDeclarationStatement(VariableDeclarationStatementSyntax statement)
        {
            string initializer = GenerateExpression(statement.Initializer);
            WriteLine($"{statement.TypeName} {statement.VariableName} = {initializer};");
        }

        private void GenerateReturnStatement(ReturnStatementSyntax statement)
        {
            string expression = GenerateExpression(statement.Expression);
            WriteLine($"return {expression};");
        }

        private void GenerateBlockStatement(BlockStatementSyntax statement)
        {
            WriteLine("{");
            Indent();

            foreach (var innerStatement in statement.Statements)
            {
                GenerateStatement(innerStatement);
            }

            Unindent();
            WriteLine("}");
        }

        private void GenerateExpressionStatement(ExpressionStatementSyntax statement)
        {
            string expression = GenerateExpression(statement.Expression);
            WriteLine($"{expression};");
        }

        private string GenerateExpression(ExpressionSyntax expression)
        {
            if (expression is IdentifierExpressionSyntax identifierExpression)
                return identifierExpression.Name;

            if (expression is LiteralExpressionSyntax literalExpression)
            {
                if (literalExpression.Value is bool boolValue)
                    return boolValue ? "true" : "false";

                if (literalExpression.Value is null)
                    return "0";

                return literalExpression.Value.ToString() ?? "0";
            }

            if (expression is BinaryExpressionSyntax binaryExpression)
            {
                string left = GenerateExpression(binaryExpression.Left);
                string right = GenerateExpression(binaryExpression.Right);
                return $"{left} {binaryExpression.OperatorText} {right}";
            }

            if (expression is AssignmentExpressionSyntax assignmentExpression)
            {
                string right = GenerateExpression(assignmentExpression.Expression);
                return $"{assignmentExpression.IdentifierName} = {right}";
            }

            if (expression is ParenthesizedExpressionSyntax parenthesizedExpression)
            {
                string inner = GenerateExpression(parenthesizedExpression.Expression);
                return $"({inner})";
            }

            if (expression is CallExpressionSyntax callExpression)
            {
                var arguments = new List<string>();

                foreach (var argument in callExpression.Arguments)
                {
                    arguments.Add(GenerateExpression(argument));
                }

                return $"{callExpression.FunctionName}({string.Join(", ", arguments)})";
            }

            return "/* unsupported expression */";
        }
    }
}