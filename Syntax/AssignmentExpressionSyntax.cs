namespace TranspilerCore.Syntax
{
    public sealed class AssignmentExpressionSyntax : ExpressionSyntax
    {
        public AssignmentExpressionSyntax(string identifierName, ExpressionSyntax expression)
        {
            IdentifierName = identifierName;
            Expression = expression;
        }

        public string IdentifierName { get; }
        public ExpressionSyntax Expression { get; }
    }
}