using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoterLookUpDAL.DataObjects
{
    public class System_Parameter_Result
    {
        public int Parameter_Id { get; set; }
        public string Parameter_Name { get; set; }
        public string Parameter_Value { get; set; }
        public bool Is_deleted { get; set; }
    }
}
