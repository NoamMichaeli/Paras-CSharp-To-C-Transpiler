namespace TranspilerCore.Syntax
{
    public sealed class LiteralExpressionSyntax : ExpressionSyntax
    {
        public LiteralExpressionSyntax(object? value)
        {
            Value = value;
        }

        public object? Value { get; }
    }
}