// Copyright Guangzhou Shiyue Game Technology Co., Ltd. All Rights Reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace Lox
{
    public class Scanner
    {
        public CompilationResult Result = new();
        public string Source { get; }
        public List<Token> Tokens { get; } = new List<Token>();
        public int Start { get; set; } = 0;
        public int Current { get; set; } = 0;
        public int Line { get; set; } = 1;
        public Scanner(string source)
        {
            Source = source;
        }
        public void AddToken(TokenType type,string literal = "")
        {
            literal = string.IsNullOrEmpty(literal)? Source.Substring(Start,1):literal;
            Tokens.Add(new Token(type, literal,Line));
        }
        void ScanToken()
        {
            var c = Advance();
            switch (c)
            {
                case '(': AddToken(TokenType.LEFT_PAREN); break;
                case ')': AddToken(TokenType.RIGHT_PAREN); break;
                case '{': AddToken(TokenType.LEFT_BRACE); break;
                case '}': AddToken(TokenType.RIGHT_BRACE); break;
                case ',': AddToken(TokenType.COMMA); break;
                case '.': AddToken(TokenType.DOT); break;
                case '-': AddToken(TokenType.MINUS); break;
                case '+': AddToken(TokenType.PLUS); break;
                case ';': AddToken(TokenType.SEMICOLON); break;
                case '*': AddToken(TokenType.STAR); break;

                case '!':
                    AddToken(Match('=') ? TokenType.BANG_EQUAL : TokenType.BANG);
                    break;
                case '=':
                    AddToken(Match('=') ? TokenType.EQUAL_EQUAL : TokenType.EQUAL);
                    break;
                case '<':
                    AddToken(Match('=') ? TokenType.LESS_EQUAL : TokenType.LESS);
                    break;
                case '>':
                    AddToken(Match('=') ? TokenType.GREATER_EQUAL : TokenType.GREATER);
                    break;

                case '/':
                    if (Match('/'))
                    {
                        //comment
                        while (Peek() != '\n' && !IsAtEnd())
                        {
                            Advance();
                        }
                    }
                    else
                    {
                        AddToken(TokenType.SLASH);
                    }
                    break;
                case ' ':
                case '\r':
                case '\t':
                    break;

                case '\n':
                    Line++;
                    break;

                case '"':
                    ScannerString();
                    break;

                default:
                    Result.erros.Add(new ErrorInfo(1, "Unexpected character."));
                    break;
            }
        }
        char Advance()
        {
            return Source[Current++];
        }
        bool Match(char expected)
        {
            if (IsAtEnd())
            {
                return false;
            }
            var ret = Source[Current] == expected;
            if (ret)
            {
                Current++;
            }
            return ret;
        }
        char Peek()
        {
            if (IsAtEnd())
            {
                return '\0';
            }
            return Source[Current];
        }
        public bool IsAtEnd()
        {
            return Current >= Source.Length;
        }
        public void ScannerString()
        {
            while (Peek() != '"' && !IsAtEnd())
            {
                if (Peek() == '\n')
                {
                    Line++;
                }
                Advance();
            }
            //跳出来要么是peek到" 了  要么 走到end了
            if (IsAtEnd())
            {
                Result.erros.Add(new ErrorInfo(Line, "Unterminated string."));
                return;
            }
            Advance();//取"
            AddToken(TokenType.STRING, Source[(Start + 1)..(Current - 1)]);// "aaa"
        }

        public void ScanTokens()
        {
            while (!IsAtEnd())
            {
                Start = Current;
                ScanToken();
            }
        }
    }
}
