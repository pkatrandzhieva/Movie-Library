using System;
using System.Collections.Generic;
using System.Text;

namespace Movie_Library
{
    public class Movie
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImgPath { get; set; }
        public string ReleaseDate { get; set; }
        public double Rating { get; set; }
        public string Genre { get; set; }
    }
}
