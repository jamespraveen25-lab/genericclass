using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genericclass
{
    class myclass<p>
    {
        p k;
        internal myclass(p k)
        {
            this.k = k;
        }
        public void display()
        {
            Console.WriteLine("value of k is"+k);

        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            myclass<string> jstring = new myclass<string>("james");
            jstring.display();
        }
    }
}
