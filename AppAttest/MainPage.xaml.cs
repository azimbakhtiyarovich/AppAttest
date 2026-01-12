namespace AppAttest;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnButton1Clicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            Button1Btn.Text = $"Clicked {count} time";
        else
            Button1Btn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(Button1Btn.Text);
    }
    private void OnButton2Clicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            Button2Btn.Text = $"Clicked {count} time";
        else
            Button2Btn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(Button2Btn.Text);
    }
}