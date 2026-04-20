using System;
using System.Windows;

namespace ST10473583_PROG6221_ICE_TASK_3_VERSION1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnCheckRent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double GrossIncome = double.Parse(TxtGrossIncome.Text);

                double MonthlyRent = double.Parse(TxtMonthlyRent.Text);

                CheckRent rent = new CheckRent(GrossIncome, MonthlyRent);

                TxtResult.Text = rent.IsAffordable();


            }
            catch
            {
                MessageBox.Show("Please fill in all fields with valid numbers.", "Error");
            }
        }


        private void BtnCheckMortgage_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                double GrossIncome = double.Parse(TxtGrossIncome.Text);
                double PropertyPrice = double.Parse(TxtPropertyPrice.Text);
                double Deposit = double.Parse(TxtDeposit.Text);
                double InterestRate = double.Parse(TxtInterestRate.Text);
                double Years = double.Parse(TxtYears.Text);

                //add all expenses into one totalExpenses var
                double TotalExpenses = double.Parse(TxtTax.Text) +
                                       double.Parse(TxtUIF.Text) +
                                       double.Parse(TxtPension.Text) +
                                       double.Parse(TxtMedical.Text) +
                                       double.Parse(TxtGroceries.Text) +
                                       double.Parse(TxtUtilities.Text) +
                                       double.Parse(TxtTravel.Text) +
                                       double.Parse(TxtPhone.Text);

                CheckMortgage mortgage = new CheckMortgage(GrossIncome, TotalExpenses, PropertyPrice, Deposit, InterestRate, Years);

                TxtResult.Text = mortgage.IsAffordable();
            }
            catch
            {
                MessageBox.Show("Please fill in all fields with valid numbers.", "Error");
            }
        }
    }
}