using System.Collections.Generic;
using System.Xml.Linq;

namespace TranspilerCore.Syntax
{
    public sealed class FunctionDeclarationSyntax : SyntaxNode
    {
        public FunctionDeclarationSyntax(
        string returnType,
        string name,
        List<ParameterSyntax> parameters,
        BlockStatementSyntax body)
        {
            ReturnType = returnType;
            Name = name;
            Parameters = parameters;
            Body = body;
        }

        public string ReturnType { get; }
        public string Name { get; }
        public List<ParameterSyntax> Parameters { get; }
        public BlockStatementSyntax Body { get; }
    }
}
