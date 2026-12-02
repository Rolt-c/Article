using System.ComponentModel.DataAnnotations;

namespace ArticlProject.CoreView
{
    /// <summary>Same as Author, but the image is an uploaded file.</summary>
    public class AuthorView
    {
        [Display(Name = "المعرف")]
        public int Id { get; set; }

        public string? UserId { get; set; }

        [Display(Name = "اسم المستخدم")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [StringLength(100, ErrorMessage = "أعلى قيمة للإدخال هي 100 حرف")]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "الصورة")]
        public IFormFile? ProfileImageUrl { get; set; }

        [StringLength(500, ErrorMessage = "أعلى قيمة للإدخال هي 500 حرف")]
        [Display(Name = "السيرة الذاتية")]
        public string? Bio { get; set; }

        [Url(ErrorMessage = "الرجاء إدخال رابط صحيح")]
        [Display(Name = "فيسبوك")]
        public string? FaceBook { get; set; }

        [Url(ErrorMessage = "الرجاء إدخال رابط صحيح")]
        [Display(Name = "إنستغرام")]
        public string? Instagram { get; set; }

        [Url(ErrorMessage = "الرجاء إدخال رابط صحيح")]
        [Display(Name = "تويتر")]
        public string? Twitter { get; set; }
    }
}
