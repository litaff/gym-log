namespace GymLog;

using Android.Graphics;
using Google.Android.Material.Tabs;
using Microsoft.Maui.Controls.Platform.Compatibility;

public class CustomTabLayoutTracker(IShellContext shellContext) : ShellTabLayoutAppearanceTracker(shellContext)
{
    public override void SetAppearance(TabLayout tabLayout, ShellAppearance appearance)
    {
        base.SetAppearance(tabLayout, appearance);

        tabLayout.TabMode = TabLayout.ModeFixed;
        tabLayout.TabGravity = TabLayout.GravityFill;
        tabLayout.SetBackgroundColor(Color.ParseColor("#2c2c2c"));
    }
}