using System;
using System.Collections.Generic;
using System.Text;

namespace Movie_Library
{
    internal class MovieDatabase
    {
        public static Movie GetRandomMovie(string genre)
        {
            List<Movie> genreMovies = Movies
                .Where(mov => mov.Genre == genre)
                .ToList();

            Random random = new Random();

            return genreMovies[random.Next(genreMovies.Count)];
        }
        public static List<Movie> Movies = new List<Movie>()
        {
            new Movie()
            {
                ID = 1,
                Title = "John Wick",
                Description = "John Wick is a former hitman grieving the loss of his true love. When his home is broken into, robbed, and his dog killed, he is forced to return to action to exact revenge.",
                ImgPath = "john_wick.jpg",
                ReleaseDate = "2014",
                Rating = 7.5,
                Genre = "Action"
            },

            new Movie()
            {
                ID = 2,
                Title = "The Matrix",
                Description = "A computer hacker discovers that his life is nothing more than an elaborate simulation run by an evil AI.",
                ImgPath = "the_matrix.jpg",
                ReleaseDate = "1999",
                Rating = 8.7,
                Genre = "Action"
            },

            new Movie()
            {
                ID = 3,
                Title = "Die Hard",
                Description = "A New York City cop tries to save his wife and several others taken hostage by terrorists during a Christmas party in a Los Angeles skyscraper.",
                ImgPath = "die_hard.jpg",
                ReleaseDate = "1988",
                Rating = 8.2,
                Genre = "Action"
            },

            new Movie()
            {
                ID = 4,
                Title = "Mortal Kombat II",
                Description = "The fan favorite champions -- now joined by Johnny Cage himself -- are pitted against one another in the ultimate battle to defeat the dark rule of Shao Kahn that threatens the very existence of the Earthrealm and its defenders.",
                ImgPath = "mortal_kombat_ii.jpg",
                ReleaseDate = "2026",
                Rating = 6.3,
                Genre = "Action"
            },

            new Movie()
            {
                ID = 5,
                Title = "Jumanji: Welcome to the Jungle",
                Description = "Four teenagers are sucked into a magical video game, and the only way they can escape is to work together to finish the game.",
                ImgPath = "jumanji.jpg",
                ReleaseDate = "2017",
                Rating = 6.9,
                Genre = "Action"
            },

            new Movie()
            {
                ID = 6,
                Title = "Home alone",
                Description = "An eight-year-old troublemaker, mistakenly left home alone, must defend his home against a pair of burglars on Christmas Eve.",
                ImgPath = "home_alone.jpg",
                ReleaseDate = "1990",
                Rating = 7.8,
                Genre = "Comedy"
            },

            new Movie()
            {
                ID = 7,
                Title = "The Hangover",
                Description = "Three buddies wake up from a bachelor party in Las Vegas with no memory of the previous night and the bachelor missing. They must make their way around the city in order to find their friend in time for his wedding.",
                ImgPath = "the_hangover.jpg",
                ReleaseDate = "2009",
                Rating = 7.7,
                Genre = "Comedy"
            },

            new Movie()
            {
                ID = 8,
                Title = "Tag",
                Description = "A small group of former classmates organize an elaborate, annual game of tag that requires some to travel all over the country.",
                ImgPath = "tag.jpg",
                ReleaseDate = "2018",
                Rating = 6.5,
                Genre = "Comedy"
            },

            new Movie()
            {
                ID = 9,
                Title = "Horrible Bosses",
                Description = "Three friends conspire to murder their awful bosses when they realize they are standing in the way of their happiness.",
                ImgPath = "horrible_bosses.jpg",
                ReleaseDate = "2011",
                Rating = 6.9,
                Genre = "Comedy"
            },

            new Movie()
            {
                ID = 10,
                Title = "Rush Hour",
                Description = "A loyal and dedicated Hong Kong Inspector teams up with a reckless and loudmouthed L.A.P.D. detective to rescue the Chinese Consul's kidnapped daughter, while trying to arrest a dangerous crime lord along the way.",
                ImgPath = "rush_hour.jpg",
                ReleaseDate = "1998",
                Rating = 7.1,
                Genre = "Comedy"
            },

            new Movie()
            {
                ID = 11,
                Title = "Parasite",
                Description = "Greed and class discrimination threaten the newly formed symbiotic relationship between the wealthy Park family and the destitute Kim clan.",
                ImgPath = "parasite.jpg",
                ReleaseDate = "2019",
                Rating = 8.5,
                Genre = "Drama"
            },

            new Movie()
            {
                ID = 12,
                Title = "Whiplash",
                Description = "A promising young drummer enrolls at a cut-throat music conservatory where his dreams of greatness are mentored by an instructor who will stop at nothing to realize a student's potential.",
                ImgPath = "whiplash.jpg",
                ReleaseDate = "2014",
                Rating = 8.5,
                Genre = "Drama"
            },

            new Movie()
            {
                ID = 13,
                Title = "Nuremberg",
                Description = "A WWII psychiatrist evaluates Nazi leaders before the Nuremberg trials, growing increasingly obsessed with understanding evil as he forms a disturbing bond with Hermann Göring.",
                ImgPath = "nuremberg.jpg",
                ReleaseDate = "2025",
                Rating = 7.3,
                Genre = "Drama"
            },

            new Movie()
            {
                ID = 14,
                Title = "The Green Mile",
                Description = "A death row guard learns that a gentle giant in his charge possesses a mysterious gift.",
                ImgPath = "the_green_mile.jpg",
                ReleaseDate = "1999",
                Rating = 8.6,
                Genre = "Drama"
            },

            new Movie()
            {
                ID = 15,
                Title = "Joker",
                Description = "Arthur Fleck, a party clown and a failed stand-up comedian, leads an impoverished life with his ailing mother. However, when society shuns him and brands him as a freak, he decides to embrace the life of chaos in Gotham City.",
                ImgPath = "joker.jpeg",
                ReleaseDate = "2019",
                Rating = 8.3,
                Genre = "Drama"
            },

            new Movie()
            {
                ID = 16,
                Title = "Obsession",
                Description = "After breaking the mysterious One Wish Willow to win his crush's heart, a hopeless romantic finds himself getting exactly what he asked for but soon discovers that some desires come at a dark, sinister price.",
                ImgPath = "obsession.jpg",
                ReleaseDate = "2025",
                Rating = 8.3,
                Genre = "Horror"
            },

            new Movie()
            {
                ID = 17,
                Title = "Sinners",
                Description = "Trying to leave their troubled lives behind, twin brothers return to their hometown to start again, only to discover that an even greater evil is waiting to welcome them back.",
                ImgPath = "sinners.jpg",
                ReleaseDate = "2025",
                Rating = 7.5,
                Genre = "Horror"
            },

            new Movie()
            {
                ID = 18,
                Title = "Get Out",
                Description = "A young African-American visits his white girlfriend's parents for the weekend, where his simmering uneasiness about their reception of him eventually reaches a boiling point.",
                ImgPath = "get_out.jpg",
                ReleaseDate = "2017",
                Rating = 7.8,
                Genre = "Horror"
            },

            new Movie()
            {
                ID = 19,
                Title = "Pearl",
                Description = "In 1918, a young woman on the brink of madness pursues stardom in a desperate attempt to escape the drudgery, isolation, and lovelessness of life on her parents' farm.",
                ImgPath = "pearl.jpg",
                ReleaseDate = "2022",
                Rating = 7.0,
                Genre = "Horror"
            },

            new Movie()
            {
                ID = 20,
                Title = "Hereditary",
                Description = "A grieving family is haunted by tragic and disturbing occurrences.",
                ImgPath = "hereditary.jpg",
                ReleaseDate = "2018",
                Rating = 7.3,
                Genre = "Horror"
            },

            new Movie()
            {
                ID = 21,
                Title = "Anora",
                Description = "A young stripper from Brooklyn impulsively marries the son of Russian oligarchs, but her fairy tale is threatened when his parents set out for New York to get the marriage annulled.",
                ImgPath = "anora.jpg",
                ReleaseDate = "2024",
                Rating = 7.4,
                Genre = "Romance"
            },

            new Movie()
            {
                ID = 22,
                Title = "10 Things I Hate About You",
                Description = "A high-school boy, Cameron, cannot date Bianca until her anti-social older sister, Kat, has a boyfriend. So, Cameron pays a mysterious boy, Patrick, to charm Kat.",
                ImgPath = "ten_things.jpg",
                ReleaseDate = "1999",
                Rating = 7.4,
                Genre = "Romance"
            },

            new Movie()
            {
                ID = 23,
                Title = "La La Land",
                Description = "When Sebastian, a pianist, and Mia, an actress, follow their passion and achieve success in their respective fields, they find themselves torn between their love for each other and their careers.",
                ImgPath = "lalaland.jpeg",
                ReleaseDate = "2016",
                Rating = 8.0,
                Genre = "Romance"
            },

            new Movie()
            {
                ID = 24,
                Title = "How to Lose a Guy in 10 Days",
                Description = "An advertising executive and ladies' man, to win a big campaign, bets that he can make a woman fall in love with him in 10 days.",
                ImgPath = "loseaguy.jpg",
                ReleaseDate = "2003",
                Rating = 6.6,
                Genre = "Romance"
            },

            new Movie()
            {
                ID = 25,
                Title = "Crazy Rich Asians",
                Description = "This contemporary romantic comedy based on a global bestseller follows native New Yorker Rachel Chu to Singapore to meet her boyfriend's family.",
                ImgPath = "crazy_rich.jpg",
                ReleaseDate = "2018",
                Rating = 6.9,
                Genre = "Romance"
            },

            new Movie()
            {
                ID = 26,
                Title = "Dune: Part One",
                Description = "Paul Atreides arrives on Arrakis after his father accepts the stewardship of the dangerous planet. However, chaos ensues after a betrayal as forces clash to control melange, a precious resource.",
                ImgPath = "dune.jpg",
                ReleaseDate = "2021",
                Rating = 8.0,
                Genre = "Sci-Fi"
            },

            new Movie()
            {
                ID = 27,
                Title = "The Hunger Games: Mockingjay - Part 1",
                Description = "Katniss Everdeen is in District 13 after she shatters the games forever. Under the leadership of President Coin and the advice of her trusted friends, Katniss spreads her wings as she fights to save Peeta and a nation moved by her courage.",
                ImgPath = "hunger_games.jpg",
                ReleaseDate = "2014",
                Rating = 6.6,
                Genre = "Sci-Fi"
            },

            new Movie()
            {
                ID = 28,
                Title = "Avatar",
                Description = "A paraplegic Marine dispatched to the moon Pandora on a unique mission becomes torn between following his orders and protecting the world he feels is his home.",
                ImgPath = "avatar.jpg",
                ReleaseDate = "2009",
                Rating = 7.9,
                Genre = "Sci-Fi"
            },

            new Movie()
            {
                ID = 29,
                Title = "Star Wars: Episode IV - A New Hope",
                Description = "A farmboy joins forces with various allies to save their galaxy from the evil Empire's planet-destroying battle station, while also rescuing the princess leading the rebellion against them.",
                ImgPath = "star_wars.jpg",
                ReleaseDate = "1977",
                Rating = 8.6,
                Genre = "Sci-Fi"
            },

            new Movie()
            {
                ID = 30,
                Title = "Blade Runner",
                Description = "A blade runner must pursue and terminate four replicants who stole a ship in space and have returned to Earth to find their creator.",
                ImgPath = "blade_runner.jpg",
                ReleaseDate = "1982",
                Rating = 8.1,
                Genre = "Sci-Fi"
            }
        };
    }
}
