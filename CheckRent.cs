using System;
using System.Collections.Generic;
using System.Text;

namespace ST10473583_PROG6221_ICE_TASK_3_VERSION1
{
    public class CheckRent : Check
    {
        //adding monthlyRent var
        public double MonthlyRent { get; set; }
        

        public CheckRent(double grossIncome, double monthlyRent)
            : base(grossIncome)
        {
            MonthlyRent = monthlyRent;
        }

        
        //check if rent is affordable, should not exceed 30% of gross income (nothing to do with expenses)
        public override string IsAffordable()
        {
            string result = "You do not qualify to rent";
            if (GrossIncome > 0 && MonthlyRent <= (0.30 * GrossIncome))
            {
                result = "You qualify to rent !!!";
            }
            return result;
        }


    }
}
