using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;

namespace SchoolFeeManagementSystem
{
    public class BaseController : ApiController
    {
        // Flag: Has Dispose already been called?
        bool disposed = false;
        // Instantiate a SafeHandle instance.
        SafeHandle handle = new SafeFileHandle(IntPtr.Zero, true);

        // Public implementation of Dispose pattern callable by consumers.
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern.
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                handle.Dispose();
                // Free any other managed objects here.
                //
            }

            // Free any unmanaged objects here.
            //
            disposed = true;
        }

        private IHttpActionResult JsonResponse(HttpStatusCode statusCode, object data)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new ObjectContent(
                    data?.GetType() ?? typeof(object),
                    data,
                    GlobalConfiguration.Configuration.Formatters.JsonFormatter)
            };
            return new ResponseMessageResult(response);
        }

        protected IHttpActionResult Success(object data)
        {
            return JsonResponse(HttpStatusCode.OK, data);
        }

        protected IHttpActionResult CreatedResponse(object data)
        {
            return JsonResponse(HttpStatusCode.Created, data);
        }

        protected IHttpActionResult BadRequestResponseMessage(string message)
        {
            return JsonResponse(HttpStatusCode.BadRequest, new { message });
        }
        protected IHttpActionResult BadRequestResponse(object data)
        {
            return JsonResponse(HttpStatusCode.BadRequest, data);
        }

        protected IHttpActionResult NotFoundResponse(object data)
        {
            return JsonResponse(HttpStatusCode.NotFound, data);
        }

        protected IHttpActionResult ErrorResponse(object data)
        {
            return JsonResponse(HttpStatusCode.InternalServerError, data);
        }
    }
}

