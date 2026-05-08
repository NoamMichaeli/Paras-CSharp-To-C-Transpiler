using System.Collections.Generic;

namespace TranspilerCore.Syntax
{
    public sealed class CompilationUnitSyntax : SyntaxNode
    {
        public CompilationUnitSyntax(
            List<FunctionDeclarationSyntax> functions,
            List<StatementSyntax> statements)
        {
            Functions = functions;
            Statements = statements;
        }

        public List<FunctionDeclarationSyntax> Functions { get; }
        public List<StatementSyntax> Statements { get; }
    }
}