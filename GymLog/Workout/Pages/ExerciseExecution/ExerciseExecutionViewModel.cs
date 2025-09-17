namespace GymLog.Workout.Pages.ExerciseExecution;

using System.Collections.ObjectModel;
using CommunityToolkit.Maui;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls.Shapes;

public partial class ExerciseExecutionViewModel : ObservableObject
{
    private readonly IWorkoutService workoutService;
    private readonly IPopupService popupService;

    [ObservableProperty]
    private int reps;
    [ObservableProperty]
    private float weight;
    
    private PerformedExercise current;
    
    public ObservableCollection<PerformedSetDto> PerformedSets { get; }

    public ExerciseExecutionViewModel(IWorkoutService workoutService, IPopupService popupService)
    {
        if (workoutService.Current?.Current is null) throw new NullReferenceException("Entered execution before selection!");
        this.workoutService = workoutService;
        this.popupService = popupService;
        PerformedSets = [];
        current = workoutService.Current!.Current!;
        FillSets(current.Sets);
    }
    
    [RelayCommand]
    private void AddSet()
    {
        if (Weight <= 0 || Reps <= 0) return;
        current.Sets.Add(new PerformedSet(Reps, Weight));
        workoutService.Save();
        PerformedSets.Clear();
        FillSets(current.Sets);
    }

    public void FillSets(List<PerformedSet> sets)
    {
        for (var i = 0; i < sets.Count; i++)
        {
            PerformedSets.Add(new PerformedSetDto
            {
                Index = i + 1,
                Reps = sets[i].Reps,
                Weight = sets[i].Weight
            });
        }
    }

    [RelayCommand]
    private async Task EditSet(PerformedSetDto? dto)
    {
        if (dto is null) return;

        var query = new Dictionary<string, object>
        {
            { nameof(SetEditPopupViewModel.Set), dto }
        };
        var resources = Application.Current!.Resources;
        var options = new PopupOptions()
        {
            Shadow = null,
            Shape = new RoundRectangle
            {
                CornerRadius = 8,
                Stroke = new SolidColorBrush((Color)resources["Tertiary"]),
                StrokeThickness = 1,
                Margin = new Thickness(0)
            }
        };
        await popupService.ShowPopupAsync<SetEditPopupViewModel>(Shell.Current, options, query);

        if (dto.MarkedDelete)
        {
            DeleteSet(dto);
            return;
        }

        var entry = current.Sets[dto.Index - 1];

        entry.Reps = dto.Reps;
        entry.Weight = dto.Weight;

        await workoutService.Save();
    }

    [RelayCommand]
    private void DeleteSet(PerformedSetDto? dto)
    {
        if (dto is null) return;

        current.Sets.RemoveAt(dto.Index - 1);
        workoutService.Save();
        PerformedSets.Clear();
        FillSets(current.Sets);
    }
}