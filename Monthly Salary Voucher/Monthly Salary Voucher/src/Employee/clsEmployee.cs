using System;


namespace Monthly_Salary_Voucher.src.Employee
{
    public class clsEmployee
    {
        public const int MinimumLoggedHours = 176;
        public const decimal OverTimeRate = 1.25m;

        protected clsEmployee(int id, string name, decimal loggedHours, decimal wage)
        {
            Id = id;
            Name = name;
            LoggedHours = loggedHours;
            Wage = wage;
        }

        protected int Id { get; set; }

        protected string Name { get; set; }

        protected decimal LoggedHours { get; set; }

        protected decimal Wage { get; set; }

        protected virtual decimal Calculate()
        {
            return _CalculateBaseSalary() + _CalculateOverTime();
        }



        private decimal _CalculateBaseSalary()
        {
            return LoggedHours * Wage;
        }

        private decimal _CalculateOverTime()
        {
            var additionalHours = ((LoggedHours - MinimumLoggedHours) > 0 ? LoggedHours - MinimumLoggedHours : 0);

            return additionalHours * Wage * OverTimeRate;
        }

        public override string ToString()
        {
            var typeName = this.GetType().Name;

            if (typeName.StartsWith("cls"))
                typeName = typeName.Substring(3);

            return  $"[ {typeName} ]\n" +
                    $"\nId : {Id}" +
                    $"\nName : {Name}" +
                    $"\nLogged Hours : {LoggedHours} hrs" +
                    $"\nWage : {Wage} $/hrs" +
                    $"\nBase Salary : {Math.Round( _CalculateBaseSalary(), 2):N0}" +
                    $"\nOvertime Salary : {Math.Round(_CalculateOverTime(), 2):N0}";
                    
        }

    }
}

