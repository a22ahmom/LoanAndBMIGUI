using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatorsV1
{
    class Converter
    {
        /// <summary>
        /// Converts a length from centimeters to meters.
        /// </summary>
        /// <param name="centimeters">Value in centimeters.</param>
        /// <returns>Returns the value in meters.</returns>
        public double CentimeterToMeter(double centimeters)
        {
            return centimeters / 100.0;
        }

        /// <summary>
        /// Converts a length from feet to inches.
        /// </summary>
        /// <param name="feet">Value in feet.</param>
        /// <returns>Returns the value in inches.</returns>
        public double FeetToInches(double feet)
        {
            return feet * 12.0;
        }
    }
}
