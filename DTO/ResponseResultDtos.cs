using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO
{
    public class ResponseResultDtos
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
    }

    public class LoginResponseDtos
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string loginUserId { get; set; }
    }

    public class FormResponseDtos
    {
        public string formData { get; set; }
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
    }
}