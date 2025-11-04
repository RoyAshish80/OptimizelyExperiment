using EPiServer.Core;
using EPiServer.SpecializedProperties;
using OptimizelyExperiment.Models.Pages.Base;
using System.ComponentModel.DataAnnotations;

namespace OptimizelyExperiment.Models.Pages
{
    [ContentType(DisplayName = "Start Page", GUID= "bb1e9c6a-f810-4e33-bb1f-2687000968cd", Description="Optimizely Experimentation Home Page")]
    public class StartPage: SitePageData
    {
        [CultureSpecific]
        [Display(Name = "Site Title", GroupName = "Content", Order = 10)]
        public virtual string SiteTitle { get; set; }

        [CultureSpecific]
        [Display(Name = "Site Description", GroupName = "Content", Order = 20)]
        [UIHint("TextArea")]
        public virtual string SiteDescription { get; set; }
    }
}
