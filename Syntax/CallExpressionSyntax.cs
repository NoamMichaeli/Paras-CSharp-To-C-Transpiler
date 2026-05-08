using System.Collections.Generic;

namespace TranspilerCore.Syntax
{
    public sealed class CallExpressionSyntax : ExpressionSyntax
    {
        public CallExpressionSyntax(string functionName, List<ExpressionSyntax> arguments)
        {
            FunctionName = functionName;
            Arguments = arguments;
        }

        public string FunctionName { get; }
        public List<ExpressionSyntax> Arguments { get; }
    }
}