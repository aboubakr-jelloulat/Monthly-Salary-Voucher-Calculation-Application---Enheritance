using Monthly_Salary_Voucher.src.Devlopper;
using Monthly_Salary_Voucher.src.Employee;
using Monthly_Salary_Voucher.src.Maintanence;
using Monthly_Salary_Voucher.src.Manager;
using Monthly_Salary_Voucher.src.Sales;
using System;


namespace Monthly_Salary_Voucher
{
    public class Program
    {
        static void Main(string[] args)
        {
            clsManager m = new clsManager(1000, "Aboubakr J.", 180, 10);


            clsMaintanence ms = new clsMaintanence(1001, "Sander Boss", 182, 8);


            clsSales s = new clsSales(1003, "Ayoub Bouatrs", 176, 9, 0.05m, 10000m);


            clsDevlopper dv = new clsDevlopper(1004, "Vini perira", 186, 15, true);
       


            clsEmployee[] employees =  { m, ms, s, dv };

            foreach(var empl in employees)
            {
                Console.WriteLine("\n ******  ******  ******\n");

                Console.WriteLine(empl);


            }


        }
    }
}
