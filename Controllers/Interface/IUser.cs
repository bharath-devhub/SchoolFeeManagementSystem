using SchoolFeeManagementSystem.DTO;
using SchoolFeeManagementSystem.DTO.Request;
using SchoolFeeManagementSystem.DTO.Response;
using SchoolFeeManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.UI.WebControls;

namespace SchoolFeeManagementSystem.Controllers.Interface
{
    public interface IUser
    {
        LoginResponseDtos RegisterUser(RegisterUser registerUser);
        LoginResponseDtos UserLogin(UserLogin userLogin);
        ResponseResultDtos ResetPassword(ResetPassword resetPassword);
        ResponseResultDtos AddStudent(AddStudent addStudent);
        ResponseResultDtos AddStudentFee(AddStudentFee addStudentFee);
        ResponseResultDtos AddStudentPayment(AddStudentPayment addStudentPayment);
        ViewPendingFeeAdmin ViewPendingFees(int? studentId = null);
        ViewPaymentRecordAdmin ViewPaymentRecord(int? StudentId = null);
        AuditLogFeeAdmin ViewFeeAuditLog(int loginUserId, int? studentId = null);
        AuditLogAdmin ViewAuditLog(int loginUserId);
        ViewStudents ViewStudents(int loginUserId, int? studentId = null);
        GetProductsResponseDto GetProducts(string search);
        ResponseResultDtos ManageCart(ManageCart req);
        GetCartItems GetCartItems();
        ResponseResultDtos CheckOut();
    }
}