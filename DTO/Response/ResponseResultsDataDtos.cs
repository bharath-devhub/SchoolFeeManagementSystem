using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO.Response
{
    public class ResponseResultsDataDtos<T>
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public List<T> data { get; set; } = new List<T>();
    }

    public class ViewPendingFeeAdmin
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string ViewPendingFee { get; set; }
    }


    public class AuditLogFeeAdmin
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string auditLogFeeAdmin { get; set; }
    }


    public class ViewPaymentRecordAdmin
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string viewPaymentRecordAdmin { get; set; }
    }

    public class AuditLogAdmin
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string auditLogAdmin { get; set; }
    }

    public class PaymentHistory
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string paymentHistory { get; set; }
    }

    public class ViewStudents
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string viewStudents { get; set; }
    }


    public class GetProductResponseDto
    {
        public int id { get; set; }
        public string title { get; set; }
        public string brand { get; set; }
        public string description { get; set; }
        public string category { get; set; }
        public decimal price { get; set; }
        public decimal ratings { get; set; }   
        public decimal discount { get; set; }
        public int stock { get; set; }
        public string thumbnail { get; set; }
    }
    public class GetProductsResponseDto
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public List<GetProductResponseDto> products { get; set; } = new List<GetProductResponseDto>();
    }

}