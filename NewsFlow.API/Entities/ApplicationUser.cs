using Microsoft.AspNetCore.Identity;

namespace NewsFlow.API.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // string.Empty gán giá trị mặc định là chuỗi rỗng
        public string FullName { get; set; } = string.Empty;

        // string? cho phép thuộc tính nhận giá trị null
        public string? AvatarUrl { get; set; }

        // mặc định khi mới tạo tt account = true 
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
