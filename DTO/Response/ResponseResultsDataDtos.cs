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
}