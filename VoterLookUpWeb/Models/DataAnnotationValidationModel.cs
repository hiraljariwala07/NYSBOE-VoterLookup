using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace VoterLookUp.Models
{
    public class DataAnnotationValidationModel
    {
        #region Date Validation 
        public class ValidateDateRange : ValidationAttribute
        {
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {

                if (value == null)
                {
                    return ValidationResult.Success;
                }
                else
                {

                    if (Convert.ToDateTime(value) > Convert.ToDateTime("1/1/1753") && Convert.ToDateTime(value) <= Convert.ToDateTime("12/31/9999"))
                    {
                        return ValidationResult.Success;
                    }

                    else
                    {
                        string Error = this.FormatErrorMessage("has invalid Date Range, Please enter valid date");
                        //Error = "* " + Error;
                        return new ValidationResult(Error);
                        //return new ValidationResult(this.FormatErrorMessage("has invalid Date Range, Please enter valid date"));
                    }

                }
                //return ValidationResult.Success;
            }
        }


        #endregion

    }
}