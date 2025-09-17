namespace GymLog.Workout.Pages.ExerciseSelection;

public partial class ExerciseSelectionPage : ContentPage
{
    private readonly ExerciseSelectionPageViewModel viewModel;
    
    public ExerciseSelectionPage(ExerciseSelectionPageViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }
}