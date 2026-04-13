using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO.Request
{
    public class StudentLogin
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class StudentPasswordReset
    {
        public string StudentEmail { get; set; }
        public string StudentOldPassword { get; set; }
        public string StudentNewPassword { get; set; }
    }

    public class QuestionAnswerRequest
    {
        public int loginStudentId { get; set; }
        public string question { get; set; }
    }

}