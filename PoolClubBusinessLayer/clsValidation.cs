using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace businessLayer
{
    public class clsValidation
    {
        static public bool IsEmpty(string value)
        {
            if (value == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsNotEmpty(string value)
        {
            return !IsEmpty(value);
        }
        public static bool IsNumeric(string value)
        {
            int number;
            return int.TryParse(value, out number);
        }
        public static bool IsNumber(string value)
        {
            double number;
            return double.TryParse(value, out number);
        }
        public static bool IsValidEmail(string value)
        {
           if(value.Contains("@") && value.Contains(".com"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static public bool IsEmptyOrNull(string value)
        {
            if (value == null || value == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
       
        static public bool saveImageIfFileNotExists(string imagePath, string imageFileName)
        {
            if (System.IO.File.Exists(imagePath + Guid.NewGuid().ToString()))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    }
