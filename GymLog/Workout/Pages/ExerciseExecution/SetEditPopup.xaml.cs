namespace GymLog.Workout.Pages.ExerciseExecution;

using CommunityToolkit.Maui.Views;

public partial class SetEditPopup : Popup
{
    private readonly SetEditPopupViewModel viewModel;
    
    public SetEditPopup(SetEditPopupViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
        Console.WriteLine(Margin);
    }

    private void ConfirmButtonClicked(object? sender, EventArgs e)
    {
        if (viewModel.Weight <= 0 || viewModel.Reps <= 0) return;
        viewModel.ConfirmEdit();
        CloseAsync();
    }
    
    private void RemoveButtonClicked(object? sender, EventArgs e)
    {
        viewModel.RemoveSet();
        CloseAsync();
    }
}