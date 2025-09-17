namespace GymLog.Workout.Pages.Workout;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExerciseCatalog;
using ExerciseSelection;
using Workout = GymLog.Workout.Workout;

public partial class WorkoutPageViewModel : ObservableObject
{
    private readonly IWorkoutService workoutService;
    private readonly IExerciseCatalogService exerciseCatalogService;

    [ObservableProperty]
    private bool canContinue;
    
    public ObservableCollection<WorkoutDto> History { get; }

    public WorkoutPageViewModel(IWorkoutService workoutService, IExerciseCatalogService exerciseCatalogService)
    {
        this.workoutService = workoutService;
        this.exerciseCatalogService = exerciseCatalogService;
        History = [];
        workoutService.Loading.ContinueWith(_ => FillHistory());
    }

    public async void EnterChoice()
    {
        if (workoutService.Current is null) return;

        var dto = History.FirstOrDefault(workout => workout.Id == workoutService.Current.Id);
        if (dto is not null)
        {
            var exerciseDtos = await GetHistoryExercises(workoutService.Current);
            dto.Update(exerciseDtos);
        }
        
        workoutService.Current = null;
    }

    public async void FillHistory()
    {
        History.Clear();
        var history = await workoutService.GetAsync();
        foreach (var workout in history)
        {
            var exerciseDtos = await GetHistoryExercises(workout);
            History.Add(new WorkoutDto(workout, exerciseDtos));
        }
    }

    [RelayCommand]
    private async Task NewWorkout()
    {
        var workout = new Workout();
        workoutService.Add(workout);
        workoutService.Current = workout;
        await Shell.Current.GoToAsync(nameof(ExerciseSelectionPage));
        await workoutService.Save();
        FillHistory();
    }

    [RelayCommand]
    private async Task ContinueWorkout(WorkoutDto? dto)
    {
        if (dto is null) return;
        var workout = await workoutService.GetAsync(dto.Id);
        if (workout is null) return;
        workoutService.Current = workout;
        await Shell.Current.GoToAsync(nameof(ExerciseSelectionPage));
    }

    private async Task<List<HistoryExerciseDto>> GetHistoryExercises(Workout workout)
    {
        var exerciseDtos = new List<HistoryExerciseDto>();
        foreach (var exercise in workout.Exercises)
        {
            var catalog = await exerciseCatalogService.GetAsync(exercise.ExerciseKey);
            var dto = new HistoryExerciseDto(workout.Date, exercise.Sets, catalog is not null ? catalog.Name : exercise.ExerciseKey.ToString());
            exerciseDtos.Add(dto);
        }

        if (exerciseDtos.Count > 0)
        {
            exerciseDtos.Last().NotLast = false;
        }

        return exerciseDtos;
    }
}