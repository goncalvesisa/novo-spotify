using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using novo_spotify.models;

namespace Api_Spotify_29_09_25.Context
{
    public class SpotifyDb : DbContext
    {
        public SpotifyDb(DbContextOptions<SpotifyDb> options)
        : base(options) { }

        public DbSet<Musica> Musicas { get; set; }
    }
}