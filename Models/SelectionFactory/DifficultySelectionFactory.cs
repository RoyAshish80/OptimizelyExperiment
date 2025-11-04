
using EPiServer.Shell.ObjectEditing;

namespace OptimizelyExperiment.Models.SelectionFactory
{
    public class DifficultySelectionFactory : ISelectionFactory
    {
        IEnumerable<ISelectItem> ISelectionFactory.GetSelections(ExtendedMetadata metadata) =>
            new[]
        {
            new SelectItem {Text="Easy", Value="easy"},
            new SelectItem {Text="Medium", Value="medium"},
            new SelectItem {Text="Hard", Value="hard"}
        };
    }
}
