namespace TranspilerCore.Lexing
{
    public enum TokenKind
    {
        EndOfFile,      //reached end of file
        BadToken,       //bad sequence of characters

        Identifier,     //name of variable
        IntLiteral,     //number of type int
        DoubleLiteral,  //number of type double

        // Keywords
        KwInt,          // int
        KwDouble,       // double 
        KwBool,         // boolean
        KwVoid,         // void
        KwFor,          // for-loop
        KwWhile,        // while-loop
        KwDo,           // doWhile-loop
        KwReturn,       // return
        KwTrue,         // True
        KwFalse,        // False

        // Punctuation
        LParen, RParen,    // ()
        LBrace, RBrace,    // {}
        Semicolon,         // ;
        Comma,             // ,

        // math Operators
        Assign,             // '=' 
        Plus,               // '+'
        Minus,              // '-' 
        Star,               // '*'
        Slash,              // '/'
        Percent,            // '%'

        Bang,               // '!'
        AndAnd,             // '&&'
        OrOr,               // '||'

        EqualEqual,         // '=='
        BangEqual,          // '!='
        Less,               // '<'
        LessEqual,          // '<='
        Greater,            // '>'
        GreaterEqual,       // '>=' 

        PlusPlus,           // '++'
        MinusMinus          // '--'
    }
}
