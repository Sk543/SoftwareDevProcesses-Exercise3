using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx3
{
    //Item class implementation for Assessed Exercise 3

    //For use as part of EX.3C

    //Use slides from Week 8A regarding the knapsack algorithm example to aid with implementation

    public class Item : IComparable
    {
        // Properties of the Item class
        public string Name { get; set; }
        public int Value { get; set; }
        public double Weight { get; set; }

        // Calculate value-to-weight ratio
        public double ValRatio => Value / Weight;

        // Constructor to initialize an item
        public Item(string name, int value, double weight)
        {
            Name = name;
            Value = value;
            Weight = weight;
        }

        // Compare items based on value-to-weight ratio
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            if (obj is Item other)
            {
                return other.ValRatio.CompareTo(ValRatio);
            }
            throw new ArgumentException("Object is not an Item");
        }
    }
}
