using SchoolFeeManagementSystem.Controllers.Concrete;
using SchoolFeeManagementSystem.Controllers.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using RouteAttribute = System.Web.Http.RouteAttribute;
using RoutePrefixAttribute = System.Web.Http.RoutePrefixAttribute;

namespace SchoolFeeManagementSystem.Controllers
{
    [RoutePrefix("SFMS/Config")]
    public class ConfigController : ApiController
    {
        
        IConfig repo;
        public ConfigController() { 
        repo = new ConfigRepository();
        }

        [HttpGet]
        [Route("GetFormFields")]
        public IHttpActionResult GetFormFields(int formId)
        {
            var result = repo.GetFormFields(formId);
            return Ok(result);
        }
    }
}
