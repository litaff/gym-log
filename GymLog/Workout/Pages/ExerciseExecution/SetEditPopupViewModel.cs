namespace GymLog.Workout.Pages.ExerciseExecution;

using CommunityToolkit.Mvvm.ComponentModel;

public partial class SetEditPopupViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private int reps;
    [ObservableProperty]
    private float weight;
    public PerformedSetDto? Set { get; private set; }

    public SetEditPopupViewModel()
    {
        Set = null;
    }

    public void ConfirmEdit()
    {
        if (Set is null) return;
        Set.Weight = Weight;
        Set.Reps = Reps;
    }

    public void RemoveSet()
    {
        if (Set is null) return;
        Set.MarkedDelete = true;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Set = (PerformedSetDto)query[nameof(Set)];
        Weight = Set.Weight;
        Reps = Set.Reps;
    }
}