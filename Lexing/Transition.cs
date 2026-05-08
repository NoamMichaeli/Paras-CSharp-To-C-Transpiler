namespace TranspilerCore.Lexing
{
    public enum EmitAction
    {
        None,
        //KeyWords
        EmitIdentifierOrKeyword,
        EmitIntLiteral,
        EmitDoubleLiteral,
        
        //Operators
        EmitAssign,
        EmitEqualsEquals,

        EmitBang,
        EmitBangEquals,
        EmitLess,
        EmitLessEquals,

        EmitGreater,
        EmitGreaterEquals,

        EmitPlus,
        EmitPlusPlus,

        EmitMinus,
        EmitMinusMinus,

        EmitAndAnd,
        EmitOrOr,

        EmitStar,
        EmitSlash,
        EmitPercent,

        EmitLParen,
        EmitRParen,
        EmitLBrace,
        EmitRBrace,
        EmitSemicolon,
        EmitComma


    }

    public readonly record struct Transition(
        LexState NextState,
        bool Consume,
        EmitAction Emit
    );
}
