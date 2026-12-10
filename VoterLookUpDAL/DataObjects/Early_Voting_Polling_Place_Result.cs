using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VoterLookUpDAL.DataObjects
{
    public class Early_Voting_Polling_Place_Result
    {
            public int Polling_Place_Id { get; set; }
            public string Polling_Place_Name { get; set; }
            public string Full_Polling_Address { get; set; }
            public string Last_Updated_Date { get; set; }
            public string County_Name { get; set; }
            public string Polling_Place_Address { get; set; }
            public string Polling_City_State_Zip { get; set; }
            public string Comments { get; set; }
            public string City { get; set; }
            public string Zip { get; set; }
            public string Direction_link { get; set; }
            public string Google_Map_Link { get; set; }
            public string Early_Voting_Last_Date { get; set; }
            public string Dropdown_Polling_Place_Name { get; set; }
            public string Day1_Time { get; set; }
            public string Day2_Time { get; set; }
            public string Day3_Time { get; set; }
            public string Day4_Time { get; set; }
            public string Day5_Time { get; set; }
            public string Day6_Time { get; set; }
            public string Day7_Time { get; set; }
            public string Day8_Time { get; set; }
            public string Day9_Time { get; set; }
            public string Day10_Time { get; set; }
            public string Early_Voting_Msg { get; set; }
    }
}
