using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.DTO.Response;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.UI.WebControls;

namespace SchoolFeeManagementSystem.Controllers.Interface
{
    public interface IUser
    {
        ResponseResultDtos RegisterUser(RegisterUser registerUser);
        ResponseResultDtos UserLogin(UserLogin userLogin);
        ResponseResultDtos ResetPassword(ResetPassword resetPassword);
        ResponseResultDtos AddStudent(AddStudent addStudent);
        ResponseResultDtos AddStudentFee(AddStudentFee addStudentFee);
        ResponseResultDtos AddStudentPayment(AddStudentPayment addStudentPayment);
        ResponseResultsDataDtos<usp_ViewPendingFee_Result> ViewPendingFees(int? studentID = null);
        ResponseResultsDataDtos<usp_ViewPaymentRecord_Result> ViewPaymentRecord(int? studentID = null);
        ResponseResultsDataDtos<USP_FEE_AUDIT_LOG_Result> ViewFeeAuditLog(int loggedInUserID);
        ResponseResultsDataDtos<USP_View_Audit_Log_Result> ViewAuditLog(int loggedInUserID);
    }
}