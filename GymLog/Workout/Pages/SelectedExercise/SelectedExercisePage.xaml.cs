namespace GymLog.Workout.Pages.SelectedExercise;

public partial class SelectedExercisePage : ContentPage
{
    public SelectedExercisePage(SelectedExercisePageViewModel viewModel)
    {
        BindingContext = viewModel;
        InitializeComponent();
    }
}