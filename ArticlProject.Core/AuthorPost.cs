using System.ComponentModel.DataAnnotations;

namespace ArticlProject.Core
{
    public class AuthorPost
    {
        [Display(Name = "المعرف")]
        public int Id { get; set; }

        [Required]
        [Display(Name = "معرف المستخدم")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "اسم المستخدم")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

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

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [Display(Name = "الصورة")]
        public string PostImageUrl { get; set; } = string.Empty;

        // Stored in UTC; formatted for display in the UI.
        [Display(Name = "تاريخ الإضافة")]
        public DateTime AddedDate { get; set; }

        // Navigation
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
