using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatorsV1
{
    class BMICalculator
    {
        private string name = "No name";    // Name of the person, default is "No name"
        private double height = 0;          // The height of the person in meters or inches (m, in)
        private double weight = 0;          // The weight of the person in kilograms or pounds (kg, lb)
        private UnitTypes unit;             // The unit of measurement (metric or imperial)

        /// <summary>
        /// Provides the BMI result.
        /// </summary>
        /// <returns>Returns the function which calculates the BMI.</returns>
        public double RunBMIResults()
        {
            return CalculateBMI();
        }

        /// <summary>
        /// Based on the unit of measurement, calculates the BMI using the appropriate formula.
        /// </summary>
        /// <returns>Returns the calculated BMI.</returns>
        private double CalculateBMI()
        {
            // Checks if the unit is either Metric or Imperial.
            if (GetUnit() == UnitTypes.Metric)
            {
                return GetWeight() / (GetHeight() * GetHeight());   // BMI = weight in kg / (height * height in m²)
            }
            else
            {
                return 703.0 * GetWeight() / (GetHeight() * GetHeight());   // BMI = 703.0 * weight in lb / (height * height in inch²)
            }
        }

        /// <summary>
        /// Gets the name of the person.
        /// </summary>
        /// <returns>Returns the name.</returns>
        public string GetName()
        {
            return name;
        }

        /// <summary>
        /// Gets the height of the person.
        /// </summary>
        /// <returns>Returns the height in (m or in).</returns>
        public double GetHeight()
        {
            return height;
        }

        /// <summary>
        /// Gets the weight of the person.
        /// </summary>
        /// <returns>Returns the weight in (kg or lb).</returns>
        public double GetWeight()
        {
            return weight;
        }

        /// <summary>
        /// Gets the unit of measurement.
        /// </summary>
        /// <returns>Returns unit of measurement in (Metric or Imperial).</returns>
        public UnitTypes GetUnit()
        {
            return unit;
        }

        /// <summary>
        /// Gets the weight category based on the calculated BMI value.
        /// </summary>
        /// <returns>Returns the weight category as a string.</returns>
        public string GetWeightCategory()
        {
            double bmi = CalculateBMI();

            if (bmi < 18.5)
            {
                return "UnderWeight";
            }
            else if (bmi < 25.0)
            {
                return "Normal Weight";
            }
            else if (bmi < 30)
            {
                return "Overweight (Pre-obesity)";
            }
            else if (bmi < 35)
            {
                return "Overweight (Obesity class |)";
            }
            else if (bmi < 40)
            {
                return "Overweight (Obesity class ||)";
            }
            else
            {
                return "Overweight (Obesity class |||)";
            }
        }

        /// <summary>
        /// Gets the normal weight range based on the height and unit of measurement. Gets the normal BMI range.
        /// </summary>
        /// <returns>Returns a string with normal BMI/weight range.</returns>
        public string GetNormalWeightRange()
        {
            double factor;
            double lowWeight;
            double highWeight;

            if (GetUnit() == UnitTypes.Metric)
            {
                factor = 1; // For metric units
            }
            else
            {
                factor = 703.0; // For imperial units
            }

            // Low/high weight range is calculated
            lowWeight = (GetHeight() * GetHeight()) / factor * 18.5;
            highWeight = (GetHeight() * GetHeight()) / factor * 24.9;

            return "Normal BMI is between 18.50 and 24.9\n" +
                   "\nNormal weight should be between " +
                   lowWeight.ToString("F0") + " and " +
                   highWeight.ToString("F0");
        }

        /// <summary>
        /// Sets the name of the person.
        /// </summary>
        /// <param name="nameValue">Name of person.</param>
        public void SetName(string nameValue)
        {
            name = nameValue;
        }

        /// <summary>
        /// Sets the height of the person.
        /// </summary>
        /// <param name="heightValue">Height of person in (m or in).</param>
        public void SetHeight(double heightValue)
        {
            height = heightValue;
        }

        /// <summary>
        /// Sets the weight of the person.
        /// </summary>
        /// <param name="weightValue">Weight of person in (kg or lb).</param>
        public void SetWeight(double weightValue)
        {
            weight = weightValue;
        }

        /// <summary>
        /// Sets the unit type.
        /// </summary>
        /// <param name="value">Unit measurement in (Metric or Imperial).</param>
        public void SetUnit(UnitTypes value)
        {
            unit = value;
        }
    }
}
