using MathExpressionEvaluator1;
namespace MathExpressionEvaluator1
{
    internal class Program
    {
        static void Main(string[] args)
        
        {
            while (true)
            {
                Console.Write("Enter a math expression (or 'exit' to quit): ");
                var input = ExpressionParser.Parse(Console.ReadLine());
                Console.WriteLine($"leftside =: {input.LeftSideOperand}, operation =: {input.Operation}, rightside =: {input.RightSideOperand}");
                Console.WriteLine($"Result: {Evaluate(input)}");

            }
        }


        private static double Evaluate(MathExpression expression)
        {
            return expression.Operation switch
            {
                MathOperations.addition => expression.LeftSideOperand + expression.RightSideOperand,
                MathOperations.subtraction => expression.LeftSideOperand - expression.RightSideOperand,
                MathOperations.multiplication => expression.LeftSideOperand * expression.RightSideOperand,
                MathOperations.division => expression.LeftSideOperand / expression.RightSideOperand,
                MathOperations.modulus => expression.LeftSideOperand % expression.RightSideOperand,
                MathOperations.power => Math.Pow(expression.LeftSideOperand, expression.RightSideOperand),
                MathOperations.sin => Math.Sin(expression.LeftSideOperand),
                MathOperations.cos => Math.Cos(expression.LeftSideOperand),
                MathOperations.tan => Math.Tan(expression.LeftSideOperand),

                _ => throw new InvalidOperationException("Invalid math operation")
            };
        }
    }
}
