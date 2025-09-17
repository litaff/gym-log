namespace GymLog.Workout.Pages.ExerciseHistory;

public partial class ExerciseHistoryView : ContentView
{
    private readonly ExerciseHistoryViewModel viewModel;
    
    public ExerciseHistoryView(ExerciseHistoryViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }
}