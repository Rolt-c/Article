using System.ComponentModel.DataAnnotations;

namespace ArticlProject.Core
{
    public class Author
    {
        [Display(Name = "المعرف")]
        public int Id { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [Display(Name = "معرف المستخدم")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [Display(Name = "اسم المستخدم")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [StringLength(100, ErrorMessage = "أعلى قيمة للإدخال هي 100 حرف")]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "الصورة")]
        public string? ProfileImageUrl { get; set; }

        [StringLength(500, ErrorMessage = "أعلى قيمة للإدخال هي 500 حرف")]
        [Display(Name = "السيرة الذاتية")]
        public string? Bio { get; set; }

        [Url(ErrorMessage = "الرجاء إدخال رابط صحيح")]
        [StringLength(300, ErrorMessage = "أعلى قيمة للإدخال هي 300 حرف")]
        [Display(Name = "فيسبوك")]
        public string? FaceBook { get; set; }

        [Url(ErrorMessage = "الرجاء إدخال رابط صحيح")]
        [StringLength(300, ErrorMessage = "أعلى قيمة للإدخال هي 300 حرف")]
        [Display(Name = "إنستغرام")]
        public string? Instagram { get; set; }

        [Url(ErrorMessage = "الرجاء إدخال رابط صحيح")]
        [StringLength(300, ErrorMessage = "أعلى قيمة للإدخال هي 300 حرف")]
        [Display(Name = "تويتر")]
        public string? Twitter { get; set; }

        // Navigation
        public virtual ICollection<AuthorPost> AuthorPosts { get; set; } = new List<AuthorPost>();
    }
}
