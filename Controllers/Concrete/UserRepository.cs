using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;
using SchoolFeeManagementSystem.Methods;
using SchoolFeeManagementSystem.Controllers.Interface;
using Swashbuckle.Swagger;
using SchoolFeeManagementSystem.DTO.Response;
using System.Threading.Tasks;
using System.Configuration;

namespace SchoolFeeManagementSystem.Controllers.Concrete
{
    public class UserRepository : IUser
    {
        SchoolFeeMngSysEntities _SFMSDB;
        ResponseResultDtos responseResultDtos;
        OTPMethods _OTP;

        public UserRepository()
        {

            _SFMSDB = new SchoolFeeMngSysEntities();
            responseResultDtos = new ResponseResultDtos();
            _OTP = new OTPMethods();
        }
        // Implementation of user-related data operations would go here

        public ResponseResultDtos SendRegistrationOTP(EmailRequest request)
        {
            ResponseResultDtos OtpMessage = new ResponseResultDtos();
            try
            {
                if (!_OTP.IsValidEmail(request.Email))
                {
                    OtpMessage.message = "Invalid Email Address";
                    OtpMessage.status = "Failed";
                    OtpMessage.statusCode = "400";
                    return OtpMessage;
                }

                bool isEmailExist = _SFMSDB.Users.Any(u => u.UserEmail == request.Email);

                if (isEmailExist)
                {
                    OtpMessage.message = "Email Already Registered";
                    OtpMessage.status = "Failed";
                    OtpMessage.statusCode = "400";
                    return OtpMessage;
                }
                else
                {
                    string otp = _OTP.GenerateOtp();
                    _OTP.SaveOtp(request.Email, otp, "Registration");

                    string subject = "Registration OTP - School Fee Portal";
                    string body = $"<h3>Your OTP is <b>{otp}</b></h3> Valid for 5 minutes.";
                    Task.Run(async () =>
                    {
                        try
                        {
                            await _OTP.SendEmailAsync(request.Email, subject, body);
                        }
                        catch (Exception ex)
                        {
                            // error
                        }
                    });
                    
                    OtpMessage.message = "OTP Sent Successfully";
                    OtpMessage.status = "Success";
                    OtpMessage.statusCode = "200";

                }
            }
            catch (Exception ex)
            {
                OtpMessage.message = ex.Message;
                OtpMessage.status = "Failed";
                OtpMessage.statusCode = "400";
            }
            return OtpMessage;
        }
        public ResponseResultDtos RegisterUser(RegisterUser registerUser)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(registerUser);
                _SFMSDB.usp_RegisterUser(JSON_DATA, Response);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Created";
                responseResultDtos.statusCode = "201";
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }

