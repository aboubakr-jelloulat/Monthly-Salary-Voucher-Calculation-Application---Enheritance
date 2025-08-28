using Monthly_Salary_Voucher.src.Employee;
using System;


namespace Monthly_Salary_Voucher.src.Manager
{
    public class clsManager : clsEmployee
    {
        private const decimal AllowanceRate =  0.05m ;


        public clsManager(int id, string name, decimal loggedHours, decimal wage) : base(id, name, loggedHours, wage)
        {

        }

        protected override decimal Calculate()
        {
            return base.Calculate() + _CalculateAllowance();
        }

        private decimal _CalculateAllowance()
        {
            return  base.Calculate() * AllowanceRate;
        }

        public override string ToString()
        {
            return base.ToString() +
                $"\nAllowance : ${Math.Round(_CalculateAllowance(), 2):N0}" +
                $"\nNet Salary : ${Math.Round(this.Calculate(), 2):N0}";

        }

    }
}

