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
        LoginResponseDtos Login(StudentLogin studentLogin);
        ResponseResultDtos ResetPassword(StudentPasswordReset studentPasswordReset);
        ResponseResultsDataDtos<usp_StudentPaymentHistory_Result> PaymentHistory(int loginStudentId);
        ResponseResultsDataDtos<usp_StudentViewFees_Result> Fees(int loginStudentId);
        Task<ResponseResultDtos> GetAiPendingFeeExplanation(int loginStudentId);
        Task<ResponseResultDtos> QuestionAnswer(QuestionAnswerRequest request);

    }
}