            return responseResultDtos;
        }

        public ResponseResultDtos UserLogin(UserLogin userLogin)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                _SFMSDB.usp_AdminLogin(userLogin.UserEmail, userLogin.UserPassword, Response);

                if(Response.Value.ToString() == "Login Succesfull")
                {
                    responseResultDtos.message = Response.Value.ToString();
                    responseResultDtos.status = "Success";
                    responseResultDtos.statusCode = "200";
                }
                else
                {
                    responseResultDtos.message = Response.Value.ToString();
                    responseResultDtos.status = "Failed";
                    responseResultDtos.statusCode = "400";
                }
                
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos ResetPassword(ResetPassword resetPassword)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(resetPassword);
                _SFMSDB.usp_ResetPassword(JSON_DATA, Response);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Success";
                responseResultDtos.statusCode = "200";
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos AddStudent(AddStudent addStudent)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(addStudent);
                _SFMSDB.usp_AddStudent(JSON_DATA, Response);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Created";
                responseResultDtos.statusCode = "201";
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos AddStudentFee(AddStudentFee addStudentFee)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(addStudentFee);
                _SFMSDB.usp_AddFeeRecord(JSON_DATA, Response);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Created";
                responseResultDtos.statusCode = "201";
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos AddStudentPayment(AddStudentPayment addStudentPayment)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(addStudentPayment);
                _SFMSDB.usp_AddpaymentDetails(JSON_DATA, Response);
                responseResultDtos.message = Response.Value.ToString();

                if (responseResultDtos.message == "Fee Paid, NO-Due")
                {
                    responseResultDtos.status = "Success";
                    responseResultDtos.statusCode = "200";
                }
                else
                {
                    responseResultDtos.status = "Created";
                    responseResultDtos.statusCode = "201";
                }
                
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }
            return responseResultDtos;
        }

        public ResponseResultsDataDtos<usp_ViewPendingFee_Result> ViewPendingFees(int? studentID = null)
        {
            var responseResultsDataDtos = new ResponseResultsDataDtos<usp_ViewPendingFee_Result>();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                var ListofpendingFees = _SFMSDB.usp_ViewPendingFee(studentID, Response).ToList();
                responseResultsDataDtos.message = Response.Value.ToString();
                responseResultsDataDtos.status = "Success";
                responseResultsDataDtos.statusCode = "200";
                responseResultsDataDtos.data = ListofpendingFees;

            }
            catch (Exception ex)
            {
                responseResultsDataDtos.message = ex.Message;
                responseResultsDataDtos.status = "Failed";
                responseResultsDataDtos.statusCode = "400";
            }
            return responseResultsDataDtos;
        }

        public ResponseResultsDataDtos<usp_ViewPaymentRecord_Result> ViewPaymentRecord(int? studentID = null)
        {
            var responseResultsDataDtos = new ResponseResultsDataDtos<usp_ViewPaymentRecord_Result>();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                var ListofPayments = _SFMSDB.usp_ViewPaymentRecord(studentID, Response).ToList();
                responseResultsDataDtos.message = Response.Value.ToString();
                responseResultsDataDtos.status = "Success";
                responseResultsDataDtos.statusCode = "200";
                responseResultsDataDtos.data = ListofPayments;
            }
            catch (Exception ex)
            {
                responseResultsDataDtos.message = ex.Message;
                responseResultsDataDtos.status = "Failed";
                responseResultsDataDtos.statusCode = "400";
            }
            return responseResultsDataDtos;
        }

        public ResponseResultsDataDtos<USP_FEE_AUDIT_LOG_Result> ViewFeeAuditLog(int studentID)
        {
            var responseResultDataDtos = new ResponseResultsDataDtos<USP_FEE_AUDIT_LOG_Result>();
            try
            { 
                var ListofFeeAuditLog = _SFMSDB.USP_FEE_AUDIT_LOG(studentID).ToList();
                responseResultDataDtos.message = "Success";
                responseResultDataDtos.status = "Success";
                responseResultDataDtos.statusCode = "200";
                responseResultDataDtos.data = ListofFeeAuditLog;
            }
            catch (Exception)
            {
                responseResultDataDtos.message ="User Doesn't Exist";
                responseResultDataDtos.status = "Failed";
                responseResultDataDtos.statusCode = "400";
            }
            return responseResultDataDtos;
        }

        public ResponseResultsDataDtos<USP_View_Audit_Log_Result> ViewAuditLog(int loggedInUserID)
        {
            var responseResultDataDtos = new ResponseResultsDataDtos<USP_View_Audit_Log_Result>();
            try
            {
                var ListofAuditLogs = _SFMSDB.USP_View_Audit_Log(loggedInUserID).ToList();
                responseResultDataDtos.message = "Success";
                responseResultDataDtos.status = "Success";
                responseResultDataDtos.statusCode = "200";
                responseResultDataDtos.data = ListofAuditLogs;
            }
            catch (Exception)
            {
                responseResultDataDtos.message = "User Doesn't Exist";
                responseResultDataDtos.status = "Failed";
                responseResultDataDtos.statusCode = "400";
            }
            return responseResultDataDtos;
        }

    }

}