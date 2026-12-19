using Microsoft.AspNetCore.Http;

namespace KoiPond.Infrastructure
{
    /// <summary>
    /// Quy tắc chung cho file người dùng tải lên. File được lưu trong wwwroot và phục vụ công khai,
    /// nên chỉ nhận ảnh / tài liệu, không nhận .html, .svg, .js… (tránh XSS qua file tải lên).
    /// </summary>
    public static class UploadRules
    {
        public const long MaxBytes = 10 * 1024 * 1024; // 10 MB

        public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        public static readonly string[] DocumentExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".zip" };

        /// <summary>Trả về thông báo lỗi, hoặc null nếu file hợp lệ.</summary>
        public static string? Validate(IFormFile? file, string[] allowed, bool required)
        {
            if (file == null || file.Length == 0)
                return required ? "Vui lòng chọn file đính kèm." : null;
            if (file.Length > MaxBytes)
                return "File quá lớn (tối đa 10 MB).";
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (Array.IndexOf(allowed, ext) < 0)
                return "Định dạng file không được hỗ trợ (" + string.Join(", ", allowed) + ").";
            return null;
        }
    }
}
