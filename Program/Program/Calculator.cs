using System;
using System.Collections.Generic;
using System.Text;

namespace Program
{
    internal class Calculator
    {
        //initialize List for History
        #region Properties
        List<string> History = new List<string>();
        #endregion
        //Public Method 
        #region Public Method 
        //Addiation Method
        public void Addiation(double firstchoice, double secondchoice)
        {
            double result = firstchoice +secondchoice;
            AddHistory($"{firstchoice}+{secondchoice}={result}");
            Console.WriteLine("......Adding ....");
            Console.WriteLine($"Results = {result}");
        }
        //Subtraction Method
        public void Subtract(double firstchoice, double secondchoice)
        {
            double result = firstchoice - secondchoice;
            AddHistory($"{firstchoice}-{secondchoice}={result}");
            Console.WriteLine("......Subtract ....");
            Console.WriteLine($"Result = {result}");
        }
        //Dividation Method
        public void Divide(double firstchoice, double secondchoice)
        {
            double result = firstchoice / secondchoice;
            AddHistory($"{firstchoice}/{secondchoice}={result}");
            Console.WriteLine("...... Divide ....");
            Console.WriteLine($"Result = {result}");
        }
        //Multiplication Method
        public void Multiply(double firstchoice, double secondchoice)
        {
            double result = firstchoice * secondchoice;
            AddHistory($"{firstchoice}*{secondchoice}={result}");
            Console.WriteLine("Adding ....");
            Console.WriteLine($"Result = {result}");
        }
        // Save Calculation in History Method
        public void AddHistory(string operation)
        {
            History.Add(operation);
        }
        //Showing History Method 
        public void ShowHistory()
        {
            foreach (string item in History)
            {
                Console.WriteLine(item);
            }
        }
        #endregion
    }

}
