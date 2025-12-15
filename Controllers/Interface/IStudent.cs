using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.DTO.Response;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace SchoolFeeManagementSystem.Controllers.Interface
{
    public interface IStudent
    {
        ResponseResultDtos Login(StudentLogin studentLogin);
        ResponseResultDtos ResetPassword(StudentPasswordReset studentPasswordReset);
        ResponseResultsDataDtos<usp_StudentPaymentHistory_Result> PaymentHistory(int loggedInStudentID);
        ResponseResultsDataDtos<usp_StudentViewFees_Result> Fees(int loggedInStudentID);
        Task<ResponseResultDtos> GetAiPendingFeeExplanation(int loggedInStudentID);
        Task<ResponseResultDtos> AnswerParentQuestion(int studentId, string question);

    }
}