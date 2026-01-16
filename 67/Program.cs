using System;

namespace i67
{
    class Program
    {
        static void Main(string[] args)
        {
            int tal = Int32.Parse(Console.ReadLine());
            int check = primTal(tal);
            if (check == 0)
                Console.WriteLine("Inte primtal");
            else
                Console.WriteLine("Primtal");
        }
            
           
        
        static int primTal(int tal)
        {
            for (int i = 2; i < 7; i ++)
            {
                if (tal == i)
                    return 1;
                if (tal % i == 0)
                {
                    return 0;
                }

            }
            return 1;
        }
    }
}