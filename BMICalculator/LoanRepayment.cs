using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatorsV1
{
    class LoanRepayment
    {
        private double annualInterestRate;      // The annual interest rate in (%)
        private double loanAmount;              // The amount of the loan
        private double monthlyPayment;          // The amount to be paied each month
        private int periodInYears;              // The loan repayment period in (years)

        /// <summary>
        /// Runs the monthly repayment calculation.
        /// </summary>
        public void RunMonthlyRepaymentCalculation()
        {
            CalculateMonthlyRepayment();
        }

        /// <summary>
        /// Calculates and stores the monthly repayment.
        /// It calculates the EMI (Equated Monthly Installment).
        /// </summary>
        private void CalculateMonthlyRepayment()
        {
            double monthlyInterestRate = GetAnnualInterestRate() / (12 * 100.0);            

            monthlyPayment = GetLoanAmount() * monthlyInterestRate / (1 - Math.Pow(1 + monthlyInterestRate, -GetNumOfPayments()));
        }

        /// <summary>
        /// Gets the annual interest rate (percent).         
        /// </summary>
        /// <returns>Annual interest rate.</returns>
        public double GetAnnualInterestRate()
        {
            return annualInterestRate; 
        }

        /// <summary>
        /// Gets the loan amount (principal).
        /// </summary>
        /// <returns>Loan amount.</returns>
        public double GetLoanAmount()
        {
            return loanAmount; 
        }

        /// <summary>
        /// Gets the monthly repayment amount.
        /// </summary>
        /// <returns>Monthly payment.</returns>
        public double GetMonthlyRepayment()
        {
            return monthlyPayment;
        }

        /// <summary>
        /// Gets the total number of monthly payments.
        /// </summary>
        /// <returns>Number of payments (months).</returns>
        public int GetNumOfPayments()
        {
            int numOfPayments = GetPeriodInYears() * 12;
            return numOfPayments;
        }

        /// <summary>
        /// Gets the repayment period in years.
        /// </summary>
        /// <returns>Period in years.</returns>
        public int GetPeriodInYears()
        {
            return periodInYears;
        }

        /// <summary>
        /// Gets the total payment over the loan term.
        /// </summary>
        /// <returns>Total principal + interest.</returns>
        public double GetTotalPayment()
        {
            double totalPayment = GetMonthlyRepayment() * GetNumOfPayments();
            return totalPayment;
        }

        /// <summary>
        /// Gets the total interest paid over the loan term.
        /// </summary>
        /// <returns>Total interest.</returns>
        public double GetTotalInterest()
        {
            double totalInterest = GetTotalPayment() - GetLoanAmount();
            return totalInterest;
        }

        /// <summary>
        /// Sets the annual interest rate (percent).
        /// </summary>
        /// <param name="amount">Annual interest rate.</param>
        public void SetAnnualInterestRate(double amount)
        {
            annualInterestRate = amount;
        }

        /// <summary>
        /// Sets the loan amount (principal).
        /// </summary>
        /// <param name="amount">Loan amount.</param>
        public void SetLoanAmount(double amount) 
        { 
            loanAmount = amount;
        }

        /// <summary>
        /// Sets the repayment period in years.
        /// </summary>
        /// <param name="years">Number of years.</param>
        public void SetPeriodInYears(int years)
        {
            periodInYears = years;
        }       
    }
}
