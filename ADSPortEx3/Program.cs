using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx3
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Select an option:");
                Console.WriteLine("1. Demo sort");
                Console.WriteLine("2. Add item for greedy algorithm");
                Console.WriteLine("3. Generate greedy manifesto");
                Console.WriteLine("4. Exit");

                int choice = Int32.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        // Demonstrate sorting with different data types
                        int[] intArray = { 5, 3, 8, 6, 2 };
                        string[] stringArray = { "Zebra", "Apple", "Mango", "Banana" };

                        SortUtils.InsertSortGen(intArray);
                        SortUtils.InsertSortGen(stringArray);

                        Console.WriteLine("Sorted integers: " + string.Join(", ", intArray));
                        Console.WriteLine("Sorted strings: " + string.Join(", ", stringArray));
                        break;

                    case 2:
                        // Add a new item to the greedy algorithm
                        Console.WriteLine("Enter item name, value, and weight:");
                        string name = Console.ReadLine();
                        int value = Int32.Parse(Console.ReadLine());
                        double weight = Double.Parse(Console.ReadLine());

                        GreedyUtils.AddItem(new Item(name, value, weight));
                        break;

                    case 3:
                        // Generate the optimized manifesto
                        List<Item> manifest = GreedyUtils.GetGreedyManifesto(GreedyUtils.Items, 100);
                        Console.WriteLine("Optimized Manifesto:");
                        foreach (Item item in manifest)
                        {
                            Console.WriteLine($"{item.Name}: Value {item.Value}, Weight {item.Weight}");
                        }
                        break;

                    case 4:
                        // Exit the program
                        return;
                }
            }
        }
    }
}
