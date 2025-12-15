using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO.Response
{
    public class FeesResponseDto
    {
        public int FeeID { get; set; }
        public int StudentID { get; set; }
        public string Name { get; set; }
        public string Class { get; set; }
        public string Email { get; set; }
        public string FeeType { get; set; }
        public string AcademicYear { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
    }
}