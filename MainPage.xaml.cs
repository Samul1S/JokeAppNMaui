using LMA.ViewModels;
using LMA.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LMA;

public partial class MainPage : ContentPage
{
    private readonly JokeViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();

        var service = App.Current.Handler.MauiContext.Services.GetRequiredService<IJokeService>();

        _viewModel = new JokeViewModel(service);

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadJokeAsync();
    }
}
