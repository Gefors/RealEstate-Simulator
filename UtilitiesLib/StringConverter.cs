using System;

namespace UtilitiesLib
{
    public static class StringConverter
    {
        /// <summary>
        /// Converts a string to an integer.
        public static bool ConvertStringToInteger(string strNum, out int result)
        {
            return int.TryParse(strNum, out result);
        }

        /// <summary>
        /// Converts a string to a decimal.
        public static bool ConvertStringToDecimal(string strNum, out decimal result)
        {
            return decimal.TryParse(strNum, out result);
        }

        /// <summary>
        /// Converts a string to an integer and checks if it is within specified limits.
        public static bool ConvertStringToInteger(string strNum, int lowLimit, int highLimit, out int result)
        {
            if (int.TryParse(strNum, out result))
            {
                if (result >= lowLimit && result <= highLimit)
                {
                    return true;
                }
            }
            result = default;
            return false;
        }

        /// <summary>
        /// Converts a string to a decimal and checks if it is within specified limits.
        public static bool ConvertStringToDecimal(string strNum, decimal lowLimit, decimal highLimit, out decimal result)
        {
            if (decimal.TryParse(strNum, out result))
            {
                if (result >= lowLimit && result <= highLimit)
                {
                    return true;
                }
            }
            result = default;
            return false;
        }
    }
}
