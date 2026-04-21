using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO
{
    public class ResponseResultDtos
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
    }

    public class LoginResponseDtos
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public string loginUserId { get; set; }
    }

    public class FormResponseDtos
    {
        public string formData { get; set; }
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
    }
    public class GetCartItem
    {
        public string productId { get; set; }
        public string title { get; set; }
        public string thumbnail { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
        public decimal total { get; set; }

    }
    public class GetCartItems
    {
        public string message { get; set; }
        public string status { get; set; }
        public string statusCode { get; set; }
        public List<GetCartItem> cartItems { get; set; } = new List<GetCartItem>();
    }
}