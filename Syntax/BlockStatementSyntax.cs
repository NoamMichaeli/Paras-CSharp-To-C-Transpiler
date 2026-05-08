using System.Collections.Generic;

namespace TranspilerCore.Syntax
{
    public sealed class BlockStatementSyntax : StatementSyntax
    {
        public BlockStatementSyntax(List<StatementSyntax> statements)
        {
            Statements = statements;
        }

        public List<StatementSyntax> Statements { get; }
    }
}