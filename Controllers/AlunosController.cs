using Microsoft.AspNetCore.Mvc;
using APIMongoDB.Services;     
using APIMongoDB.Model;

namespace APIMongoDB.Controllers
{
    [ApiController] // Indica que esta classe é um controller de API, habilitando validações automáticas.
    [Route("api/[controller]")] // Define a rota base para este controller: "api/alunos".
    public class AlunosController : Controller // Declara a classe do controller, herdando de Controller.
    {
        private readonly ServicoAlunos _servico; // Declara uma variável para acessar o serviço de alunos.

        // Construtor do controller, recebe o serviço de alunos via injeção de dependência.
        public AlunosController(ServicoAlunos servico)
        {
            _servico = servico; // Inicializa a variável privada com o serviço recebido.
        }

        // Método para obter todos os alunos cadastrados, aceitando a paginação.
        [HttpGet] // Indica que responde a requisições HTTP GET na rota base.
        public async Task<ActionResult<List<Aluno>>> ObterTodos(
            [FromQuery] int pageNumber = 1, // Recebe o número da página pela URL (ex: ?pageNumber=2). Valor padrão: 1.
            [FromQuery] int pageSize = 10)   // Recebe o tamanho da página pela URL (ex: ?pageSize=5). Valor padrão: 10.
        {
            // Chama o serviço para buscar apenas os alunos da página solicitada, com a quantidade definida.
            var alunos = await _servico.ObterPaginadoAsync(pageNumber, pageSize);

            // Chama o serviço para contar o total de alunos cadastrados no banco.
            var total = await _servico.ContarAsync();

            // Adiciona no cabeçalho da resposta HTTP o total de alunos encontrados.
            // Isso ajuda o cliente a saber quantos registros existem no total, útil para montar a navegação de páginas.
            Response.Headers.Add("X-Total-Count", total.ToString());

            // Retorna a lista de alunos da página solicitada.
            return alunos;
        }

        // Método para obter um aluno pelo ID.
        [HttpGet("{id:length(24)}", Name = "ObterAluno")] // Responde a GET em "api/alunos/{id}" onde id tem 24 caracteres.
                                                          // O parâmetro "id" deve ter exatamente 24 caracteres
                                                          // (como um ObjectId do MongoDB).
                                                          // O nome da rota é "ObterAluno", usado para referência em
                                                          // outros métodos (ex.: CreatedAtRoute).

        public async Task<ActionResult<Aluno>> ObterPorId(string id) // Define um método assíncrono que retorna um aluno
                                                                     // com base no ID fornecido.
        {
            var aluno = await _servico.ObterPorIdAsync(id); // Chama o serviço para buscar o aluno no banco de dados pelo ID.
            if (aluno == null) return NotFound(); // Se o aluno não for encontrado, retorna um status HTTP 404 (Not Found).

            var urlBase = $"{Request.Scheme}://{Request.Host}/api"; // Monta a URL base da API, incluindo o esquema (http/https) e o host.
            var alunoHateoas = _servico.MontarAlunoComLinks(aluno, urlBase); // Adiciona os links HATEOAS ao aluno retornado.

            return Ok(alunoHateoas); // Retorna o aluno com os links HATEOAS no corpo da resposta e um status HTTP 200 (OK).
        }

        // Método para criar um novo aluno.
        [HttpPost] // Responde a requisições HTTP POST na rota base.
        public async Task<ActionResult<Aluno>> Criar(Aluno aluno) // Método assíncrono para criar um novo aluno.
        {
            if (!ModelState.IsValid)                // Verifica se o modelo recebido é válido (validação automática do ASP.NET).
                return BadRequest(ModelState);      // Se houver erro de validação, retorna HTTP 400 (Bad Request) com os detalhes.

            await _servico.CriarAsync(aluno);       // Chama o serviço para inserir o novo aluno no banco de dados.

            // Retorna HTTP 201 (Created), informando a rota para obter o aluno criado e o próprio objeto no corpo da resposta.
            return CreatedAtRoute("ObterAluno", new { id = aluno.Id }, aluno);
        }

        // Método para atualizar os dados de um aluno existente.
        [HttpPut("{id:length(24)}")] // Responde a PUT em "api/alunos/{id}".
        public async Task<IActionResult> Atualizar(string id, Aluno alunoAtualizado)
        {
            var alunoExistente = await _servico.ObterPorIdAsync(id); // Busca o aluno pelo ID.
            if (alunoExistente is null) return NotFound(); // Se não encontrar, retorna 404.

            alunoAtualizado.Id = alunoExistente.Id; // Garante que o ID não será alterado.
            var atualizado = await _servico.AtualizarAsync(id, alunoAtualizado); // Atualiza os dados do aluno.

            return atualizado ? NoContent() : NotFound(); // Se atualizar, retorna 204 (sem conteúdo). Se não, retorna 404.
        }

        // Método para remover um aluno pelo ID.
        [HttpDelete("{id:length(24)}")] // Responde a DELETE em "api/alunos/{id}".
        public async Task<IActionResult> Remover(string id)
        {
            var alunoExistente = await _servico.ObterPorIdAsync(id); // Busca o aluno pelo ID.
            if (alunoExistente is null) return NotFound(); // Se não encontrar, retorna 404.

            var removido = await _servico.RemoverAsync(id); // Remove o aluno do banco de dados.
            return removido ? NoContent() : NotFound(); // Se remover, retorna 204 (sucesso, sem corpo de resposta). Se não, retorna 404.
        }
    }
}
