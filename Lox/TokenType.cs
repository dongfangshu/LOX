// Copyright Guangzhou Shiyue Game Technology Co., Ltd. All Rights Reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace Lox
{
    public enum TokenType
    {
        LEFT_PAREN,//(
        RIGHT_PAREN,//)
        LEFT_BRACKET,//[
        RIGHT_BRACKET,//]
        LEFT_BRACE,//{
        RIGHT_BRACE,//}
        COMMA,//,
        DOT,//.
        MINUS,//-
        PLUS,//+
        SEMICOLON,//;
        SLASH,// /
        STAR,//*
        //Keywords
        AND,//and
        CLASS,//class
        ELSE,//else
        FALSE,//false
        FUN,
        FOR,//for
        IF,//if
        NIL,//nil
        OR,//or
        RETURN,//return
        SIPER,//super
        THIS,//this
        TRUE,//true
        VAR,//var
        WHILE,//while

        EQUAL,//=
        EQUAL_EQUAL,//==
        BANG,//!
        BANG_EQUAL,//!=
        GREATER,//>
        GREATER_EQUAL,//>=
        LESS,//<
        LESS_EQUAL,//<=
        STRING,//字符串
    }
}
