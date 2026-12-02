using System.Net.Http;
using System.Diagnostics;
using AngleSharp;
using AngleSharp.Dom;

namespace Movie_Library
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnRecommendClicked(object sender, EventArgs e)
        {
            if (GenresMenu.SelectedItem == null)
            {
                await DisplayAlertAsync("Error", "Please select a genre!", "OK");
                return;
            }

            string genre = GenresMenu.SelectedItem.ToString();

            Movie movie = MovieDatabase.GetRandomMovie(genre);

            await Navigation.PushAsync(new AddPage(movie));
        }

    }

}
