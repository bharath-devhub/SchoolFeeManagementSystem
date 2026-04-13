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
        LoginResponseDtos loginResponseDtos;
        SchoolFeeMngSysEntities _SFMSstudent;
        public StudentRepository()
        {
            responseResultDtos = new ResponseResultDtos();
            _SFMSstudent = new SchoolFeeMngSysEntities();
            loginResponseDtos = new LoginResponseDtos();
        }
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        public LoginResponseDtos Login(StudentLogin studentLogin)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter StatusCode = new ObjectParameter("StatusCode", typeof(string));
                ObjectParameter LoginUserId = new ObjectParameter("LoginUserId", typeof(string));


                string JSON_DATA = JsonConvert.SerializeObject(studentLogin);
                _SFMSstudent.usp_StdLogin(JSON_DATA, Response, StatusCode, LoginUserId);

                loginResponseDtos.message = Response.Value.ToString();
                loginResponseDtos.status = "Success";
                loginResponseDtos.statusCode = StatusCode.Value.ToString();
                loginResponseDtos.loginUserId = LoginUserId.Value.ToString();
            }
            catch (Exception ex)
            {
                loginResponseDtos.message = ex.Message;
                loginResponseDtos.status = "Failed";
                loginResponseDtos.statusCode = "400";
                loginResponseDtos.loginUserId = "";
            }
            return loginResponseDtos;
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

        public ResponseResultsDataDtos<usp_StudentPaymentHistory_Result> PaymentHistory(int loginStudentId)
        {
            var responseResultDataDtos = new ResponseResultsDataDtos<usp_StudentPaymentHistory_Result>();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(Response);
                var listofpayments = _SFMSstudent.usp_StudentPaymentHistory(loginStudentId, Response).ToList();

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

        public ResponseResultsDataDtos<usp_StudentViewFees_Result> Fees(int loginStudentId)
        {
            var responseResultDataDtos = new ResponseResultsDataDtos<usp_StudentViewFees_Result>();
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                string JSON_DATA = JsonConvert.SerializeObject(Response);
                var listofFees = _SFMSstudent.usp_StudentViewFees(loginStudentId, Response).ToList();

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

        public async Task<ResponseResultDtos> GetAiPendingFeeExplanation(int loginStudentId)
        {
            var aiResponse = new ResponseResultDtos();

            try
            {
                var feeResult = Fees(loginStudentId);
                var paymentResult = PaymentHistory(loginStudentId);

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
                    aiResponse.message = "Dear Student, we are pleased to inform you that all school fees have been fully paid and there is no pending balance. Thank you for your timely payment.";
                    aiResponse.status = "Success";
                    aiResponse.statusCode = "200";
                }

                else
                {
                    string prompt = $@"
                You are a school fee notification assistant.

                Rules:
                - Write in simple, professional English
                - Address the message to student
                - Use only Indian Rupees (₹)
                - Do NOT use placeholders or signatures
                - Keep the message within 2 to 3 lines
                - Do NOT use capital letters for the full sentence
                - Do NOT use /n in the sentence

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


        public async Task<ResponseResultDtos> QuestionAnswer(QuestionAnswerRequest request)
        {
            var QuestionResponse = new ResponseResultDtos();

            try
            {
                var feeResult = Fees(request.loginStudentId);
                var paymentResult = PaymentHistory(request.loginStudentId);

                decimal totalFee = feeResult.data.Sum(x => Convert.ToDecimal(x.TotalAmount));
                decimal totalPaid = paymentResult.data.Sum(x => Convert.ToDecimal(x.AmountPaid));
                DateTime lastDate = Convert.ToDateTime(feeResult.data.FirstOrDefault()?.DueDate);
                decimal pending = totalFee - totalPaid;
                var duedate = lastDate.ToString("dd MMMM yyyy");
                //You are a school fee assistant.

                //DATA:
                //Total={totalFee}
                //Paid={totalPaid}
                //Pending={pending}
                //Due={lastDate:yyyy-MM-dd}

                //QUESTION:
                //{request.question}

                //RULES:
                //- Answer only from DATA
                //- Do not change numbers
                //- Maximum 2 lines
                //- Be direct and specific
                //- If not fee-related, say: Please contact the school office

                //ANSWER:
                //";

                //string prompt = $@"
                //Fee Details:
                //Total: ₹{totalFee}, Paid: ₹{totalPaid}, Pending: ₹{pending}, Duedate: {lastDate:yyyy-MM-dd}
                //Q:{request.question}
                //A (max 2 lines, ONLY RELATED to Fee Details, else say Please contact school office, Write in simple professional English):";

                //string prompt = $@"
                //Total: ₹{totalFee}, Paid: ₹{totalPaid}, Pending: ₹{pending}, Duedate: {lastDate:yyyy-MM-dd}.
                //Q:{request.question}
                //A:Answer in 1-2 lines using only these values. If not related, say 'Please contact the school office.'";

                //string prompt = $@"
                //DATA: Total: ₹{totalFee}, Paid: ₹{totalPaid}, Pending: ₹{pending}, Duedate: {lastDate}
                //Q:{request.question}
                //RULES:
                //- Use ONLY DATA
                //- Do NOT change numbers
                //- Be direct to Q and Reply with simple profesional English
                //- Max 2 lines
                //- If not fee-related, reply exactly: Please contact the school office.
                //A:";

                //string prompt = $@"
                //DATA: Total= ₹{totalFee}, Paid= ₹{totalPaid}, Pending= ₹{pending}, Duedate= {duedate}.
                //You are a school fee assistant.Be direct to Q use simple professional English in 2 lines.Do NOT change DATA. 
                //Q:{request.question}. A: Use only DATA. NO discounts/ offers.Else say contact school office.";

                //Q:{request.question}
                //A: Use only data.Be direct to Q use simple professional English.2 lines max.No discounts/ offers.Else say contact school office.";

                //RULES:
                //- Use ONLY DATA
                //- Do NOT change numbers
                //- Be direct and use simple professional English
                //- Max 2 lines
                //- Do NOT mention offers, discounts, refunds, or concessions
                //- If not fee-related, reply exactly: Please contact the school office.
                //A:"";

                string prompt = $@"
                DATA: Total= ₹{totalFee}, Paid= ₹{totalPaid}, Pending= ₹{pending}, Duedate= {duedate}. 
                Q:{request.question}.";

                var answer = await CallOllama(prompt);

                QuestionResponse.message = answer;
                QuestionResponse.status = "Success";
                QuestionResponse.statusCode = "200";
            }
            
            catch
            (Exception ex)
            {
                QuestionResponse.message = ex.Message;
                QuestionResponse.status = "Failed";
                QuestionResponse.statusCode = "400";
            }
            return QuestionResponse;
        }
        private async Task<string> CallOllama(string prompt)
        {
            try
            {
                var requestBody = new
                {
                    model = "fee-assistantNC",
                    prompt = prompt,
                    stream = false,
                    keep_alive = "60m",
                    //options = new
                    //{
                    //    num_predict = 50,
                    //    temperature = 0.1,    
                    //    top_k = 10,
                    //    top_p = 0.1,
                    //    repeat_penalty = 1.1
                    //}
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