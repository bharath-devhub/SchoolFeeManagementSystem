using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using SchoolFeeManagementSystem.Controllers.Interface;
using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.DTO.Response;
using SchoolFeeManagementSystem.Methods;
using SchoolFeeManagementSystem.Models;
using Swashbuckle.Swagger;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;
using System.Web.Mvc;
using static SchoolFeeManagementSystem.DTO.Response.UserResponseDtos;

namespace SchoolFeeManagementSystem.Controllers.Concrete
{
    public class UserRepository : BaseController, IUser
    {
        SchoolFeeMngSysEntities _SFMSDB;
        ResponseResultDtos responseResultDtos;
        LoginResponseDtos loginResponseDtos;
        OTPMethods _OTP;

        public UserRepository()
        {

            _SFMSDB = new SchoolFeeMngSysEntities();
            responseResultDtos = new ResponseResultDtos();
            loginResponseDtos = new LoginResponseDtos();
            _OTP = new OTPMethods();
        }
        // Implementation of user-related data operations would go here
        public LoginResponseDtos RegisterUser(RegisterUser registerUser)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter LoginUserId = new ObjectParameter("LoginUserId", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(registerUser);
                _SFMSDB.usp_RegisterUser(JSON_DATA, Response, LoginUserId);
                loginResponseDtos.message = Response.Value.ToString();
                loginResponseDtos.status = "Created";
                loginResponseDtos.statusCode = "201";
                loginResponseDtos.loginUserId = LoginUserId.Value.ToString();

            }
            catch (Exception ex)
            {
                loginResponseDtos.message = ex.Message;
                loginResponseDtos.status = "Failed";
                loginResponseDtos.statusCode = "500";
                loginResponseDtos.loginUserId = "";
            }

            return loginResponseDtos;
        }

        public LoginResponseDtos UserLogin(UserLogin userLogin)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter LoginUserId = new ObjectParameter("LoginUserId", typeof(string));
                _SFMSDB.usp_AdminLogin(userLogin.Email, userLogin.Password, Response, LoginUserId);

