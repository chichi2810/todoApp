using System;
using Microsoft.Maui.Controls;

namespace ToDo2;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        try
        {
            // Navigate to SignupPage using absolute routing
            await Shell.Current.GoToAsync("//SignupPage");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Navigation Error", ex.Message, "OK");
        }
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        try
        {
            await Shell.Current.GoToAsync("//MainTabs");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Navigation Error", ex.Message, "OK");
        }
    }
}