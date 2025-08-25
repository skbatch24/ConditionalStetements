using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionalStetements
{
    /*
     * Conditional Statements are also called as decision making statements.
     * Based on some conditions we will print the statements,
     * In case if condition is true statements will be printed
     * Conditional Statements in c# are used to control the flows of our program 
     * based on certain conditions.
    Conditional Statements are further classified as 
    1)Conditional Branching.
    Based on some condition statements will be executed.
    if 
    else
    else if
    switch.
    simple if conditional statements:
    it states that if the condition is true it will execute the statemetns and resultant is 
    boolean format.
    syntax:
    if(condition)
    {
    statements;
    }

    2)if else:
    In if else conditional statements..
    if is executed then it prints the statements in case if "if" doesnot satisfies then it will
    execute else condition statements which does not have any condition
    so it directly prints the statements.
    syntax:
    if(Condition)
    {
    statements;
    }
    else
    {
    statements;
    }
    3)else if:
    Incase if statement does not satisfy then it will go to else if statements means
    else followed if conditional statement.
    syntax:
    if(condition)
    {
    statements;
    }
    else if(condition)
    {
    statements;
    }
    else
    {
    statements;
    }
    

    2)Conditional Looping:
     * 
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int a=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter a number");
            int b=int.Parse(Console.ReadLine());
            if(a>b)
            {
                Console.WriteLine("a is greater than b");
            }
            else if(a<b)
            {
                Console.WriteLine("a is less than b");
            }
            else
            {
                Console.WriteLine("a is equal to b");
            }
        }
    }
}
