using Monthly_Salary_Voucher.src.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Monthly_Salary_Voucher.src.Sales
{
    public class clsSales : clsEmployee
    {
        protected decimal SalesVolumes { get; set; }


        protected decimal Commission { get; set; }


        public clsSales(int id, string name, decimal loggedHours, decimal wage, decimal salesVolumes, decimal commission) : base(id, name, loggedHours, wage)
        {
            this.SalesVolumes = salesVolumes;
            this.Commission = commission;
        }
        private decimal _CalculateBonus()
        {
            return SalesVolumes * Commission;
        }
        protected override decimal Calculate()
        {
            return base.Calculate() + _CalculateBonus();
        }

     

        public override string ToString()
        {
            return base.ToString() +
                $"\nCommission : ${Math.Round(Commission, 2):N0}" +
                $"\nBonus : ${Math.Round(_CalculateBonus(), 2):N0}" +
                $"\nNet Salary : ${Math.Round(this.Calculate(), 2):N0}";

        }
    }

}
