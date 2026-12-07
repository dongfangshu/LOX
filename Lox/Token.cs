// Copyright Guangzhou Shiyue Game Technology Co., Ltd. All Rights Reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace Lox
{
    public class Token
    {
        public TokenType Type { get; }
        public string Lexeme { get; }
        public int Line {  get; }
        public Token(TokenType type,string lexeme,int line)
        {
            Type = type;
            Lexeme = lexeme;
            Line = line;
        }
        public override string ToString()
        {
            return $"Type:{Type} Lex:{Lexeme}";
        }
    }
}
