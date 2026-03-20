namespace ApiMusical.Models
{
    public class ChartResponse
    {
        public DeezerResponse<Cancion>? tracks { get; set; }
        public DeezerResponse<Artista>? artist { get; set; }
    }
}
