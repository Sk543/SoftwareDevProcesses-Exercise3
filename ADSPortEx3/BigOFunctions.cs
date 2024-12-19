using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx3
{
    class BigOFunctions
    {
        //Big O calculation for Assessed Exercise 3A

        //Hints : 
        //Use lecture materials from Week 6B to aid with calculations...

        //See ExampleQuestion() to see a suggested format for showing your
        // working out and final answer, both of which must be shown with correct
        // answers for full marks...




        // Big O analysis for QuestionOne
        public void QuestionOne()
        {
            // user inputs dimensions of the inventory
            Console.WriteLine("Inventory initialisation");

            Console.WriteLine("Define X dimension size: ");
            int x = Int32.Parse(Console.ReadLine());

            Console.WriteLine("Define Y dimension size: ");
            int y = Int32.Parse(Console.ReadLine());

            // Create a 2D inventory array
            Item[,] inventory = new Item[x, y];

            Console.WriteLine("Now loading inventory");

            // populate the inventory with items
            for (int i = 0; i < x; i++)
            {
                Console.WriteLine("Starting on row " + (i + 1));
                for (int j = 0; j < y; j++)
                {
                    Console.WriteLine("Current Coords. " + i + " , " + j);

                    // create a new item and add it to the inventory
                    Item test = new Item((i + " , " + j), 1, 1);
                    inventory[i, j] = test;
                    Console.WriteLine("Added " + test.Name + " at Coords.");
                }
            }

            Console.WriteLine("Inventory finished loading.");
            Console.WriteLine("Happy travels!");
            Console.ReadLine();
        }

        // Big O analysis: O(x * y)

        // Big O analysis for QuestionTwo
        public void QuestionTwo()
        {
            Console.WriteLine("How many items to analyse?: ");
            int n = Int32.Parse(Console.ReadLine());

            Item[] items = new Item[n];

            // process each item in the array
            for (int i = 0; i < (n - 1); i++)
            {
                Item current = items[i];
                Console.WriteLine("Displaying value of: " + current.Name);
                Console.Write(current.Value);
            }

            Console.WriteLine("Items analysed");
            Console.ReadLine();
        }

        // Big O analysis: O(n)
    }
}