                if (Response.Value.ToString() == "Login Succesfull")
                {
                    loginResponseDtos.message = Response.Value.ToString();
                    loginResponseDtos.status = "Success";
                    loginResponseDtos.statusCode = "200";
                    loginResponseDtos.loginUserId = LoginUserId.Value.ToString();
                }
                else
                {
                    loginResponseDtos.message = Response.Value.ToString();
                    loginResponseDtos.status = "Failed";
                    loginResponseDtos.statusCode = "400";
                    loginResponseDtos.loginUserId = "";
                }

            }
            catch (Exception ex)
            {
                loginResponseDtos.message = ex.Message;
                loginResponseDtos.status = "Failed";
                loginResponseDtos.statusCode = "500";
                loginResponseDtos.loginUserId = "";

            }
            return loginResponseDtos;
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
                responseResultDtos.statusCode = "500";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos AddStudent(AddStudent addStudent)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter StatusCode = new ObjectParameter("StatusCode", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(addStudent);
                _SFMSDB.usp_AddStudent(JSON_DATA, Response, StatusCode);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Succes";
                responseResultDtos.statusCode = StatusCode.Value.ToString();
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "500";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos AddStudentFee(AddStudentFee addStudentFee)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter StatusCode = new ObjectParameter("StatusCode", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(addStudentFee);
                _SFMSDB.usp_AddFeeRecord(JSON_DATA, Response, StatusCode);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Created";
                responseResultDtos.statusCode = "201";
            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "500";
            }
            return responseResultDtos;
        }

        public ResponseResultDtos AddStudentPayment(AddStudentPayment addStudentPayment)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter StatusCode = new ObjectParameter("StatusCode", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(addStudentPayment);
                _SFMSDB.usp_AddpaymentDetails(JSON_DATA, Response, StatusCode);
                responseResultDtos.message = Response.Value.ToString();
                responseResultDtos.status = "Success";
                responseResultDtos.statusCode = StatusCode.Value.ToString();

            }
            catch (Exception ex)
            {
                responseResultDtos.message = ex.Message;
                responseResultDtos.status = "Failed";
                responseResultDtos.statusCode = "400";
            }
            return responseResultDtos;
        }

        public ViewPendingFeeAdmin ViewPendingFees(int? studentId = null)
        {
            var ViewPendingFeeAdmin = new ViewPendingFeeAdmin();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter statusCode = new ObjectParameter("statusCode", typeof(string));
                _SFMSDB.usp_ViewPendingFee(studentId, Response, statusCode);
                ViewPendingFeeAdmin.ViewPendingFee = Response.Value.ToString();
                ViewPendingFeeAdmin.message = "Pending Fee Details Fecthed Successfully";
                ViewPendingFeeAdmin.status = statusCode.Value.ToString() == "200" ? "Success" : "Failed";
                ViewPendingFeeAdmin.statusCode = statusCode.Value.ToString();

            }
            catch (Exception ex)
            {
                ViewPendingFeeAdmin.message = ex.Message;
                ViewPendingFeeAdmin.status = "Failed";
                ViewPendingFeeAdmin.statusCode = "400";
            }
            return ViewPendingFeeAdmin;
        }

        public ViewPaymentRecordAdmin ViewPaymentRecord(int? StudentId = null)
        {
            var viewPaymentRecordAdminDto = new ViewPaymentRecordAdmin();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter statusCode = new ObjectParameter("statusCode", typeof(string));
                ObjectParameter JSONSTRING = new ObjectParameter("JSONSTRING", typeof(string));
                _SFMSDB.usp_ViewPaymentRecord(StudentId, Response, statusCode, JSONSTRING);
                viewPaymentRecordAdminDto.message = Response.Value.ToString();
                viewPaymentRecordAdminDto.status = statusCode.Value.ToString() == "200" ? "Success" : "Failed";
                viewPaymentRecordAdminDto.statusCode = statusCode.Value.ToString();
                viewPaymentRecordAdminDto.viewPaymentRecordAdmin = JSONSTRING.Value.ToString();
            }
            catch (Exception ex)
            {
                viewPaymentRecordAdminDto.message = ex.Message;
                viewPaymentRecordAdminDto.status = "Failed";
                viewPaymentRecordAdminDto.statusCode = "400";
            }
            return viewPaymentRecordAdminDto;
        }

        public AuditLogFeeAdmin ViewFeeAuditLog(int loginUserId, int? studentId = null)
        {
            var auditLogFeeAdmin = new AuditLogFeeAdmin();
            try
            {
                ObjectParameter statusCode = new ObjectParameter("statusCode", typeof(string));
                ObjectParameter JSONSTRING = new ObjectParameter("JSONSTRING", typeof(string));
                _SFMSDB.USP_AuditFeeLog(loginUserId, studentId, statusCode, JSONSTRING);
                auditLogFeeAdmin.message = "Success";
                auditLogFeeAdmin.status = statusCode.Value.ToString() == "200" ? "Success" : "Failed";
                auditLogFeeAdmin.statusCode = statusCode.Value.ToString();
                auditLogFeeAdmin.auditLogFeeAdmin = JSONSTRING.Value.ToString();
            }
            catch (Exception)
            {
                auditLogFeeAdmin.message = "User Doesn't Exist";
                auditLogFeeAdmin.status = "Failed";
                auditLogFeeAdmin.statusCode = "400";
            }
            return auditLogFeeAdmin;
        }

        public AuditLogAdmin ViewAuditLog(int loginUserId)
        {
            var auditLogAdmin = new AuditLogAdmin();
            try
            {
                ObjectParameter statusCode = new ObjectParameter("statusCode", typeof(string));
                ObjectParameter JSONSTRING = new ObjectParameter("JSONSTRING", typeof(string));
                _SFMSDB.USP_View_Audit_Log(loginUserId, statusCode, JSONSTRING);
                auditLogAdmin.message = "Success";
                auditLogAdmin.status = statusCode.Value.ToString() == "200" ? "Success" : "Failed";
                auditLogAdmin.statusCode = statusCode.Value.ToString();
                auditLogAdmin.auditLogAdmin = JSONSTRING.Value.ToString();
            }
            catch (Exception)
            {
                auditLogAdmin.message = "User Doesn't Exist";
                auditLogAdmin.status = "Failed";
                auditLogAdmin.statusCode = "400";
            }
            return auditLogAdmin;
        }
        public ViewStudents ViewStudents(int loginUserId, int? studentId = null)
        {
            var viewStudent = new ViewStudents();
            try
            {
                ObjectParameter statusCode = new ObjectParameter("statusCode", typeof(string));
                ObjectParameter JSONSTRING = new ObjectParameter("JSONSTRING", typeof(string));
                _SFMSDB.USP_GetStudents(loginUserId, studentId, statusCode, JSONSTRING);
                viewStudent.message = "Success";
                viewStudent.status = statusCode.Value.ToString() == "200" ? "Success" : "Failed";
                viewStudent.statusCode = statusCode.Value.ToString();
                viewStudent.viewStudents = JSONSTRING.Value.ToString();
            }
            catch (Exception)
            {
                viewStudent.message = "Failed";
                viewStudent.status = "Failed";
                viewStudent.statusCode = "400";
            }
            return viewStudent;
        }
        public GetProductsResponseDto GetProducts(string search)
        {
            var response = new GetProductsResponseDto();

            try
            {
                ObjectParameter statusCode = new ObjectParameter("StatusCode", typeof(string));
                ObjectParameter message = new ObjectParameter("Message", typeof(string));

                var result = _SFMSDB.USP_GetProducts(search, statusCode, message).FirstOrDefault();

                string jsonData = result;

                response.products = JsonConvert.DeserializeObject<List<GetProductResponseDto>>(jsonData);

                response.statusCode = statusCode.Value.ToString();
                response.message = message.Value.ToString();
                response.status = response.statusCode == "200" ? "Success" : "Failed";
            }
            catch (Exception)
            {
                response.message = "Failed";
                response.status = "Failed";
                response.statusCode = "400";
                response.products = new List<GetProductResponseDto>();
            }

            return response;
        }
        public ResponseResultDtos ManageCart(ManageCart req)
        {
            var response = new ResponseResultDtos();
            try
            {
                ObjectParameter statusCode = new ObjectParameter("StatusCode", typeof(string));
                ObjectParameter message = new ObjectParameter("Message", typeof(string));
                _SFMSDB.USP_ManageCart(req.productId, req.action, statusCode, message);
                response.statusCode = statusCode.Value.ToString();
                response.message = message.Value.ToString();
                response.status = response.statusCode == "200" ? "Success" : "Failed";
            }
            catch (Exception)
            {
                response.message = "Failed";
                response.status = "Failed";
                response.statusCode = "400";
            }
            return response;
        }
        public GetCartItems GetCartItems()
        {
            var response = new GetCartItems();
            try
            {
                ObjectParameter statusCode = new ObjectParameter("StatusCode", typeof(string));
                ObjectParameter message = new ObjectParameter("Message", typeof(string));
                var result = _SFMSDB.USP_GetCartItems(statusCode, message).FirstOrDefault();
                string jsonData = result;
                response.cartItems = JsonConvert.DeserializeObject<List<GetCartItem>>(jsonData);
                response.statusCode = statusCode.Value.ToString();
                response.message = message.Value.ToString();
                response.status = response.statusCode == "200" ? "Success" : "Failed";
            }
            catch (Exception)
            {
                response.message = "Failed";
                response.status = "Failed";
                response.statusCode = "400";
                response.cartItems = new List<GetCartItem>();
            }
            return response;
        }
        public ResponseResultDtos CheckOut()
        {
            var response = new ResponseResultDtos();
            try
            {
                ObjectParameter statusCode = new ObjectParameter("StatusCode", typeof(string));
                ObjectParameter message = new ObjectParameter("Message", typeof(string));
                _SFMSDB.USP_CheckOut(statusCode, message);
                response.statusCode = statusCode.Value.ToString();
                response.message = message.Value.ToString();
                response.status = response.statusCode == "200" ? "Success" : "Failed";
            }
            catch (Exception)
            {
                response.message = "Failed";
                response.status = "Failed";
                response.statusCode = "400";
            }
            return response;

        }
    }
}