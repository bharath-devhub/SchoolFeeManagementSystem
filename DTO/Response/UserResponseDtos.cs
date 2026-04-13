using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SchoolFeeManagementSystem.DTO.Response
{
    public class UserResponseDtos
    {
        public class FilterParameterResponse
        {
            public ResponseResultDtos responseResultDtos { get; set; }
            public List<filterparameterdata> filterparameterdata { get; set; }

        }
        public class filterparameterdata
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
        }


    }
}