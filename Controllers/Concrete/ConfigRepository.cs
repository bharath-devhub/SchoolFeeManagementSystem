using SchoolFeeManagementSystem.Controllers.Interface;
using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.Models;
using System;
using System.Data.Entity.Core.Objects;

namespace SchoolFeeManagementSystem.Controllers.Concrete
{
    public class ConfigRepository : IConfig
    {
        SchoolFeeMngSysEntities _SFMSstudent;
        FormResponseDtos responseDto;
        public ConfigRepository()
        {
            _SFMSstudent = new SchoolFeeMngSysEntities();
            responseDto = new FormResponseDtos();
        }

        public FormResponseDtos GetFormFields(int formId)
        {
            try
            {
                ObjectParameter Response = new ObjectParameter("Response", typeof(string));
                ObjectParameter StatusCode = new ObjectParameter("StatusCode", typeof(string));

                _SFMSstudent.USP_GET_FROM_FIELDS(formId, Response, StatusCode);
                responseDto.formData = Response.Value.ToString();
                responseDto.message = "Success"; // JSON comes here
                responseDto.status = "Success";
                responseDto.statusCode = StatusCode.Value.ToString();
            }
            catch (Exception ex)
            {
                responseDto.message = ex.Message;
                responseDto.status = "Failed";
                responseDto.statusCode = "400";
            }

            return responseDto;
        }

    }

    }
