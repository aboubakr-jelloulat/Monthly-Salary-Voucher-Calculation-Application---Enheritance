using Monthly_Salary_Voucher.src.Employee;
using System;


namespace Monthly_Salary_Voucher.src.Maintanence
{
    public class clsMaintanence : clsEmployee
    {
        private const decimal HardShip = 100m;

        public clsMaintanence(int id, string name, decimal loggedHours, decimal wage) : base (id, name, loggedHours, wage)
        {
            
        }

        protected override decimal Calculate()
        {
            return base.Calculate() + HardShip;
        }


        public override string ToString()
        {
            return base.ToString() +
                $"\nHardShip : ${Math.Round(HardShip, 2):N0}" +
                $"\nNet Salary : ${Math.Round(this.Calculate(), 2):N0}";

        }

    }
}
