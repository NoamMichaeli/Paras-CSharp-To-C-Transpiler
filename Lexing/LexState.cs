namespace TranspilerCore.Lexing
{
    public enum LexState
    {
        Start,          
        Done,           
        Error,         
        Identifier,     
        NumberInt,      
        NumberFraction, 
        Equal,          
        Bang,           
        Less,           
        Greater,        
        Plus,           
        Minus,          
        Ampersand,      
        Pipe            
    }
}