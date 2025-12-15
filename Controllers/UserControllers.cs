using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using SchoolFeeManagementSystem.Controllers.Concrete;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.Methods;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Http.Results;


namespace SchoolFeeManagementSystem.Controllers
{
    [RoutePrefix("SFMS/User")]
    public class UserController : ApiController
    {
        UserRepository _UserRepository;
        SchoolFeeMngSysEntities _SFMSDB;
        OTPMethods _Otp;
        public UserController()
        {
            _UserRepository = new UserRepository();
            _SFMSDB = new SchoolFeeMngSysEntities();
            _Otp = new OTPMethods();
        }

        [HttpPost]
        [Route("SendRegistrationOTP")]
        public IHttpActionResult SendRegistrationOTP(EmailRequest request)
        {
            var result = _UserRepository.SendRegistrationOTP(request);
            return Ok(result);
        }

        
        [HttpPost]
        [Route("Register")]
        public async Task<IHttpActionResult> RegisterUser([FromBody] RegisterUser request)
        {

            var otpRecord = await _SFMSDB.EmailOtpVerifications
                .Where(x => x.Email == request.UserEmail && x.Otp == request.Otp && x.IsUsed == false)
                .OrderByDescending(x => x.Expiry).FirstOrDefaultAsync();

            if (otpRecord == null)
                return BadRequest("Invalid OTP");

            if (otpRecord.Expiry < DateTime.Now)
                return BadRequest("OTP expired");

            otpRecord.IsUsed = true;
            await _SFMSDB.SaveChangesAsync();

            RegisterUser registerUser = new RegisterUser
            {
                UserName = request.UserName,
                UserEmail = request.UserEmail,
                UserPassword = request.UserPassword,
                Role = request.Role
            };

            var spResult = _UserRepository.RegisterUser(registerUser);

            return Ok(new { message = spResult.message, spResult.statusCode, spResult.status});
        }


        //Login For User (Admin,Accountant)
        [HttpPost]
        [Route("Login")]

        public IHttpActionResult UserLogin(UserLogin userLogin)
        {
            var result = _UserRepository.UserLogin(userLogin);
            return Ok(result);
        }
        [HttpPost]
        [Route("SendForgotPasswordOtp")]
        public async Task<IHttpActionResult> ForgotPasswordSendOtp([FromBody] EmailRequest request)
        {
            var user = await _SFMSDB.Users.FirstOrDefaultAsync(x => x.UserEmail == request.Email);
            if (user == null)
                return BadRequest("Email not registered");

            string otp = _Otp.GenerateOtp();
            await _Otp.SaveOtp(request.Email, otp ,"ForgotPassword");

            await _Otp.SendEmailAsync(
                request.Email,
                "Password Reset OTP - School Fee Portal",
                $"<h3>Your OTP is <b>{otp}</b></h3> Valid for 5 minutes."
            );

            return Ok(new { message = "OTP sent for password reset" });
        }

        //Forgot password
        [HttpPost]
        [Route(("ForgotPassword"))]
        public async Task<IHttpActionResult> ForgotPasswordValidateOtp([FromBody] ValidateOtpRequest request)
        {
            var otpRecord = await _SFMSDB.EmailOtpVerifications
                .Where(x => x.Email == request.Email && x.Otp == request.Otp && x.IsUsed == false)
                .OrderByDescending(x => x.Expiry)
                .FirstOrDefaultAsync();

            if (otpRecord == null)
                return BadRequest("Invalid OTP");

            if (otpRecord.Expiry < DateTime.Now)
                return BadRequest("OTP expired");

            otpRecord.IsUsed = true;
            await _SFMSDB.SaveChangesAsync();

            return Ok(new { message = "OTP verified. You may now reset your password." });
        }

        [HttpPost]
        [Route("Reset-ForgotPassword")]
        public async Task<IHttpActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var user = await _SFMSDB.Users.FirstOrDefaultAsync(x => x.UserEmail == request.Email);
            if (user == null)
            {
                return BadRequest("User not found");
            }
                
            if(user.UserPassword == request.NewPassword)
            {
                return BadRequest("New Password can't be same as old Password");
            }

            user.UserPassword = (request.NewPassword);
            await _SFMSDB.SaveChangesAsync();

            return Ok(new { message = "Password reset successfully" });
        }

        //Password Reset for User
        [HttpPost]
        [Route("ResetPassword")]
        public IHttpActionResult ResetPassword(ResetPassword resetPassword)
        {
            var result  = _UserRepository.ResetPassword(resetPassword);
            return Ok(result);
        }

        //Adding Student
        [HttpPost]
        [Route("AddStudent")]
        public IHttpActionResult AddStudent(AddStudent addStudent)
        {
            var result = _UserRepository.AddStudent(addStudent);
            return Ok(result);
        }

        //Adding Student fee
        [HttpPost]
        [Route("AddStudentFee")]

        public IHttpActionResult AddStudentFee(AddStudentFee addStudentFee)
        {
            var result = _UserRepository.AddStudentFee(addStudentFee);
            return Ok(result);
        }

        //Adding Paymnet Details
        [HttpPost]
        [Route("AddStudentPayment")]

        public IHttpActionResult AddStudentPayment(AddStudentPayment addStudentPayment)
        {
            var result = _UserRepository.AddStudentPayment(addStudentPayment);
            return Ok(result);
        }

        //View Pending Fee

        [HttpGet]
        [Route("ViewPendingFees")]

        public IHttpActionResult ViewPendingFees(int? studentID = null)
        {
            var result = _UserRepository.ViewPendingFees(studentID);
            return Ok(result);
        }


        [HttpGet]
        [Route("ViewPaymentRecord")]

        public IHttpActionResult ViewPaymentRecord(int? studentID = null)
        {
            var result = _UserRepository.ViewPaymentRecord(studentID);
            return Ok(result);
        }

        [HttpGet]
        [Route("ViewAuditLog")]
        public IHttpActionResult ViewAuditLog(int loggedInUserID)
        {
            var result = _UserRepository.ViewAuditLog(loggedInUserID);
            return Ok(result);
        }

        [HttpGet]
        [Route ("ViewFeeAuditLog")]
        public IHttpActionResult ViewFeeAuditLog(int loggedInUserID)
        {
            var result = _UserRepository.ViewFeeAuditLog(loggedInUserID);
            return Ok(result);
        }
    }
}
