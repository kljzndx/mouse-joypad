using MouseJoypad.Models;

using SharpHook.Data;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace MouseJoypad.Helpers
{
    public class TrueToVisibleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = Visibility.Collapsed;

            if (value is bool bv)
                result = bv ? Visibility.Visible : Visibility.Collapsed;
            else if (value is not null)
                result = Visibility.Visible;

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class FalseToVisibleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = Visibility.Collapsed;

            if (value is bool bv)
                result = bv == false ? Visibility.Visible : Visibility.Collapsed;
            else if (value is null)
                result = Visibility.Visible;

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class EnumToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = false;
            if (value != null && parameter is string args)
            {
                foreach (var arg in args.Split('_'))
                {
                    try
                    {
                        result = Enum.Equals(value, Enum.Parse(value.GetType(), arg));
                        if (result)
                            break;
                    }
                    catch (ArgumentException ex)
                    {
                        throw new Exception(value.GetType().FullName + ": " + ex.Message, ex);
                    }
                }
            }

            if (targetType == typeof(Visibility))
                return result ? Visibility.Visible : Visibility.Collapsed;
            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class EnumToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is KeyCode key)
                return key.ToNameString();
            if (value is IEnumerable<KeyCode> keys)
                return keys.ToAllNameString();
            if (value is MouseButton mb)
                return mb.ToNameString();

            if (value is ContainerType ct)
                return ct.ToNameString();
            if (value is KeyType kt)
                return kt.ToNameString();

            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
