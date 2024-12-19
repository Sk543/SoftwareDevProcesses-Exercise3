using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx3
{
    class GreedyUtils
    {
        //Greedy algorithm implementation for Assessed Exercise 3

        //Hints : 
        //Use lecture materials from Week 8
        // to aid with implementation...

        //You can take a list of items obtained from the user in the menu driven interface then convert it into
        // an array as you work your way towards a viable solution.

        //The delivered solution cannot exceed a weight limit of 100KG, make sure you are keeping track of this


        // - Adam.M 

        // List to store items
        public static List<Item> Items = new List<Item>();

        // Add a new item to the list
        public static void AddItem(Item item)
        {
            Items.Add(item);
        }

        // Greedy algorithm for optimized loading
        public static List<Item> GetGreedyManifesto(List<Item> items, double limit)
        {
            // Sort items by value-to-weight ratio
            items.Sort();

            List<Item> result = new List<Item>();
            double currentWeight = 0;

            foreach (Item item in items)
            {
                if (currentWeight + item.Weight <= limit)
                {
                    result.Add(item);
                    currentWeight += item.Weight;
                }
            }

            return result;
        }

    }
}
