using System.Diagnostics.Eventing.Reader;

namespace CalculatorsV1
{
    public partial class MainForm : Form
    {
        // Creating an instance of BMICalculator
        private BMICalculator bmiCalc = new BMICalculator();

        // Creating an instance of LoneRepayment Calculator
        private LoanRepayment loanRepayment = new LoanRepayment();

        // Creating an instance of Converter for unit conversions.
        private Converter converter = new Converter();

        // MainForm's constructor
        public MainForm()
        {
            InitializeComponent();  // The form initialization.
            InitializeGUI();        // The GUI initialization.
        }

        /// <summary>
        /// Click handler for the "Calculate Monthly" button.
        /// Reads user input, and if valid, displays the calculated results.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">Event arguments.</param>
        private void btnCalcLoanRepayment_Click(object sender, EventArgs e)
        {
            bool ok = ReadLoanRepaymentInput();
            if (ok)
                DisplayLoanRepaymentResults();
        }

        /// <summary>
        /// Reads and validates the loan amount from the UI.
        /// On success it sets the loan amount on loanRepayment instance
        /// </summary>
        /// <returns>True when a valid double greater than zero was parsed, false otherwise.</returns>
        private bool ReadLoanAmount()
        {
            double value = 0.00;
            bool ok = double.TryParse(txtAmount.Text, out value);
            if (ok && (value > 0))
                loanRepayment.SetLoanAmount(value);
            else
                MessageBox.Show("Invalid value for the loan amount; value must be a double > 0!");

            return ok;
        }

        /// <summary>
        /// Reads and validates the annual interest rate from the UI.
        /// On success it sets the annual interest rate on loanRepayment instance.
        /// </summary>
        /// <returns>True when a valid double greater than zero was parsed, false otherwise.</returns>
        private bool ReadAnnualInterestRate()
        {
            double value = 0.00;
            bool ok = double.TryParse(txtAnnualInterest.Text, out value);
            if (ok && (value > 0))
                loanRepayment.SetAnnualInterestRate(value);
            else
                MessageBox.Show("Invalid value for the annual interest rate; value must be a double > 0!");

            return ok;
        }

        /// <summary>
        /// Reads and validates the loan period in (years) from the UI.
        /// On success it sets the loan period on loanRepayment instance.
        /// </summary>
        /// <returns>True when a valid integer greater than zero was parsed, false otherwise.</returns>
        private bool ReadLoanPeriod()
        {
            int value = 0;
            bool ok = int.TryParse(txtPeriod.Text, out value);
            if (ok && (value > 0))
                loanRepayment.SetPeriodInYears(value);
            else
                MessageBox.Show("Invalid value for the loan period; value must be an integer > 0!");

            return ok;
        }

        /// <summary>
        /// Reads all loan input fields in sequence and returns the cumulative success.
        /// Uses short-circuiting so later readers are skipped if an earlier read fails.
        /// </summary>
        /// <returns>True if all inputs were read and validated successfully, false otherwise.</returns>
        private bool ReadLoanRepaymentInput()
        {
            bool ok = ReadLoanAmount();
            ok = ok && ReadLoanPeriod();
            ok = ok && ReadAnnualInterestRate();

            return ok;
        }

        /// <summary>
        /// Runs the repayment calculation and updates the form's result labels.
        /// </summary>
        private void DisplayLoanRepaymentResults()
        {
            loanRepayment.RunMonthlyRepaymentCalculation();

            // Gets and sets the monthly repayment value on the form, formatted to 2 decimal places.
            double loanValue = loanRepayment.GetMonthlyRepayment();
            lblMonthlyDueOutput.Text = $"{loanValue:N2}";

            // Gets and sets the number of payments value on the form.
            int monthsValue = loanRepayment.GetNumOfPayments();
            lblNumOfPaymentsOutput.Text = $"{monthsValue}";

            // Gets and sets the total interest value on the form, formatted to 2 decimal places.
            double totalInterestValue = loanRepayment.GetTotalInterest();
            lblTotalInterestOutput.Text = $"{totalInterestValue:N2}";

            // Gets and sets the total payment value on the form, formatted to 2 decimal places.
            double totalValue = loanRepayment.GetTotalPayment();
            lblTotalPrincipalOutput.Text = $"{totalValue:N2}";
        }

        /// <summary>
        /// Click handler for the "Calculate BMI" button.
        /// Reads user input, and if valid, displays the calculated results.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">Event arguments.</param>
        private void btnCalculateBMI_Click(object sender, EventArgs e)
        {
            bool ok = ReadInput();
            if (ok)
                DisplayBMIResults();
        }

        /// <summary>
        /// Click handler for the radio buttons "Metric" and "Imperial":
        /// Reads the selected unit type and updates the height and weight labels accordingly.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">Event arguments.</param>
        private void rbtnMetricImperial_Click(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked) return;

            UpdateHeightAndWeightLabel();
        }

        /// <summary>
        /// Updates the height and weight label text based on the selected unit type (metric or imperial).
        /// </summary>
        private void UpdateHeightAndWeightLabel()
        {
            if (rbtnMetric.Checked)
            {
                lblHeight.Text = $"Height (m or cm)";
                lblWeight.Text = $"Weight (kg)";
            }
            else
            {
                lblHeight.Text = $"Height (ft and in)";
                lblWeight.Text = $"Weight (lbs)";
            }
        }

