using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollections
{
    internal class List1
    {
        static void Main(string[] args)
        {
            List<string> country = new List<string>();
            country.Add("USA");
            country.Add("UK");
            country.Add("Germany");
            country.Add("Finland");
            country.Add("India");
            Console.WriteLine("Total no. of countires");
            foreach(string var in country)
            {
                Console.WriteLine(var);
            }
            Console.WriteLine("Removing an Country");
            country.Remove("UK");
            foreach (string var in country)
            {
                Console.WriteLine(var);
            }
            Console.WriteLine("total number of countries in list :" + country.Count);

            Console.WriteLine("Enter a country");
           string newcountry= Console.ReadLine();
            country.Add(newcountry);
            Console.WriteLine("Total no. of countires");
            foreach (string var in country)
            {
                Console.WriteLine(var);
            }

            country.Reverse();
            Console.WriteLine("Total no. of countires");
            foreach (string var in country)
            {
                Console.WriteLine(var);
            }
        }
    }
}
