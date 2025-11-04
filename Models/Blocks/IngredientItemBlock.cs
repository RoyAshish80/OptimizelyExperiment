using OptimizelyExperiment.Models.Blocks.Base;
using System.ComponentModel.DataAnnotations;

namespace OptimizelyExperiment.Models.Blocks
{
    [ContentType(DisplayName = "Ingredient Item", GUID = "20a015a2-4a5e-4160-8671-8f7e0530f3ec")]
    public class IngredientItemBlock:SiteBlockData
    {
        [CultureSpecific]
        [Display(Name = "Ingredient Name", Order =10)]
        public virtual string IngredientName { get; set; }

        [Display(Name = "Quantity", Order = 20)]
        public virtual int Quantity { get; set; }

        [Display(Name = "Unit", Order = 30)]
        public virtual string Unit { get; set; }
    }
}
