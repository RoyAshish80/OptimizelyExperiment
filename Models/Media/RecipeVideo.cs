using EPiServer.Framework.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace OptimizelyExperiment.Models.Media
{
    [ContentType(DisplayName = "Recipe Video", GUID = "67e647a0-5253-42e8-8698-3262a5a88a22", Description = "Recipe Video")]
    [MediaDescriptor(ExtensionString = "mp4,webm,ogg")]
    public class RecipeVideo : VideoData
    {
        [Editable(true)]
        [Display(Name = "Recipe Video Title", Order = 10)]
        public virtual string RecipeVideoTitle { get; set; }

        [Editable(true)]
        [Display(Name = "Recipe Video Description", Order = 20)]
        public virtual string RecipeVideoDescription { get; set; }

        [Editable(true)]
        [Display(Name = "Recipe Video Thumbnail", Order = 30)]
        public virtual ContentReference RecipeVideoThumbnail { get; set; }

    }
}
