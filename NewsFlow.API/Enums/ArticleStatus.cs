namespace NewsFlow.API.Enums
{
    public enum ArticleStatus
    {
        Draft = 0,  // Bản nháp 
        Pending = 1, // Chờ biên tập 
        NeedsRevision = 2, // Yêu cầu chỉnh sửa 
        Approved = 3,  // Đã biên tập / Chờ xuất bản
        Published = 4   // Đã xuất bản
    }
}
