using System.ComponentModel.DataAnnotations;

namespace ArticlProject.Core
{
    public class Category
    {
        [Display(Name = "المعرف")]
        public int Id { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [Display(Name = "اسم الصنف")]
        [MaxLength(50, ErrorMessage = "أعلى قيمة للإدخال هي 50 حرفاً")]
        [MinLength(2, ErrorMessage = "أدنى قيمة للإدخال هي حرفان")]
        [DataType(DataType.Text)]
        public string Name { get; set; } = string.Empty;

        // Navigation
        public virtual ICollection<AuthorPost> AuthorPosts { get; set; } = new List<AuthorPost>();
    }
}
