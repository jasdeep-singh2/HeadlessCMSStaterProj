using System.ComponentModel.DataAnnotations;

namespace HeadlessCMSStaterProj.Features.Home
{
    [ContentType(DisplayName = "Home Page", GUID = "5158D88A-0679-4B68-8805-856C975C005C")]
    public class HomePage : PageData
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