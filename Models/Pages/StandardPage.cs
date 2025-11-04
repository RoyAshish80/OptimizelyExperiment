using EPiServer.Web;
using EPiServer.Core;
using EPiServer.SpecializedProperties;
using System.ComponentModel.DataAnnotations;
using OptimizelyExperiment.Models.Pages.Base;
namespace OptimizelyExperiment.Models.Pages
{
    [ContentType(DisplayName = "Standard Page", GUID = "257d735d-a92f-4e23-98f9-8e3d5aaeb3df", Description ="Standard Page")]
    public class StandardPage : SitePageData
    {
    }
}
