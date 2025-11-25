using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Navigation;

namespace Pract7.Converters
{
    class PhoneNumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
CultureInfo culture)
        {
            if (value == null)
                return String.Empty;
            string phone = value.ToString();
            if (string.IsNullOrEmpty(phone)) 
                return String.Empty;
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.Length == 0)
                return String.Empty;
            if (digits.StartsWith("7") && digits.Length > 1)
            {
                string part = digits.Substring(1);
                return FormatPhoneNumber(part);
            }
            else if (digits.StartsWith("8") && digits.Length > 1)
            {
                string part = digits.Substring(1);
                return FormatPhoneNumber(part);
            }
            else
            {
                return FormatPhoneNumber(digits);
            }
        }
        public string FormatPhoneNumber(string numbers)
        {
            if (string.IsNullOrEmpty(numbers))
                return "+7";
            string form = "+7";
            if (numbers.Length > 0)
            {
                form += $" ({numbers.Substring(0, Math.Min(3, numbers.Length))}) ";
            }
            if (numbers.Length > 3)
            {
                form += $"{numbers.Substring(3, Math.Min(3, numbers.Length - 3))} ";
            }
            if (numbers.Length > 6)
            {
                form += $"{numbers.Substring(6, Math.Min(2, numbers.Length - 6))} ";
            }
            if (numbers.Length > 8)
            {
                form += $"{numbers.Substring(8, Math.Min(2, numbers.Length - 8))}";
            }
            return form;
        }
        public object ConvertBack(object value, Type targetType, object parameter,
        CultureInfo culture)
        {
            if (value == null)
                return String.Empty;
            string phone = value.ToString();
            return new string(phone.Where(char.IsDigit).ToArray());
        }
    }
}
