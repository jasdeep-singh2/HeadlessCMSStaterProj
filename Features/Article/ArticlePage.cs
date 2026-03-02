using System.ComponentModel.DataAnnotations;

namespace HeadlessCMSStaterProj.Features.Article
{
    [ContentType(DisplayName = "Article Page", GUID = "CDDF7B23-CE32-4CE5-8AE0-741576844057")]
    public class ArticlePage : PageData
    {
        [CultureSpecific]
        [Required]
        [Display(Name = "Heading", GroupName = SystemTabNames.Content, Order = 100)]
        public virtual string Heading { get; set; }

        [CultureSpecific]
        [Required]
        [Display(Name = "Main Body", GroupName = SystemTabNames.Content, Order = 200)]
        public virtual XhtmlString MainBody { get; set; }
    }
}
