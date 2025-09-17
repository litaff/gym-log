namespace GymLog.Workout.Pages.Workout;

public partial class WorkoutPage : ContentPage
{
    private readonly WorkoutPageViewModel viewModel;
    
    public WorkoutPage(WorkoutPageViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        viewModel.EnterChoice();
    }
}