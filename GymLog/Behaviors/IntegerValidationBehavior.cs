namespace GymLog.Behaviors;

public class IntegerValidationBehavior : Behavior<Entry>
{
    protected override void OnAttachedTo(Entry bindable)
    {
        bindable.TextChanged += OnTextChanged;
        base.OnAttachedTo(bindable);
    }

    protected override void OnDetachingFrom(Entry bindable)
    {
        bindable.TextChanged -= OnTextChanged;
        base.OnDetachingFrom(bindable);
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs args)
    {
        if (sender is not Entry entry) return;

        if (!args.NewTextValue.Contains('.') && !args.NewTextValue.Contains(',')) return;

        entry.Text = args.NewTextValue.Remove(args.NewTextValue.Length - 1);
    }
}