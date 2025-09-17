namespace GymLog;

using Android.Content.Res;
using CommunityToolkit.Maui;
using ExerciseCatalog;
using ExerciseCatalog.Pages;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
using PanCardView;
using Sharpnado.Tabs;
using Workout;
using Workout.Pages.ExerciseExecution;
using Workout.Pages.ExerciseHistory;
using Workout.Pages.ExerciseSelection;
using Workout.Pages.SelectedExercise;
using Workout.Pages.Workout;

public static class MauiProgram
{
    private static ExerciseCatalogService? exerciseCatalogService;
    private static WorkoutService? workoutService;
    
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseSharpnadoTabs(false)
            .UseCardsView()
            .ConfigureMauiHandlers(handlers =>
            {
                handlers.AddHandler<Shell, CustomShellRenderer>();
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        exerciseCatalogService = new ExerciseCatalogService();
        builder.Services.AddSingleton<IExerciseCatalogService>(exerciseCatalogService);

        workoutService = new WorkoutService();
        builder.Services.AddSingleton<IWorkoutService>(workoutService);
        
        builder.Services.AddTransient<ExerciseCatalogPageViewModel>();
        builder.Services.AddTransient<WorkoutPageViewModel>();
        builder.Services.AddTransient<ExerciseSelectionPageViewModel>();
        builder.Services.AddTransient<ExerciseExecutionView>();
        builder.Services.AddTransient<ExerciseExecutionViewModel>();
        builder.Services.AddTransient<ExerciseHistoryView>();
        builder.Services.AddTransient<ExerciseHistoryViewModel>();
        builder.Services.AddTransient<SelectedExercisePageViewModel>();

        builder.Services.AddTransientPopup<SetEditPopup, SetEditPopupViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        
        
        return builder.Build();
    }
}