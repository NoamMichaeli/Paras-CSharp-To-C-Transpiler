namespace TranspilerCore.Syntax
{
    public sealed class ForStatementSyntax : StatementSyntax
    {
        public ForStatementSyntax(
            ExpressionSyntax initializer,
            ExpressionSyntax condition,
            ExpressionSyntax increment,
            StatementSyntax body)
        {
            Initializer = initializer;
            Condition = condition;
            Increment = increment;
            Body = body;
        }

        public ExpressionSyntax Initializer { get; }
        public ExpressionSyntax Condition { get; }
        public ExpressionSyntax Increment { get; }
        public StatementSyntax Body { get; }
    }
}