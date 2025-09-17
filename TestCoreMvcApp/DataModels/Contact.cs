using System;
using System.Collections.Generic;

namespace TestCoreMvcApp.DataModels
{
    public partial class Contact
    {
        public int ContactId { get; set; }
        public string ContactName { get; set; }
        public int? CountryId { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string PicPath { get; set; }
    }
}
