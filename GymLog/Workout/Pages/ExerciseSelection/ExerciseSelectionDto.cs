namespace GymLog.Workout.Pages.ExerciseSelection;

using CommunityToolkit.Mvvm.ComponentModel;
using ExerciseCatalog;

public partial class ExerciseSelectionDto : ObservableObject
{
    [ObservableProperty]
    private Guid id;
    [ObservableProperty]
    private string name;

    public ExerciseSelectionDto(ExerciseCatalogEntry entry)
    {
        Id = entry.Id;
        Name = entry.Name;
    }
}