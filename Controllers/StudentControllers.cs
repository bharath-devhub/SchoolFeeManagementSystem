using Newtonsoft.Json;
using SchoolFeeManagementSystem.Controllers.Concrete;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.UI.WebControls;

namespace SchoolFeeManagementSystem.Controllers
{
    [RoutePrefix("SFMS/Student")]
    public class StudentController : ApiController
    {
        StudentRepository _studentRepository;

        // Parameterless constructor so Web API can create the controller when DI is not configured
        public StudentController()
        {
            _studentRepository = new StudentRepository();
        }

        [HttpPost]

        [Route("Login")]
        public IHttpActionResult Login(StudentLogin studentLogin)
        {
            var result =  _studentRepository.Login(studentLogin);
            return Ok(result);
        }

        [HttpPost]
        [Route("ResetPassword")]

        public IHttpActionResult ResetPassword(StudentPasswordReset studentPasswordReset)
        {
            var result = _studentRepository.ResetPassword(studentPasswordReset);
            return Ok(result);
        }


        [HttpGet]
        [Route("PaymentHistory")]

        public IHttpActionResult PaymentHistory(int loggedInStudentID)
        {
            var result = _studentRepository.PaymentHistory(loggedInStudentID);
            return Ok(result);
        }


        [HttpGet]
        [Route("Fees")]

        public IHttpActionResult Fees(int loggedInStudentID)
        {
            var result = _studentRepository.Fees(loggedInStudentID);
            return Ok(result);
        }

        [HttpGet]
        [Route("Pending-fee/{studentId}")]
        public async Task<IHttpActionResult> GetAiPendingFee(int studentId)
        {
            var result = await _studentRepository.GetAiPendingFeeExplanation(studentId);
            return Ok(result);
        }

        [HttpPost]
        [Route("AnswerParentQuestion")]
        public async Task<IHttpActionResult> AnswerParentQuestion(ParentQuestionDto parentQuestionDto)
        {
            var result = await _studentRepository.AnswerParentQuestion(parentQuestionDto.StudentId, parentQuestionDto.Question);
            return Ok(result);
        }
    }
}
