// Copyright Guangzhou Shiyue Game Technology Co., Ltd. All Rights Reserved.

using System;
using System.Collections.Generic;
using System.Text;

namespace Lox
{
    public class ErrorInfo
    {
        public int Line;
        public string Info;

        public ErrorInfo(int line,string info)
        {
            this.Line = line;
            this.Info= info;
        }
    }
}
