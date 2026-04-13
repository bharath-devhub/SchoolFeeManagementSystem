using SchoolFeeManagementSystem.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolFeeManagementSystem.Controllers.Interface
{
    public interface IConfig
    {
        FormResponseDtos GetFormFields(int formId);
    }
}
