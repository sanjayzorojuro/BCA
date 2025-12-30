using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace complex1
{
    internal class complex
    {
        int r, i, mi, mr;
        public complex(int r, int i)
        {
            this.r = r;
            this.i = i;

        }
        public complex()
        {
            this.r = 0;
            this.i = 0;
        }
        public static complex operator +(complex d1, complex d2)
        {
            complex temp = new complex();
            temp.mr = d1.r + d2.r;
            temp.mi = d1.i + d2.i;
            return temp;
        }
        public static complex operator *(complex d1, complex d2)
        {
            complex temp = new complex();
            temp.mr = (d1.r * d2.r) - (d1.i * d2.i);
            temp.mi = d1.r * d2.i + d1.i * d2.r;
            return temp;
        }
        void PRINT()
        {
            Console.WriteLine("{0}+{1}i" + mr, mi);

        }
        class program
        {


            static void Main(string[] args)
            {
                complex d1 = new complex(3, 4);
                complex d2 = new complex(3, 4);
                complex sum, product;
                sum = d1 + d2;
                Console.WriteLine("the result after adding is:");
                sum.PRINT();
                product = d1 * d2;
                Console.WriteLine("the result after multiplying is");
                product.PRINT();
                Console.ReadLine();

            }
        }
    }
}