        /// <summary>
        /// Attempts to read and validate all required user input fields for BMI calculation.
        /// </summary>
        /// <returns>Returns true if all input fields are successfully read and validated, false otherwise.</returns>
        private bool ReadInput()
        {
            bool ok = ReadName();
            ok = ok && CheckTextInput();
            ok = ok && ReadUnitType();
            ok = ok && ReadHeight();
            ok = ok && ReadWeight();

            return ok;
        }
        /// <summary>
        /// Reads and validates the name input from the UI.
        /// On success it sets the name.
        /// </summary>
        /// <returns>Returns true if input is valid, false otherwise.</returns>
        private bool ReadName()
        {
            txtName.Text.Trim(); // Delete spaces at the beginning and end of the string.            

            if (!string.IsNullOrEmpty(txtName.Text))
            {
                bmiCalc.SetName(txtName.Text);
            }
            else
            {
                bmiCalc.SetName("Unknown");
                MessageBox.Show("Invalid value for a name; please try again!");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Based on the selected radio button, sets the unit type (metric or imperial).
        /// </summary>
        /// <returns>Returns true if one of the radio buttons is selected, false otherwise.</returns>
        private bool ReadUnitType()
        {
            if (rbtnMetric.Checked)
            {
                bmiCalc.SetUnit(UnitTypes.Metric);
            }            
            else if (rbtnImperial.Checked)
            {
                bmiCalc.SetUnit(UnitTypes.Imperial);
            }
            else
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Reads and validates the weight input from the UI. On success it sets the weight.
        /// </summary>
        /// <returns>Returns true if input is valid, false otherwise.</returns>
        private bool ReadWeight()
        {
            double value = 0.00;
            bool ok;

            ok = double.TryParse(txtWeight.Text, out value);

            if (ok && (value > 0))
            {
                bmiCalc.SetWeight(value);
            }
            else
            {
                MessageBox.Show("Invalid value for weight; value must be a double > 0!");
                return false;
            }
            return ok;
        }

        /// <summary>
        /// Reads and validates the height input from the UI. On success it sets the height.
        /// </summary>
        /// <returns>Returns true if input is valid, false otherwise.</returns>
        private bool ReadHeight()
        {
            double value = 0.00;        // value in meters for metric units
            double valueIn = 0.00;      // Value in inches for imperial units.
            bool ok;                    // Flag for successful parsing.
            double toMeters, toInches;  // Converted values.

            // Checks which radio button is selected.
            if (rbtnMetric.Checked)
            {                              
                // Parses either meters or centimeters value.
                if ((double.TryParse(txtMFt.Text, out value)) && (value > 0))
                {
                    bmiCalc.SetHeight(value);                    
                }
                else if((double.TryParse(txtCmIn.Text, out value)) && (value > 0))
                {
                    toMeters = converter.CentimeterToMeter(value);
                    bmiCalc.SetHeight(toMeters);
                }
                else
                {
                    MessageBox.Show("Invalid value for height; value must be a double > 0!");
                    return false;
                }
                return true;                
            }            
            else
            {
                // Parses both feet and inches values.
                ok = double.TryParse(txtMFt.Text, out value);
                ok = ok && double.TryParse(txtCmIn.Text, out valueIn);

                if (ok && (value > 0) && (valueIn > 0))
                {
                    toInches = converter.FeetToInches(value) + valueIn;
                    bmiCalc.SetHeight(toInches);
                }
                else
                {
                    MessageBox.Show("Invalid value for height; value must be a double > 0!");
                    return false;
                }
                return ok;
            }
        }

        /// <summary>
        /// Validates the height input fields based on the selected unit type (metric or imperial). 
        /// For metric, only one of the fields (meters or centimeters) should be filled. For imperial, both fields (feet and inches) must be filled.
        /// </summary>
        /// <returns>Returns true if the input is valid, false otherwise.</returns>
        private bool CheckTextInput()
        {
            if (rbtnMetric.Checked)
            {
                if (!string.IsNullOrEmpty(txtMFt.Text) && !string.IsNullOrEmpty(txtCmIn.Text))
                {
                    MessageBox.Show("You can only choose between meters (m) or centimeters (cm)!");
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else if (rbtnImperial.Checked)
            {
                if (!string.IsNullOrEmpty(txtMFt.Text) && !string.IsNullOrEmpty(txtCmIn.Text))
                {
                    return true;
                }
                else
                {
                    MessageBox.Show("You need to enter both feet (ft) and inches (in)!");
                    return false;
                }
            }
            else
            {
                MessageBox.Show("Please select a unit (metric or imperial)!");
                return false;
            }
        }

        /// <summary>
        /// Displays the BMI calculation results on the form. 
        /// It runs the BMI calculation and retrieves the BMI value,
        /// name of the person, weight category, and normal weight range.
        /// </summary>
        private void DisplayBMIResults()
        {
            // Runs the BMI calculation.
            bmiCalc.RunBMIResults();

            // Gets and sets the name value on the form.
            string nameValue = bmiCalc.GetName();
            grpResultsFor.Text = $"Results for {nameValue}";

            // Gets and sets the BMI value on the form, formatted to 2 decimal places.
            double bmiResult = bmiCalc.RunBMIResults();
            lblBMIOutput.Text = $"{bmiResult:N2}";

            // Gets and sets the weight category value on the form.
            string weightCategory = bmiCalc.GetWeightCategory();
            lblWeightCategoryOutput.Text = $"{weightCategory}";

            // Gets and sets the normal weight range value on the form.
            string weightRange = bmiCalc.GetNormalWeightRange();
            lblBMIRangeOutput.Text = $"{weightRange}";
        }
    }
}
