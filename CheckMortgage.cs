using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace ST10473583_PROG6221_ICE_TASK_3_VERSION1
{
    internal class CheckMortgage : Check
    {
        public double TotalExpenses { get; set; }
        public double PropertyPrice { get; set; }
        public double Deposit { get; set; }
        public double InterestRate { get; set; }
        public double Years { get; set; }

        public CheckMortgage(double grossIncome, double totalExpenses, double propertyPrice, double deposit, double interestRate, double years)
            : base(grossIncome)
        {
            TotalExpenses = totalExpenses;
            PropertyPrice = propertyPrice;
            Deposit = deposit;
            InterestRate = interestRate;
            Years = years;
        }

        //work out monthly installments
        private double CalculateMonthlyInstallment()
        {
            double principal = PropertyPrice - Deposit;
            double rate = InterestRate / 100;
            double A = principal * Math.Pow(1 + rate, Years);

            return A / (Years * 12);
        }

        //savings is just gross - all expenses (we get combined expenses from the totalExpenses var which is made before the method this class is called)
        private double CalculateSavings()
        {
            return GrossIncome - TotalExpenses;
        }

        public override string IsAffordable()
        {
            double installment = CalculateMonthlyInstallment();
            double savings = CalculateSavings();

            if (savings <= 0)
            {
                return $"You do not qualify. Your savings must be greater than 0.\n" +
                       $"Current savings: R{savings:F2}";
            }
            else if (savings > 2000 && installment < (GrossIncome / 3))
            {
                return $"You qualify to buy the property!\n" +
                       $"Monthly installment: R{installment:F2}\n" +
                       $"Savings: R{savings:F2}";
            }
            else if (savings > 0 && installment >= (GrossIncome / 3))
            {
                return $"You qualify to buy the property, but your monthly " +
                       $"payment is more than 1/3 of your income.\n" +
                       $"Monthly installment: R{installment:F2}\n" +
                       $"Savings: R{savings:F2}";
            }
            else
            {
                return $"You do not qualify. Savings must be greater than R2000.\n" +
                       $"Current savings: R{savings:F2}\n" +
                       $"Monthly installment: R{installment:F2}";
            }
        }
    }
}