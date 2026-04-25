using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace ASC.Web.Areas.Accounts.Models
{
    public class CustomerViewModel
    {
        // Lưu trữ danh sách khách hàng
        public List<IdentityUser> Customers { get; set; }

        // Lưu thông tin khách hàng cần cập nhật
        public CustomerRegistrationViewModel Registration { get; set; }
    }
}