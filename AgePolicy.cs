using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore
{
    public class AgePolicy
    {
        public int CalculateAge (DateOnly datebirth)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            int age = today.Year - datebirth.Year;
            if (today < datebirth.AddYears(age))
                age--;
            return age;
        }
    }
}
