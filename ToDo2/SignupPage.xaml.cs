using System;
using Microsoft.Maui.Controls;

namespace ToDo2;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        try
        {
            // Relative navigation works because LoginPage exists in Shell
            await Shell.Current.GoToAsync("//LoginPage");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Navigation Error", ex.Message, "OK");
        }
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        try
        {
            // After signup, navigate to the main app
            await Shell.Current.GoToAsync("//LoginPage"); 
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Navigation Error", ex.Message, "OK");
        }
    }
}