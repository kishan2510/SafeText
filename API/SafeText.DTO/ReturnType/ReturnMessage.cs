using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeText.DTO.ReturnType
{
    public class ReturnMessage
    {
        public int? Addednotesid { get; set; }
        public string Errormsg { get; set; }
        public string ErrorCode { get; set; }
        public  string  JsonData { get; set; }
    }
}
