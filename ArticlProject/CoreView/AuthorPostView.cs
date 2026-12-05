using System.ComponentModel.DataAnnotations;

namespace ArticlProject.CoreView
{
    /// <summary>Same fields as AuthorPost, but the image is an uploaded file.</summary>
    public class AuthorPostView
    {
        [Display(Name = "المعرف")]
        public int Id { get; set; }

        // Stamped by the server; the posted values are never trusted.
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [Display(Name = "الصنف")]
        [DataType(DataType.Text)]
        public string PostCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [StringLength(150, ErrorMessage = "أعلى قيمة للإدخال هي 150 حرفاً")]
        [Display(Name = "العنوان")]
        [DataType(DataType.Text)]
        public string PostTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [Display(Name = "الوصف")]
        [DataType(DataType.MultilineText)]
        public string PostDescription { get; set; } = string.Empty;

        // Required on create (checked in the controller), optional on edit.
        [Display(Name = "الصورة")]
        [DataType(DataType.Upload)]
        public IFormFile? PostImageUrl { get; set; }

        [Display(Name = "تاريخ الإضافة")]
        public DateTime AddedDate { get; set; }

        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }
}
