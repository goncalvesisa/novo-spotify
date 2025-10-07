// script.js

// 1. Defina a URL base da sua API ASP.NET Core. 
// Verifique se a porta 5195 está correta (é a porta que aparece quando você inicia a API).
const API_BASE_URL = "http://localhost:5195";
const API_MUSICA_ENDPOINT = `${API_BASE_URL}/Musica`;

// Variável para facilitar o uso nos métodos GET, POST, etc.
const API_URL = API_MUSICA_ENDPOINT;

// Função para carregar e mostrar músicas
async function carregarMusicas() {
  try {
    const resposta = await fetch(API_URL);

    if (!resposta.ok) {
      throw new Error(`Erro HTTP: ${resposta.status}`);
    }

    const musicas = await resposta.json();

    const container = document.getElementById("musicas");
    container.innerHTML = ""; // Limpa a mensagem "Carregando músicas..."

    if (musicas.length === 0) {
      container.innerHTML = "<p>Nenhuma música encontrada.</p>";
      return;
    }

    musicas.forEach(musica => {
      // **A CORREÇÃO PRINCIPAL ESTÁ AQUI:**
      // Constrói o caminho completo usando a base da API + o link relativo (/musicas/...)
      const caminhoMusica = `${API_BASE_URL}${musica.link}`;

      const div = document.createElement("div");
      div.className = "musica";
      div.innerHTML = `
                <h2>${musica.titulo}</h2>
                <p>${musica.artista}</p>
                <audio controls src="${caminhoMusica}"></audio>
            `;
      container.appendChild(div);
    });

  } catch (erro) {
    console.error("Erro ao carregar músicas:", erro);
    const container = document.getElementById("musicas");
    container.innerHTML = "<p>Erro ao carregar músicas. Verifique se a API está funcionando.</p>";
  }
}

// Função para enviar o formulário de upload da música
const formUpload = document.getElementById("formUpload");

formUpload.addEventListener("submit", async (e) => {
  e.preventDefault();

  const formData = new FormData(formUpload);

  try {
    // Envia para o endpoint de upload da API
    const resposta = await fetch(`${API_URL}/upload`, {
      method: "POST",
      body: formData,
    });

    if (!resposta.ok) {
      const erro = await resposta.text();
      throw new Error(`Erro ao enviar música: ${erro}`);
    }

    const musicaEnviada = await resposta.json();

    alert(`Música "${musicaEnviada.titulo}" enviada com sucesso!`);

    // Recarrega a lista de músicas para mostrar a nova
    carregarMusicas();

    // Limpa o formulário depois do envio
    formUpload.reset();

  } catch (erro) {
    console.error(erro);
    alert("Falha ao enviar música. Veja o console para detalhes.");
  }
});

// Chama a função para carregar músicas ao carregar a página
carregarMusicas();