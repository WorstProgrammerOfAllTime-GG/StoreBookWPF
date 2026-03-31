using System;
using System.Collections.Generic;
using System.Text;

namespace BookStore
{
    public class FeildErrors
    {
        public string ? FeildName { get; set; }
        public string ? ErrorMessage { get; set; }

        public FeildErrors(string feildname, string errormessage)
        {
            FeildName = feildname;
            ErrorMessage = errormessage;
        }
    }
}
