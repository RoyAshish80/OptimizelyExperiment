using OptimizelyExperiment.Models.Blocks.Base;
using EPiServer.Web;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using OptimizelyExperiment.Models.Media;
using System.ComponentModel.DataAnnotations;
namespace OptimizelyExperiment.Models.Blocks
{
    public class FilterPanelBlock:SiteBlockData
    {
        [Display(Name = "Search Target", Order = 10)]
        public virtual PageReference SearchTarget { get; set; }

        [Display(Name = "Default Cuisine", Order = 20)]
        public virtual CategoryList DefaultCuisine { get; set; }
    }
}
