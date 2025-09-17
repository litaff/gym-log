namespace GymLog;

using Workout.Pages.ExerciseSelection;
using Workout.Pages.SelectedExercise;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ExerciseSelectionPage), typeof(ExerciseSelectionPage));
        Routing.RegisterRoute(nameof(SelectedExercisePage), typeof(SelectedExercisePage));
    }
}