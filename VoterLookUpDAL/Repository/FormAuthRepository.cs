using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VoterLookUpDAL.DataObjects;

namespace VoterLookUpDAL.Repository
{
    public class FormAuthRepository
    {
        static List<FormAuth_Result> users = new List<FormAuth_Result>() {
        new FormAuth_Result() {Email="abc@gmail.com",Roles = "Admin,Editor",Password="abcadmin" },
        new FormAuth_Result() {Email="xyz@gmail.com",Roles = "Editor", Password="xyzeditor" }
        };

        public static FormAuth_Result GetUserDetails(FormAuth_Result user)
        {
            return users.Where(u => u.Email.ToLower() == user.Email.ToLower() &&
            u.Password == user.Password).FirstOrDefault();
        }


    }
}
