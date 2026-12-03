using System.Windows;

namespace AboutThisHack.Windows;

public partial class EditIdentityWindow : Window
{
    public EditIdentityWindow()
    {
        InitializeComponent();
        ModelNameBox.Text = MacOSIdentity.ModelName;
        ModelIdBox.Text = MacOSIdentity.ModelIdentifier;
        SerialBox.Text = MacOSIdentity.SerialOverride;
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        MacOSIdentity.SetIdentity(ModelNameBox.Text, ModelIdBox.Text, SerialBox.Text);
        Close();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        MacOSIdentity.SetIdentity("Mac Pro (2026)", "MacPro8,1", "");
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
}
