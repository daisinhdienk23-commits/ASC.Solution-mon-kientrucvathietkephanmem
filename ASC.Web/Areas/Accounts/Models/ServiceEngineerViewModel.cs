using Microsoft.AspNetCore.Identity;

namespace ASC.Web.Areas.Accounts.Models
{
    public class ServiceEngineerViewModel
    {
        // Lưu trữ danh sách nhân viên Service Engineer
        public List<IdentityUser> ServiceEngineers { get; set; }

        // Lưu thông tin nhân viên thêm mới hoặc cập nhật
        public ServiceEngineerRegistrationViewModel Registration { get; set; }
    }
}