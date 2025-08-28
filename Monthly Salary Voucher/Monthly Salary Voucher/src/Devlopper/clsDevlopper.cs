using Monthly_Salary_Voucher.src.Employee;
using System;


namespace Monthly_Salary_Voucher.src.Devlopper
{


    public class clsDevlopper : clsEmployee
    {
        private bool TaskCompleted { get; set; }


        protected const decimal Commission =  0.03m;

        public clsDevlopper(int id, string name, decimal loggedHours, decimal wage, bool TaskState) : base(id, name, loggedHours, wage)
        {
            this.TaskCompleted = TaskState;
        }

        private decimal _CalculateBonus()
        {
            return (TaskCompleted) ? base.Calculate() * Commission : 0;

        }
        protected override decimal Calculate()
        {
            return base.Calculate() + _CalculateBonus();
        }



        public override string ToString()
        {
            return base.ToString() +
                $"\nTask Completed : ${(TaskCompleted ? "Yes " : "No")}  " +
                $"\nBonus : ${Math.Round(_CalculateBonus(), 2):N0}" +
                $"\nNet Salary : ${Math.Round(this.Calculate(), 2):N0}";

        }
    }


}
