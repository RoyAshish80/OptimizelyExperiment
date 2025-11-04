using EPiServer.Web;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using OptimizelyExperiment.Models.Blocks.Base;
using OptimizelyExperiment.Models.Media;
using System.ComponentModel.DataAnnotations;


namespace OptimizelyExperiment.Models.Blocks
{
    /*[ContentType(DisplayName = "Recipe Step Block", GUID = "0b043461-d951-4b9e-a769-9de24b18c7a9")]*/
    public class RecipeStepBlock:SiteBlockData
    {
        [CultureSpecific]
        [Display(Name = "Title", Order = 10)]
        public virtual string Title { get; set; }

        [CultureSpecific]
        [Display(Name = "Instructions", Order = 20)]
        public virtual XhtmlString Instructions { get; set; }

        [Display(Name = "Step Image", Order = 30)]
        [UIHint(UIHint.Image)]
        [AllowedTypes(typeof(RecipeImage))]
        public virtual ContentReference StepImage { get; set; }
    }
}
