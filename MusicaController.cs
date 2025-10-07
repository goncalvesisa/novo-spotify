using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Api_Spotify_29_09_25.Context;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using novo_spotify.models;

namespace Api_Spotify_29_09_25.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MusicaController : ControllerBase
    {
        private readonly SpotifyDb Context;

        public MusicaController(SpotifyDb context)
        {
            Context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Musica>> GetAll()
        {
            return Context.Musicas.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Musica> Get(int id)
        {
            var musica = Context.Musicas.Find(id);
            if (musica == null)
                return NotFound();
            return musica;
        }

        [HttpPost]
        public ActionResult Create(Musica musica)
        {
            Context.Musicas.Add(musica);
            Context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = musica.Id }, musica);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Musica musica)
        {
            var musicaDb = Context.Musicas.Find(id);
            if (musicaDb == null)
                return NotFound();

            musicaDb.Titulo = musica.Titulo;
            musicaDb.Artista = musica.Artista;
            musicaDb.link = musica.link;

            Context.SaveChanges();
            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var musica = Context.Musicas.Find(id);
            if (musica == null)
                return NotFound();

            Context.Musicas.Remove(musica);
            Context.SaveChanges();
            return NoContent();
        }

        // Endpoint para upload de arquivo mp3
        [HttpPost("upload")]
        public async Task<IActionResult> UploadMusica([FromForm] Musica musicaFormato)
        {
            if (musicaFormato.MusicaArquivo == null || musicaFormato.MusicaArquivo.Length == 0)
                return BadRequest("Arquivo de música inválido.");

            var pastaDestino = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "musicas");

            if (!Directory.Exists(pastaDestino))
                Directory.CreateDirectory(pastaDestino);

            var nomeArquivo = Guid.NewGuid().ToString() + Path.GetExtension(musicaFormato.MusicaArquivo.FileName);
            var caminhoCompleto = Path.Combine(pastaDestino, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await musicaFormato.MusicaArquivo.CopyToAsync(stream);
            }

            var novaMusica = new Musica
            {
                Titulo = musicaFormato.Nome,
                Artista = musicaFormato.Artista,
                link = $"/musicas/{nomeArquivo}"  // Caminho relativo para acessar o arquivo no frontend
            };

            Context.Musicas.Add(novaMusica);
            Context.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = novaMusica.Id }, novaMusica);
        }
    }
}