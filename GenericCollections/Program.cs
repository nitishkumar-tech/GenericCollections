//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GenericCollections
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            List<int> num = new List<int>();
//            num.Add(10);
//            num.Add(50);
//            num.Add(30);
//            num.Add(40);
//            num.Add(20);
//            num.Add(60);
//            Console.WriteLine("no.of elements in list");
//            foreach(int i in num)
//            {
//                Console.WriteLine(i);
//            }
//            Console.WriteLine("After sorting");
//            num.Sort();
//            foreach (int i in num)
//            {
//                Console.WriteLine(i);
//            }
//            Console.WriteLine("After Removing an element");
//            Console.WriteLine("{0}",num.Remove(0));
//            foreach (int i in num)
//            {
//                Console.WriteLine(i);
//            }
//            Console.WriteLine("Total numbers of elements present in list :" + num.Count);
//            Console.WriteLine("contains 30 " + num.Contains(30));
//            foreach (int i in num)
//            {
//                Console.WriteLine(i);
//            }

//            num.Clear();
//            Console.WriteLine("Total number of elements after clearing the list :" +num.Count);

            
//        }
//    }
//}
