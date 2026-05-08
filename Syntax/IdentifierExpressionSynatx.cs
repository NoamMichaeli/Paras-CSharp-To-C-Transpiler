namespace TranspilerCore.Syntax
{
    public sealed class IdentifierExpressionSyntax : ExpressionSyntax
    {
        public IdentifierExpressionSyntax(string name)
        {
            Name = name;
        }

        public string Name { get; }
    }
}