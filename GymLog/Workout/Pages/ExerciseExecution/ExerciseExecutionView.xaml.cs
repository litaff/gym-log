namespace GymLog.Workout.Pages.ExerciseExecution;

using Android.Content.Res;
using Android.Graphics;

public partial class ExerciseExecutionView : ContentView
{
    private readonly ExerciseExecutionViewModel viewModel;

    public ExerciseExecutionView(ExerciseExecutionViewModel viewModel)
    {
        this.viewModel = viewModel;
        BindingContext = viewModel;
        InitializeComponent();
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("Colors", (handler, entry) =>
        {
            handler.PlatformView.TextCursorDrawable?.SetTint(Color.ParseColor("#f7374f"));
            handler.PlatformView.BackgroundTintList = ColorStateList.ValueOf(Color.Transparent);
        });
    }
}