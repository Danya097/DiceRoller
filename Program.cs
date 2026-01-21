using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DiceRoller
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            Console.WriteLine("Welcome to Dice Roller!");
            
            while (true)
            {
                Console.Write("Press Enter to roll the dice or type 'exit' to quit: ");
                string input = Console.ReadLine();

                if (input.ToLower() == "exit")
                    break;

                int diceRoll = random.Next(1, 7); // 1 до 6
                Console.WriteLine($"You rolled: {diceRoll}\n");
            }

            Console.WriteLine("Thanks for playing!");
        }
    }
}

