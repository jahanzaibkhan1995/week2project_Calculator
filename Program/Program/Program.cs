using Program;
using System;

class MainProgram
{
    //Properties 
    #region Properties 
    enum messagelist{
        Add =1,
        Subtract,
        Multiply,
        Divide,
        History,
        Exit
    }
    enum inputmessage
    {

    }
    static int ActionPerform = 0;
    static double result = 0.0;

    static bool IsContinue = true;
    static Calculator calculator;
    #endregion
    //Main Method
    #region Main Method 
    static void Main()
    {
        calculator = new Calculator();
        while (IsContinue)
        {
            ShowMessages();
            SelectOption();
            
        }

    }
    #endregion

    #region Different Method
    //Show Message Method
    static void ShowMessages()
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine("--------Calculator---------");
        Console.WriteLine("Chosse the Option:");
        Console.WriteLine($"{(int)messagelist.Add}:ADD");
        Console.WriteLine($"{(int)messagelist.Subtract}:SUBTRACT");
        Console.WriteLine($"{(int)messagelist.Multiply}:Multiply");
        Console.WriteLine($"{(int)messagelist.Divide}:Divide");
        Console.WriteLine($"{(int)messagelist.History}:History");
        Console.WriteLine($"{(int)messagelist.Exit}:Exit");
        
    }
    //Selection Method
    static void SelectOption()
    {
        double firstchoice = 0;
        double secondchoie = 0;
        Console.WriteLine("Please Enter Action you need to perform from about list :");
        ActionPerform = Convert.ToInt16(Console.ReadLine());

        if ((int)ActionPerform < 5)
        {
            Console.WriteLine("Enter First Number:");
            firstchoice = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter Second Number:");
            secondchoie = Convert.ToDouble(Console.ReadLine());
        }
        switch (ActionPerform)
        {
            case (int)messagelist.Add:
                calculator.Addiation(firstchoice, secondchoie);
                break;

            case (int)messagelist.Subtract:
                calculator.Subtract(firstchoice, secondchoie);
                break;

            case (int)messagelist.Multiply:
                calculator.Multiply(firstchoice, secondchoie);
                break;

            case (int)messagelist.Divide:
                calculator.Divide(firstchoice, secondchoie);
                break;

            case (int)messagelist.History:
                Console.WriteLine("History :");
                calculator.ShowHistory();
                break;

            case (int)messagelist.Exit:
                Console.WriteLine("Exiting ....");
                IsContinue = false;
                break;
            default:
                Console.WriteLine("Invalid option");
                break;

        }
    }
    #endregion
}