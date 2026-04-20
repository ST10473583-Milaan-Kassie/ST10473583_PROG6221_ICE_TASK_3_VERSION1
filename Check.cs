using System;
using System.Collections.Generic;
using System.Text;

namespace ST10473583_PROG6221_ICE_TASK_3_VERSION1
{
    public abstract class Check
    {
        //all classes will have GrossIncome, it changes from here
        protected double GrossIncome { get; set; }

        public Check(double grossIncome)
        {
            GrossIncome = grossIncome;
        }

        public abstract string IsAffordable();

    }
}
