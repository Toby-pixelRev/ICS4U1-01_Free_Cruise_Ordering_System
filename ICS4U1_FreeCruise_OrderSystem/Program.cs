using System;

namespace ICS4U1_FreeCruise_OrderSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Free Cruise Ticket Prices :3");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Adults (18 years old+): $500 ");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Teens (13-17 years old): $350");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Kids (6-12 years old): $200 ");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Kids under 5 years old: FREE ");
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Free Cruise Ordering Program :3");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Welcome to Free Cruise Ordering Program. Please enter your name so the ordering process can begin.");
            Console.ForegroundColor = ConsoleColor.White;
            string username = Console.ReadLine();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Free Cruise Ordering Program :3");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Okay " + username + ", how many adults are attending this cruise?");
            int adultsnumber;
            Console.ForegroundColor = ConsoleColor.White;
            bool proper = int.TryParse(Console.ReadLine(), out adultsnumber);
            while (proper == false)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Please enter in a real number.");
                Console.ForegroundColor = ConsoleColor.White;
                proper = int.TryParse(Console.ReadLine(), out adultsnumber);
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Alright, and how many teens are attending this cruise?");
            int teensnumber;
            Console.ForegroundColor = ConsoleColor.White;
            proper = int.TryParse(Console.ReadLine(), out teensnumber);
            while (proper == false)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Please enter in a real number.");
                Console.ForegroundColor = ConsoleColor.White;
                proper = int.TryParse(Console.ReadLine(), out teensnumber);
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Great, and how many kids are attending this cruise");
            int kidsnumber;
            Console.ForegroundColor = ConsoleColor.White;
            proper = int.TryParse(Console.ReadLine(), out kidsnumber);
            while (proper == false)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Please enter in a real number.");
                Console.ForegroundColor = ConsoleColor.White;
                proper = int.TryParse(Console.ReadLine(), out kidsnumber);
            }
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Free Cruise Ordering Program :3");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Thank you so much for your patience, " + username + "! However, we want to make sure the ages of the kids you are bringing.");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("This is because, as shown on our order list, kids ages 5 and under are allowed to go on the cruise for free.");
            Console.ReadKey();
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Free Cruise Ordering Program :3");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Blue;
            int childrenunder5 = 0;
            for (int i = 1; i <= kidsnumber; i++)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Alrighty then " + username + ", please provide the age of child " + i);
                int age;
                Console.ForegroundColor = ConsoleColor.White;
                proper = int.TryParse(Console.ReadLine(), out age);
                while (proper == false)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Please enter in a real number.");
                    Console.ForegroundColor = ConsoleColor.White;
                    proper = int.TryParse(Console.ReadLine(), out age);
                }
                switch (age)
                {
                    case 0:
                        childrenunder5++;
                        break;
                    case 1:
                        childrenunder5++;
                        break;
                    case 2:
                        childrenunder5++;
                        break;
                    case 4:
                        childrenunder5++;
                        break;
                    case 5:
                        childrenunder5++;
                        break;
                } 
                   
            }
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                     Free Cruise Ordering Program :3");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*****************************************************************************");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Okay, thank you so much for for the wait " + username + "!");
            int total = (adultsnumber * 500) + (teensnumber * 350) + ((kidsnumber - childrenunder5) * 200);
            double tax = (total * 0.13);
            double gtotal = (total + tax);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Your Total is: $" + total);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("The Tax is: $" + tax);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("So therefore, your Grand Total is: $" + gtotal);
            Console.WriteLine("Thank you so much for your time and have fun on the cruise :D");
        }

    }
}
