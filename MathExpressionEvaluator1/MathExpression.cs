using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathExpressionEvaluator1
{
    public class MathExpression
    {
        public double LeftSideOperand { get; set; }
     
        public double RightSideOperand { get; set; }//property


        public MathOperations Operation { get; set; } //enum
    }
}
