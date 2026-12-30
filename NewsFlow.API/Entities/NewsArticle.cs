using NewsFlow.API.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewsFlow.API.Entities
{
    public class NewsArticle
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Summary { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        // Nội dung gốc (để đối chiếu / lưu bản nháp ban đầu)
        public string? OriginalContent { get; set; }

        // Đường dẫn ảnh đại diện bài viết 
        [MaxLength(1000)]
        public string? ThumbnailUrl { get; set; }


        // Đường dẫn file media (video/ audio) đi kèm bài viết 

        [MaxLength(1000)]
        public string? MediaFileUrl { get; set; }


        // Trạng thái bài viết (Draft, Pending, NeedsRevision, Approved, Published)
        [Required]
        public ArticleStatus Status { get; set; } = ArticleStatus.Draft;

        // Ghi chú của biên tập viên khi duyệt / trả bài CTV
        [MaxLength(1000)]
        public string? EditorNote { get; set; }


        // Đánh dấu tin nóng / khẩn cấp 
        public bool IsUrgent { get; set; } = false;

        // Các thẻ tag phục vụ tìm kiếm 
        [MaxLength(500)]
        public string? MetadataTags { get; set; }

        public int WordCount { get; set; }


        // Tg đọc/ phát tin ước tính
        public double EstimatedDuration { get; set; }

        // -- Khóa bài viết khi đang có người chỉnh sửa 


        // ID của người đang chỉnh sửa bài viết 
        [MaxLength(450)]
        public string? BeingEditedBy { get; set; }


        [ForeignKey(nameof(BeingEditedBy))]
        public ApplicationUser? EditorUser { get; set; }

        public DateTime? LockTime { get; set; }


        // -- Liên kết Category & Author 
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; } = null;

        [Required, MaxLength(450)]
        public string AuthorId { get; set; } = string.Empty;

        [ForeignKey(nameof(AuthorId))]
        public ApplicationUser? Author { get; set; } = null;


        // -- Thời gian xuất bản bài viết 
        public DateTime? PublishedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Thời điểm cập nhật bài viết gần nhất 
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
