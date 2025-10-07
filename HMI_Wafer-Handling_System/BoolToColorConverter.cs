using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace HMI_Wafer_Handling_System
{
    /// <summary>
    /// Converts a boolean value to a color string for UI representation.
    /// </summary>
    public class BoolToColorConverter : IValueConverter
    {
        // Converts a boolean value to a color string.
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? "Red" : "Green"; // Return "Red" for true (Occupied), "Green" for false (not Occupied)
            }
            return "Gray";                          // Default color if value is not a boolean
        }
        
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
