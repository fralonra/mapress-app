using Avalonia.Controls;
using Avalonia.Input;

public class SpaceIgnoreListBoxItem : ListBoxItem
{
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key.Equals(Key.Space))
        {
            return;
        }

        base.OnKeyDown(e);
    }
}