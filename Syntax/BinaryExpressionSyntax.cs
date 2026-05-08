namespace TranspilerCore.Syntax
{
    public sealed class BinaryExpressionSyntax : ExpressionSyntax
    {
        public BinaryExpressionSyntax(ExpressionSyntax left, string operatorText, ExpressionSyntax right)
        {
            Left = left;
            OperatorText = operatorText;
            Right = right;
        }

        public ExpressionSyntax Left { get; }
        public string OperatorText { get; }
        public ExpressionSyntax Right { get; }
    }
}