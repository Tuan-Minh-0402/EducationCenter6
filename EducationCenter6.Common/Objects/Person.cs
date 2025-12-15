using EducationCenter6.Common.Enums;
using System;

namespace EducationCenter6.Common.Objects
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public RoleEnum Role { get; set; }

        public int Position { get; set; }

        public int Age { get; set; }


        public int GetAge(DateTime dateOfBirth)
        {
            int age = 0;
            var currentYear = DateTime.Now.Year;
            var yearOfBirth = dateOfBirth.Year;
            age = currentYear - yearOfBirth;
            return age;
        }
        /// <summary>
        /// Calculate age using input Date of Birth
        /// </summary>
        /// <param name="dateOfBirth">Date of Birth string</param>
     
        public int GetAgeFromString(string dateOfBirth = "30/05/1983")
        {
            int age = 0;
            try
            {
                //Step 1: Get current year
                var currentYear = DateTime.Now.Year;

                //Step 2: Year type casting for input data
                var dateOfBirth2 = DateTime.Parse(dateOfBirth);
                var yearOfBirth = dateOfBirth2.Year;
                age = currentYear - yearOfBirth;

                string stringNumber = "123";
                int number = int.Parse(stringNumber);
                float numberFloat = 123.45F;
                double numberDouble = 123.45D;
                decimal numberDecimal = 3.141628m;

                var tempString = stringNumber + ". Date of Birth: " + dateOfBirth;
                var numberInt = (int)numberFloat;
            }
            catch (Exception ex)
            {

            }

            return age;
        }

        public string GetNameFromFullName(string fullName)
        {
            string name = "";
            //var length = fullName.Length;
            //int stopIndex = 0;
            //for (int i = length - 1; i > 0; i--) {
            //    var charInString = fullName[i];
            //    if (charInString == ' ')
            //    {
            //        stopIndex = i;
            //        break;
            //    }
            //}
            //name = fullName.Substring(stopIndex, length - stopIndex - 1);
            if(string.IsNullOrEmpty(fullName))
            {
                return name;
            }
            if (string.IsNullOrEmpty(fullName.Trim()))
            {
                return name;
            }
            var arraySubstring = fullName.Split(' ');
            if (arraySubstring.Length > 0)
            {
                name = arraySubstring[arraySubstring.Length - 1];
            }

            return name;
        }
    }
}
