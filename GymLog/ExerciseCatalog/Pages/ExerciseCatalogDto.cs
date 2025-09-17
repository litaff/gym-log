namespace GymLog.ExerciseCatalog.Pages;

using CommunityToolkit.Mvvm.ComponentModel;

public partial class ExerciseCatalogDto : ObservableObject
{
    [ObservableProperty]
    private string name;
    
    public Guid Id { get; }

    public ExerciseCatalogDto(ExerciseCatalogEntry entry)
    {
        Id = entry.Id;
        name = entry.Name;
    }
}