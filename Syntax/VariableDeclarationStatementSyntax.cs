namespace TranspilerCore.Syntax
{
    public sealed class VariableDeclarationStatementSyntax : StatementSyntax
    {
        public VariableDeclarationStatementSyntax(
            string typeName,
            string variableName,
            ExpressionSyntax initializer
            )
        {
            TypeName = typeName;
            VariableName = variableName;
            Initializer = initializer;
        }

        public string TypeName { get; }
        public string VariableName { get; }
        public ExpressionSyntax Initializer { get; }
    }
}