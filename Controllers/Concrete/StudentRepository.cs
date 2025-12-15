using Newtonsoft.Json;
using SchoolFeeManagementSystem.Controllers.Interface;
using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.DTO.Response;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;

namespace SchoolFeeManagementSystem.Controllers.Concrete
{

    public class StudentRepository : IStudent
    {
        ResponseResultDtos responseResultDtos;
        SchoolFeeMngSysEntities _SFMSstudent;
        public StudentRepository()
        {
            responseResultDtos = new ResponseResultDtos();
            _SFMSstudent = new SchoolFeeMngSysEntities();
        }
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        public ResponseResultDtos Login(StudentLogin studentLogin)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(studentLogin);
                _SFMSstudent.usp_StdLogin(JSON_DATA, Response);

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

        public ResponseResultDtos ResetPassword(StudentPasswordReset studentPasswordReset)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(studentPasswordReset);
                _SFMSstudent.usp_StuPasswordReset(JSON_DATA, Response);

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

        public ResponseResultsDataDtos<usp_StudentPaymentHistory_Result> PaymentHistory(int loggedInStudentID)
        {
            var responseResultDataDtos = new ResponseResultsDataDtos<usp_StudentPaymentHistory_Result>();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(Response);
                var listofpayments = _SFMSstudent.usp_StudentPaymentHistory(loggedInStudentID, Response).ToList();

                responseResultDataDtos.message = Response.Value.ToString();
                responseResultDataDtos.status = "Success";
                responseResultDataDtos.statusCode = "200";
                responseResultDataDtos.data = listofpayments;

            }
            catch (Exception ex)
            {
                responseResultDataDtos.message = ex.Message;
                responseResultDataDtos.status = "Failed";
                responseResultDataDtos.statusCode = "400";
            }
            return responseResultDataDtos;
        }

        public ResponseResultsDataDtos<usp_StudentViewFees_Result> Fees(int loggedInStudentID)
        {
            var responseResultDataDtos = new ResponseResultsDataDtos<usp_StudentViewFees_Result>();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(Response);
                var listofFees = _SFMSstudent.usp_StudentViewFees(loggedInStudentID, Response).ToList();

                responseResultDataDtos.message = Response.Value.ToString();
                responseResultDataDtos.status = "Success";
                responseResultDataDtos.statusCode = "200";
                responseResultDataDtos.data = listofFees;

            }
            catch (Exception ex)
            {
                responseResultDataDtos.message = ex.Message;
                responseResultDataDtos.status = "Failed";
                responseResultDataDtos.statusCode = "400";
            }
            return responseResultDataDtos;
        }

        public async Task<ResponseResultDtos> GetAiPendingFeeExplanation(int loggedInStudentID)
        {
            var aiResponse = new ResponseResultDtos();

            try
            {
                var feeResult = Fees(loggedInStudentID);
                var paymentResult = PaymentHistory(loggedInStudentID);

                if (feeResult.data == null || feeResult.data.Count == 0)
                    throw new Exception("Fee details not found.");

                decimal totalFee = feeResult.data.Sum(x => Convert.ToDecimal(x.TotalAmount));

                decimal totalPaid = 0;
                if (paymentResult.data != null && paymentResult.data.Count > 0)
                {
                    totalPaid = paymentResult.data.Sum(x => Convert.ToDecimal(x.AmountPaid));
                }

                decimal pending = totalFee - totalPaid;

                if (pending <= 0)
                {
                    aiResponse.message = "Dear Parent, we are pleased to inform you that all school fees have been fully paid and there is no pending balance. Thank you for your timely payment.";
                    aiResponse.status = "Success";
                    aiResponse.statusCode = "200";
                }

                else
                {
                    string prompt = $@"
                You are a school fee notification assistant.

                Rules:
                - Write in simple, professional English
                - Address the message to Parent
                - Use only Indian Rupees (₹)
                - Do NOT use placeholders or signatures
                - Keep the message within 2 to 3 lines
                - Do NOT use capital letters for the full sentence

                Pending Fee: ₹{pending}
                Due Time: 2 weeks

                Generate the final message now.
                ";
                    string aiText = await CallOllama(prompt);

                    aiResponse.message = aiText;
                    aiResponse.status = "Success";
                    aiResponse.statusCode = "200";
                }
            }
            catch (Exception ex)
            {
                aiResponse.message = ex.Message;
                aiResponse.status = "Failed";
                aiResponse.statusCode = "400";
            }

            return aiResponse;
        }



        public async Task<ResponseResultDtos> AnswerParentQuestion(int studentId, string question)
        {
            var parentQuestionResponse = new ResponseResultDtos();

            try
            {
                var feeResult = Fees(studentId);
                var paymentResult = PaymentHistory(studentId);

                decimal totalFee = feeResult.data.Sum(x => Convert.ToDecimal(x.TotalAmount));
                decimal totalPaid = paymentResult.data.Sum(x => Convert.ToDecimal(x.AmountPaid));
                DateTime lastDate = Convert.ToDateTime(feeResult.data.FirstOrDefault()?.DueDate);
                decimal pending = totalFee - totalPaid;

                string prompt = $@"
                    You are a school parent support assistant.

                    Total Fee: ₹{totalFee}
                    Total Paid: ₹{totalPaid}
                    Pending Fee: ₹{pending}
                    Duedate for Payment: {lastDate}

                    Parent Question:
                    {question}

                    Rules:
                    - Write in simple, professional English
                    - Respond in ENGLISH ONLY
                    - Do NOT use Hindi or any other language
                    - Answer clearly and politely in simple English
                    - Use only Indian Rupees (₹)
                    - Do NOT guess missing data
                    - Do NOT use placeholders, brackets, or signatures
                    - If the question is not related to fees or payments, reply exactly: 'Please contact the school office.'
                    - Keep the answer short and clear (2–3 lines max)
                    - Do NOT offer discounts, waivers, or policy changes
                    - Do NOT promise refunds or approvals
                    Give the final answer now.
                    ";

                var answer = await CallOllama(prompt);

                parentQuestionResponse.message = answer;
                parentQuestionResponse.status = "Success"; 
                parentQuestionResponse.statusCode = "200";
            }
            
            catch
            (Exception ex)
            {
                parentQuestionResponse.message = ex.Message;
                parentQuestionResponse.status = "Failed";
                parentQuestionResponse.statusCode = "400";

            }
            return parentQuestionResponse;
        }
        private async Task<string> CallOllama(string prompt)
        {
            try
            {
                var requestBody = new
                {
                    model = "llama3.2:1b",
                    prompt = prompt,
                    stream = false,
                    options = new
                    {
                        num_predict = 120
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    "http://localhost:11434/api/generate",
                    content
                );

                var result = await response.Content.ReadAsStringAsync();

                var jo = Newtonsoft.Json.Linq.JObject.Parse(result);

                if (jo["response"] == null)
                {
                    return "Ollama response field not found. Full JSON: " + result;
                }

                return jo["response"].ToString();
            }
            catch (TaskCanceledException)
            {
                return "Ollama timeout: The model took too long to respond. Try again.";
            }
            catch (Exception ex)
            {
                return "Error calling Ollama: " + ex.Message;
            }
        }
    }
}