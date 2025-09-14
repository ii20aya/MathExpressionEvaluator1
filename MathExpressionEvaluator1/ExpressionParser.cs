using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathExpressionEvaluator1
{
    public  static class ExpressionParser
    {


        private const string mathsymbols = "+*/%^";
        public static MathExpression Parse(string tokens) // statc method so we can call it without creating an instance of the class , calling it by name of the class not creating an object
        {
            var expression = new MathExpression();
            string Token = string.Empty;
            bool leftsidecomplete = false;
            for (var i= 0; i < tokens.Length; i++)
            {
                var currentchar= tokens[i];
                if (char.IsDigit(currentchar))//if the first character of the token is a digit

                {
                    Token += currentchar;
                    if (i== tokens.Length -1 && leftsidecomplete== true) //if it's the last character in the string
                    {
                        
                            expression.RightSideOperand = double.Parse(Token);//convert the token to a double and assign it to the right operand
                       
                        break;
                    }
                   

                }
                else if ( mathsymbols.Contains(currentchar))
                {
                    if (leftsidecomplete==false)  // space exists between the left operand and the operator
                    {

                        expression.LeftSideOperand = double.Parse(Token);//convert the token to a double and assign it to the left operand
                        leftsidecomplete = true;
                        
                    }
                    expression.Operation = ParseMathOperation(currentchar.ToString());//convert the current character to a MathOperation enum and assign it to the operation
                    Token = string.Empty;
                    //else  //no space exists between the left operand and the operator
                    //{
                       
                    //    expression.Operation = ParseMathOperation(currentchar.ToString());//convert the current character to a MathOperation enum and assign it to the operation
                    //    Token = string.Empty; //reset the token 
                    //}

                }
                else if (currentchar == '-' && i >0 ) 
                {
                    if (expression.Operation == MathOperations.none)
                    {
                         expression.Operation = MathOperations.subtraction;
                       //expression.LeftSideOperand = double.Parse(Token);//convert the token to a double and assign it to the left operand
                        leftsidecomplete = true;
                        Token = string.Empty; //reset the token for the right operand
                    }

                    else  //- sign here mean it is a negative number
                    {
                        Token += currentchar; //append - to the token if it's the start of the left operand
                       
                    }

                   

                }
                else if (char.IsLetter(currentchar))
                {
                    Token += currentchar;
                    leftsidecomplete = true;
                }
               else if (currentchar == ' ' )
                {
                    if (leftsidecomplete==false )
                    {
                        expression.LeftSideOperand = double.Parse(Token);
                        Token = string.Empty;
                        leftsidecomplete = true;
                    }
                    else if (expression.Operation == MathOperations.none)
                    {
                        expression.Operation = ParseMathOperation(Token);
                        Token = string.Empty;
                    }
                    //Token += currentchar; 

                }
               
                else
                {
                   Token+=currentchar; //append - cae at the geginning of the token
                }
            }

            
            return expression;
        }

        private static MathOperations ParseMathOperation(string token)
        {
            switch (token.ToLower())
            {
                case "+":
                    return MathOperations.addition;
                case "*":
                    return MathOperations.multiplication;
                case "/":
                    return MathOperations.division;
                case "%":
                case "mod":
                    return MathOperations.modulus;
                case "^":
                case "pow":
                    return MathOperations.power;
                case "sin":
                    return MathOperations.sin;
                case "cos": 
                    return MathOperations.cos;
                case "tan":
                    return MathOperations.tan;


                default:
                    return MathOperations.none;
            }
        }
    }
}
