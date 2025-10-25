using Serilog;

namespace Logging_Serilog_Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("logs/calculator.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            try
            {
                Log.Information("Calculator Application Started");

                Console.Write("Enter first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Log.Information("User entered first number: {Num1}", num1);

                Console.Write("Enter second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                Log.Information("User entered second number: {Num2}", num2);

                Console.Write("Enter operator (+, -, *, /): ");
                string op = Console.ReadLine();
                Log.Information("User entered operator: {Operator}", op);

                double result = 0;
                bool validOperation = true;

                switch (op)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":
                        if (num2 == 0)
                            throw new DivideByZeroException("Cannot divide by zero.");
                        result = num1 / num2;
                        break;
                    default:
                        validOperation = false;
                        Log.Warning("Invalid operator entered: {Operator}", op);
                        Console.WriteLine("Invalid operator!");
                        break;
                }

                if (validOperation)
                {
                    Log.Information("Calculation performed: {Num1} {Operator} {Num2} = {Result}", num1, op, num2, result);
                    Console.WriteLine($"Result: {result}");
                }
            }
            catch (FormatException ex)
            {
                Log.Error(ex, "Invalid number input format.");
                Console.WriteLine("Error: Please enter valid numeric values.");
            }
            catch (DivideByZeroException ex)
            {
                Log.Error(ex, "Attempted to divide by zero.");
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "An unexpected error occurred.");
                Console.WriteLine("An unexpected error occurred.");
            }
            finally
            {
                Log.Information("Calculator Application Ended");
                Log.CloseAndFlush();
            }
        }
    }
}
