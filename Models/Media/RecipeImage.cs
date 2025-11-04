using EPiServer.Framework.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace OptimizelyExperiment.Models.Media
{
    [ContentType(DisplayName ="Recipe Image", GUID = "59137617-1b61-4536-afa6-9714384290e3", Description ="Recipe Image")]
    [MediaDescriptor(ExtensionString="jpg,jpeg,png,webp")]
    public class RecipeImage: ImageData
    {
        [Editable(true)]
        [Display(Name="Alt text", Order =10)]
        public virtual string AltText { get; set; }

    }
}
