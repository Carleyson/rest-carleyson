namespace RestASPNETcarleyson.Utils
{
    public class NumberHelper
    {
        public static decimal ConvertToDecimal(string strNumber)
        {
            decimal decimalValue;
            if (decimal.TryParse(strNumber, out decimalValue))
            {
                return decimalValue;
            }
            return 0;
        }

        public static bool IsNumeric(string strNumber)
        {
            decimal decimalValue;
            bool isNumber = decimal.TryParse(strNumber, out decimalValue);
            return isNumber;
        }
    }
}
