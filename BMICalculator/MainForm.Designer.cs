namespace CalculatorsV1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpLoanRepayment = new GroupBox();
            btnCalculateMonthly = new Button();
            grpRepaymentSummary = new GroupBox();
            lblTotalPrincipalOutput = new Label();
            lblTotalInterestOutput = new Label();
            lblNumOfPaymentsOutput = new Label();
            lblMonthlyDueOutput = new Label();
            lblTotalPrincipal = new Label();
            lblTotalInterest = new Label();
            lblNumOfPayments = new Label();
            lblMonthlyDue = new Label();
            grpLoanDetails = new GroupBox();
            txtPeriod = new TextBox();
            lblPeriod = new Label();
            txtAnnualInterest = new TextBox();
            lblAnnualInterest = new Label();
            txtAmount = new TextBox();
            lblAmount = new Label();
            grpBMICalculator = new GroupBox();
            btnCalculateBMI = new Button();
            grpUnit = new GroupBox();
            rbtnImperial = new RadioButton();
            rbtnMetric = new RadioButton();
            grpResultsFor = new GroupBox();
            lblBMIRangeOutput = new Label();
            lblWeightCategoryOutput = new Label();
            lblBMIOutput = new Label();
            lblWeightCategory = new Label();
            lblBMI = new Label();
            grpPersonalInfo = new GroupBox();
            txtWeight = new TextBox();
            txtCmIn = new TextBox();
            txtMFt = new TextBox();
            txtName = new TextBox();
            lblWeight = new Label();
            lblHeight = new Label();
            lblName = new Label();
            grpLoanRepayment.SuspendLayout();
            grpRepaymentSummary.SuspendLayout();
            grpLoanDetails.SuspendLayout();
            grpBMICalculator.SuspendLayout();
            grpUnit.SuspendLayout();
            grpResultsFor.SuspendLayout();
            grpPersonalInfo.SuspendLayout();
            SuspendLayout();
            // 
            // grpLoanRepayment
            // 
            grpLoanRepayment.Controls.Add(btnCalculateMonthly);
            grpLoanRepayment.Controls.Add(grpRepaymentSummary);
            grpLoanRepayment.Controls.Add(grpLoanDetails);
            grpLoanRepayment.Location = new Point(32, 29);
            grpLoanRepayment.Name = "grpLoanRepayment";
            grpLoanRepayment.Size = new Size(762, 249);
            grpLoanRepayment.TabIndex = 0;
            grpLoanRepayment.TabStop = false;
            grpLoanRepayment.Text = "Loan Repayment Calculator";
            // 
            // btnCalculateMonthly
            // 
            btnCalculateMonthly.Location = new Point(70, 203);
            btnCalculateMonthly.Name = "btnCalculateMonthly";
            btnCalculateMonthly.Size = new Size(203, 29);
            btnCalculateMonthly.TabIndex = 2;
            btnCalculateMonthly.Text = "Calculate Monthly";
            btnCalculateMonthly.UseVisualStyleBackColor = true;
            btnCalculateMonthly.Click += btnCalcLoanRepayment_Click;
            // 
            // grpRepaymentSummary
            // 
            grpRepaymentSummary.Controls.Add(lblTotalPrincipalOutput);
            grpRepaymentSummary.Controls.Add(lblTotalInterestOutput);
            grpRepaymentSummary.Controls.Add(lblNumOfPaymentsOutput);
            grpRepaymentSummary.Controls.Add(lblMonthlyDueOutput);
            grpRepaymentSummary.Controls.Add(lblTotalPrincipal);
            grpRepaymentSummary.Controls.Add(lblTotalInterest);
            grpRepaymentSummary.Controls.Add(lblNumOfPayments);
            grpRepaymentSummary.Controls.Add(lblMonthlyDue);
            grpRepaymentSummary.Location = new Point(334, 26);
            grpRepaymentSummary.Name = "grpRepaymentSummary";
            grpRepaymentSummary.Size = new Size(412, 213);
            grpRepaymentSummary.TabIndex = 1;
            grpRepaymentSummary.TabStop = false;
            grpRepaymentSummary.Text = "Repayment Summary";
            // 
            // lblTotalPrincipalOutput
            // 
            lblTotalPrincipalOutput.BorderStyle = BorderStyle.Fixed3D;
            lblTotalPrincipalOutput.Location = new Point(281, 153);
            lblTotalPrincipalOutput.Name = "lblTotalPrincipalOutput";
            lblTotalPrincipalOutput.Size = new Size(105, 22);
            lblTotalPrincipalOutput.TabIndex = 7;
            lblTotalPrincipalOutput.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalInterestOutput
            // 
            lblTotalInterestOutput.BorderStyle = BorderStyle.Fixed3D;
            lblTotalInterestOutput.Location = new Point(281, 118);
            lblTotalInterestOutput.Name = "lblTotalInterestOutput";
            lblTotalInterestOutput.Size = new Size(105, 22);
            lblTotalInterestOutput.TabIndex = 6;
            lblTotalInterestOutput.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNumOfPaymentsOutput
            // 
            lblNumOfPaymentsOutput.BorderStyle = BorderStyle.Fixed3D;
            lblNumOfPaymentsOutput.Location = new Point(328, 81);
            lblNumOfPaymentsOutput.Name = "lblNumOfPaymentsOutput";
            lblNumOfPaymentsOutput.Size = new Size(58, 22);
            lblNumOfPaymentsOutput.TabIndex = 5;
            lblNumOfPaymentsOutput.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMonthlyDueOutput
            // 
            lblMonthlyDueOutput.BorderStyle = BorderStyle.Fixed3D;
            lblMonthlyDueOutput.Location = new Point(281, 45);
            lblMonthlyDueOutput.Name = "lblMonthlyDueOutput";
            lblMonthlyDueOutput.Size = new Size(105, 22);
            lblMonthlyDueOutput.TabIndex = 4;
            lblMonthlyDueOutput.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalPrincipal
            // 
            lblTotalPrincipal.AutoSize = true;
            lblTotalPrincipal.Location = new Point(53, 153);
            lblTotalPrincipal.Name = "lblTotalPrincipal";
            lblTotalPrincipal.Size = new Size(171, 20);
            lblTotalPrincipal.TabIndex = 3;
            lblTotalPrincipal.Text = "Total principal + interest";
            // 
            // lblTotalInterest
            // 
            lblTotalInterest.AutoSize = true;
            lblTotalInterest.Location = new Point(53, 118);
            lblTotalInterest.Name = "lblTotalInterest";
            lblTotalInterest.Size = new Size(95, 20);
            lblTotalInterest.TabIndex = 2;
            lblTotalInterest.Text = "Total interest";
            // 
            // lblNumOfPayments
            // 
            lblNumOfPayments.AutoSize = true;
            lblNumOfPayments.Location = new Point(53, 81);
            lblNumOfPayments.Name = "lblNumOfPayments";
            lblNumOfPayments.Size = new Size(190, 20);
            lblNumOfPayments.TabIndex = 1;
            lblNumOfPayments.Text = "Num Of Payments (months)";
            // 
            // lblMonthlyDue
            // 
            lblMonthlyDue.AutoSize = true;
            lblMonthlyDue.Location = new Point(53, 45);
            lblMonthlyDue.Name = "lblMonthlyDue";
            lblMonthlyDue.Size = new Size(147, 20);
            lblMonthlyDue.TabIndex = 0;
            lblMonthlyDue.Text = "Monthly due amount";
            // 
            // grpLoanDetails
            // 
            grpLoanDetails.Controls.Add(txtPeriod);
            grpLoanDetails.Controls.Add(lblPeriod);
            grpLoanDetails.Controls.Add(txtAnnualInterest);
            grpLoanDetails.Controls.Add(lblAnnualInterest);
            grpLoanDetails.Controls.Add(txtAmount);
            grpLoanDetails.Controls.Add(lblAmount);
            grpLoanDetails.Location = new Point(6, 26);
            grpLoanDetails.Name = "grpLoanDetails";
            grpLoanDetails.Size = new Size(322, 159);
            grpLoanDetails.TabIndex = 0;
            grpLoanDetails.TabStop = false;
            grpLoanDetails.Text = "Loan Details";
            // 
            // txtPeriod
            // 
            txtPeriod.Location = new Point(178, 115);
            txtPeriod.Name = "txtPeriod";
            txtPeriod.Size = new Size(125, 27);
            txtPeriod.TabIndex = 5;
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Location = new Point(23, 118);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(99, 20);
            lblPeriod.TabIndex = 4;
            lblPeriod.Text = "Period (years)";
            // 
            // txtAnnualInterest
            // 
            txtAnnualInterest.Location = new Point(178, 78);
            txtAnnualInterest.Name = "txtAnnualInterest";
            txtAnnualInterest.Size = new Size(125, 27);
            txtAnnualInterest.TabIndex = 3;
            // 
            // lblAnnualInterest
            // 
            lblAnnualInterest.AutoSize = true;
            lblAnnualInterest.Location = new Point(23, 81);
            lblAnnualInterest.Name = "lblAnnualInterest";
            lblAnnualInterest.Size = new Size(134, 20);
            lblAnnualInterest.TabIndex = 2;
            lblAnnualInterest.Text = "Annual interest (%)";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(178, 42);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 27);
            txtAmount.TabIndex = 1;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(23, 45);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(62, 20);
            lblAmount.TabIndex = 0;
            lblAmount.Text = "Amount";
            // 
            // grpBMICalculator
            // 
            grpBMICalculator.Controls.Add(btnCalculateBMI);
            grpBMICalculator.Controls.Add(grpUnit);
            grpBMICalculator.Controls.Add(grpResultsFor);
            grpBMICalculator.Controls.Add(grpPersonalInfo);
            grpBMICalculator.Location = new Point(32, 284);
            grpBMICalculator.Name = "grpBMICalculator";
            grpBMICalculator.Size = new Size(762, 315);
            grpBMICalculator.TabIndex = 1;
            grpBMICalculator.TabStop = false;
            grpBMICalculator.Text = "BMI Calculator";
            // 
            // btnCalculateBMI
            // 
            btnCalculateBMI.Location = new Point(228, 260);
            btnCalculateBMI.Name = "btnCalculateBMI";
            btnCalculateBMI.Size = new Size(230, 32);
            btnCalculateBMI.TabIndex = 3;
            btnCalculateBMI.Text = "Calculate BMI";
            btnCalculateBMI.UseVisualStyleBackColor = true;
            btnCalculateBMI.Click += btnCalculateBMI_Click;
            // 
            // grpUnit
            // 
            grpUnit.Controls.Add(rbtnImperial);
            grpUnit.Controls.Add(rbtnMetric);
            grpUnit.Location = new Point(6, 202);
            grpUnit.Name = "grpUnit";
            grpUnit.Size = new Size(322, 52);
            grpUnit.TabIndex = 2;
            grpUnit.TabStop = false;
            grpUnit.Text = "Unit";
            // 
            // rbtnImperial
            // 
            rbtnImperial.AutoSize = true;
            rbtnImperial.Location = new Point(186, 22);
            rbtnImperial.Name = "rbtnImperial";
            rbtnImperial.Size = new Size(135, 24);
            rbtnImperial.TabIndex = 1;
            rbtnImperial.TabStop = true;
            rbtnImperial.Text = "Imperial (ft, lbs)";
            rbtnImperial.UseVisualStyleBackColor = true;
            rbtnImperial.Click += rbtnMetricImperial_Click;
            // 
            // rbtnMetric
            // 
            rbtnMetric.AutoSize = true;
            rbtnMetric.Location = new Point(23, 22);
            rbtnMetric.Name = "rbtnMetric";
            rbtnMetric.Size = new Size(129, 24);
            rbtnMetric.TabIndex = 0;
            rbtnMetric.TabStop = true;
            rbtnMetric.Text = "Metric (kg, cm)";
            rbtnMetric.UseVisualStyleBackColor = true;
            rbtnMetric.Click += rbtnMetricImperial_Click;
            // 
            // grpResultsFor
            // 
            grpResultsFor.Controls.Add(lblBMIRangeOutput);
            grpResultsFor.Controls.Add(lblWeightCategoryOutput);
            grpResultsFor.Controls.Add(lblBMIOutput);
            grpResultsFor.Controls.Add(lblWeightCategory);
            grpResultsFor.Controls.Add(lblBMI);
            grpResultsFor.Location = new Point(334, 26);
            grpResultsFor.Name = "grpResultsFor";
            grpResultsFor.Size = new Size(412, 228);
            grpResultsFor.TabIndex = 1;
            grpResultsFor.TabStop = false;
            // 
            // lblBMIRangeOutput
            // 
            lblBMIRangeOutput.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBMIRangeOutput.ForeColor = Color.DarkGreen;
            lblBMIRangeOutput.Location = new Point(6, 124);
            lblBMIRangeOutput.Name = "lblBMIRangeOutput";
            lblBMIRangeOutput.Size = new Size(400, 84);
            lblBMIRangeOutput.TabIndex = 4;
            // 
            // lblWeightCategoryOutput
            // 
            lblWeightCategoryOutput.BorderStyle = BorderStyle.Fixed3D;
            lblWeightCategoryOutput.Location = new Point(179, 79);
            lblWeightCategoryOutput.Name = "lblWeightCategoryOutput";
            lblWeightCategoryOutput.Size = new Size(219, 25);
            lblWeightCategoryOutput.TabIndex = 3;
            lblWeightCategoryOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBMIOutput
            // 
            lblBMIOutput.BorderStyle = BorderStyle.Fixed3D;
            lblBMIOutput.Location = new Point(293, 35);
            lblBMIOutput.Name = "lblBMIOutput";
            lblBMIOutput.Size = new Size(105, 25);
            lblBMIOutput.TabIndex = 2;
            lblBMIOutput.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWeightCategory
            // 
            lblWeightCategory.AutoSize = true;
            lblWeightCategory.Location = new Point(53, 83);
            lblWeightCategory.Name = "lblWeightCategory";
            lblWeightCategory.Size = new Size(120, 20);
            lblWeightCategory.TabIndex = 1;
            lblWeightCategory.Text = "Weight Category";
            // 
            // lblBMI
            // 
            lblBMI.AutoSize = true;
            lblBMI.Location = new Point(53, 44);
            lblBMI.Name = "lblBMI";
            lblBMI.Size = new Size(35, 20);
            lblBMI.TabIndex = 0;
            lblBMI.Text = "BMI";
            // 
            // grpPersonalInfo
            // 
            grpPersonalInfo.Controls.Add(txtWeight);
            grpPersonalInfo.Controls.Add(txtCmIn);
            grpPersonalInfo.Controls.Add(txtMFt);
            grpPersonalInfo.Controls.Add(txtName);
            grpPersonalInfo.Controls.Add(lblWeight);
            grpPersonalInfo.Controls.Add(lblHeight);
            grpPersonalInfo.Controls.Add(lblName);
            grpPersonalInfo.Location = new Point(6, 26);
            grpPersonalInfo.Name = "grpPersonalInfo";
            grpPersonalInfo.Size = new Size(322, 159);
            grpPersonalInfo.TabIndex = 0;
            grpPersonalInfo.TabStop = false;
            grpPersonalInfo.Text = "Personal Info";
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(150, 115);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(71, 27);
            txtWeight.TabIndex = 6;
            txtWeight.TextAlign = HorizontalAlignment.Right;
            // 
            // txtCmIn
            // 
            txtCmIn.Location = new Point(232, 76);
            txtCmIn.Name = "txtCmIn";
            txtCmIn.Size = new Size(71, 27);
            txtCmIn.TabIndex = 5;
            txtCmIn.TextAlign = HorizontalAlignment.Right;
            // 
            // txtMFt
            // 
            txtMFt.Location = new Point(150, 76);
            txtMFt.Name = "txtMFt";
            txtMFt.Size = new Size(71, 27);
            txtMFt.TabIndex = 4;
            txtMFt.TextAlign = HorizontalAlignment.Right;
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 37);
            txtName.Name = "txtName";
            txtName.Size = new Size(153, 27);
            txtName.TabIndex = 3;
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(23, 118);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(89, 20);
            lblWeight.TabIndex = 2;
            lblWeight.Text = "Weight (lbs)";
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(23, 79);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(123, 20);
            lblHeight.TabIndex = 1;
            lblHeight.Text = "Height (ft and in)";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(23, 40);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(806, 604);
            Controls.Add(grpBMICalculator);
            Controls.Add(grpLoanRepayment);
            Name = "MainForm";
            Text = "Form1";
            grpLoanRepayment.ResumeLayout(false);
            grpRepaymentSummary.ResumeLayout(false);
            grpRepaymentSummary.PerformLayout();
            grpLoanDetails.ResumeLayout(false);
            grpLoanDetails.PerformLayout();
            grpBMICalculator.ResumeLayout(false);
            grpUnit.ResumeLayout(false);
            grpUnit.PerformLayout();
            grpResultsFor.ResumeLayout(false);
            grpResultsFor.PerformLayout();
            grpPersonalInfo.ResumeLayout(false);
            grpPersonalInfo.PerformLayout();
            ResumeLayout(false);
        }

        /// <summary>
        /// Applies additional GUI settings.
        /// </summary>
        private void InitializeGUI()
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Super Calculator by Sahand";
        }

        #endregion

        private GroupBox grpLoanRepayment;          //  Main container
        private GroupBox grpLoanDetails;            //  Input controls
        private GroupBox grpRepaymentSummary;       //  Output controls
        private Button btnCalculateMonthly;         //  Calculate button
        private Label lblAmount;                    //  Label for loan amount
        private TextBox txtAmount;                  //  Input for loan amount
        private Label lblAnnualInterest;            //  Label for annual interest rate
        private TextBox txtAnnualInterest;          //  Input for annual interest rate
        private Label lblPeriod;                    //  Label for repayment period in years
        private TextBox txtPeriod;                  //  Input for repayment period in years
        private Label lblMonthlyDue;                //  Label for monthly due amount
        private Label lblNumOfPayments;             //  Label for number of payments (months)
        private Label lblTotalInterest;             //  Label for total interest
        private Label lblTotalPrincipal;            //  Label for total principal + interest
        private Label lblMonthlyDueOutput;          //  Label for monthly due amount output
        private Label lblNumOfPaymentsOutput;       //  Label for number of payments (months) output
        private Label lblTotalInterestOutput;       //  Label for total interest output
        private Label lblTotalPrincipalOutput;      //  Label for total principal + interest output
        private GroupBox grpBMICalculator;          //  Main container for BMI calculator
        private GroupBox grpPersonalInfo;           //  Container for personal info input controls
        private GroupBox grpResultsFor;             //  Container for BMI results output controls
        private Label lblName;                      //  Label for person's name
        private Label lblHeight;                    //  Label for person's height
        private Label lblWeight;                    //  Label for person's weight
        private TextBox txtName;                    //  Input for person's name
        private TextBox txtMFt;                     //  Input for person's height in meters or feet
        private TextBox txtCmIn;                    //  Input for person's height in centimeters or inches
        private TextBox txtWeight;                  //  Input for person's weight in kilograms or pounds
        private Label lblBMI;                       //  Label for BMI
        private Label lblWeightCategory;            //  Label for weight category
        private Label lblBMIOutput;                 //  Label for BMI output
        private Label lblWeightCategoryOutput;      //  Label for weight category output
        private GroupBox grpUnit;                   //  Container for unit selection radio buttons
        private RadioButton rbtnMetric;             //  Radio button for metric unit selection
        private RadioButton rbtnImperial;           //  Radio button for imperial unit selection
        private Button btnCalculateBMI;             //  Button to calculate BMI
        private Label lblBMIRangeOutput;            //  Label for normal BMI range output
    }
}
