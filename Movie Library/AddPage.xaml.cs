using System.ComponentModel;

namespace Movie_Library;

public partial class AddPage : ContentPage
{
	private Movie movie;
	public AddPage(Movie movie)
	{
		InitializeComponent();

		this.movie = movie;

		Title.Text = movie.Title;
		Rating.Text = $"Rating: {movie.Rating}/10";
        Desc.Text = movie.Description;
        ReleaseDate.Text = movie.ReleaseDate;
		Poster.Source = movie.ImgPath;
    }
    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    private async void OnNewRecommendClicked(object sender, EventArgs e)
    {
		Movie newMovie = MovieDatabase.GetRandomMovie(movie.Genre);

        await Navigation.PushAsync(new AddPage(newMovie));
    }

}