using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_23_Find_The_Middle_element_of_a_queue
{
    internal class Program
    {
        public static int GetMiddle(Queue<int> queue)
        {
            List<int> list = new List<int>(queue);
            return list[list.Count / 2];
        }
        static void Main(string[] args)
        {
            Queue<int> queue = new Queue<int>(new[] { 1,2,3,4,5});
            Console.WriteLine(GetMiddle(queue)); // 3
        }
    }
}
