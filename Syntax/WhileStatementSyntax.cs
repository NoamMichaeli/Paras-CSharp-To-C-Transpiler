namespace TranspilerCore.Syntax
{
    public sealed class WhileStatementSyntax : StatementSyntax
    {
        public WhileStatementSyntax(ExpressionSyntax condition, StatementSyntax body)
        {
            Condition = condition;
            Body = body;
        }

        public ExpressionSyntax Condition { get; }
        public StatementSyntax Body { get; }
    }
}