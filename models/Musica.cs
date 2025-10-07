using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using novo_spotify.models;
namespace novo_spotify.models
{
    public class Musica
    {
        public string Titulo { get; set; }
        public int Id { get; set; }

        public string Artista { get; set; }
        public string link { get; set; }
        public string Nome { get; set; }
        public IFormFile MusicaFormato { get; set; }
        public  IFormFile MusicaArquivo { get; set; }
        




    }
}