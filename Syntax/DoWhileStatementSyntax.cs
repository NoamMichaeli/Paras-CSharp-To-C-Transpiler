namespace TranspilerCore.Syntax
{
    public sealed class DoWhileStatementSyntax : StatementSyntax
    {
        public DoWhileStatementSyntax(StatementSyntax body, ExpressionSyntax condition)
        {
            Body = body;
            Condition = condition;
        }

        public StatementSyntax Body { get; }
        public ExpressionSyntax Condition { get; }
    }
}