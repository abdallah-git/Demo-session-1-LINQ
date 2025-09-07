using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal static  class Intextention
    {

        public static int Reverse (this    int number )
        {
            int reversed = 0, reminder; 

            while (number !=0 )
            {
                reminder = number % 10;

                reversed = reversed * 10 + reminder;
                number = number / 10; 

            }
            return reversed;  







        }






    }
}
