using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO.Request
{
    public class RegisterUser
    {
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserPassword { get; set; }
        public string Role { get; set; }
        public string Otp { get; set; }
    }
    public class EmailRequest
    {
        public string Email { get; set; }
    }

    public class ValidateOtpRequest
    {
        public string Email { get; set; }
        public string Otp { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }
    public class UserLogin
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class ResetPassword
    {
        public string UserEmail { get; set; }
        public string UserOldPassword { get; set; }
        public string UserNewPassword { get; set; }

    }

    public class StudentDetails
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Class { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
    }

    public class AddStudent
    {
        public StudentDetails Student { get; set; }
        public int loginUserId { get; set; }
    }
    public class StudentFeeDetails
    {
        public string StudentID { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public string FeeType { get; set; }
        public string AcademicYear { get; set; }
    }
    public class AddStudentFee
    {
        public StudentFeeDetails StudentFee { get; set; }
        public int loginUserId { get; set; }
    }
    public class StudentPaymentDetails
    {
        public int StudentID { get; set; }
        public int FeeID { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; }
        public string Remarks { get; set; }
    }

    public class AddStudentPayment
    {
        public StudentPaymentDetails StudentPayment { get; set; }
        public int loginUserId { get; set; }
    }

    public class FilterParameter
    {
        public long MenuID { get; set; }
    }

    public class ManageCart
    {
        public int productId { get; set; }
        public string action { get; set; }
    }
}