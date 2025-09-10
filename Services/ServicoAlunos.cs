using APIMongoDB.Model; 
using MongoDB.Driver;
using APIMongoDB.DTO;

namespace APIMongoDB.Services
{
    // Classe responsável por gerenciar operações com alunos no banco de dados MongoDB
    public class ServicoAlunos
    {
        // Declaração de uma variável privada que representa a coleção de alunos no MongoDB
        private readonly IMongoCollection<Aluno> _colecaoAlunos;

        // Construtor da classe, recebe a coleção de alunos e inicializa a variável privada
        public ServicoAlunos(IMongoCollection<Aluno> colecaoAlunos)
        {
            _colecaoAlunos = colecaoAlunos;
        }

        // Método assíncrono para obter todos os alunos cadastrados
        public async Task<List<Aluno>> ObterTodosAsync() =>
            await _colecaoAlunos.Find(_ => true).ToListAsync(); // Busca todos os documentos na coleção

        // Método assíncrono para obter um aluno pelo seu Id
        public async Task<Aluno?> ObterPorIdAsync(string id) =>
            await _colecaoAlunos.Find(a => a.Id == id).FirstOrDefaultAsync(); // Busca o aluno com o Id informado

        // Método assíncrono para criar (inserir) um novo aluno na coleção
        public async Task<Aluno> CriarAsync(Aluno aluno)
        {
            await _colecaoAlunos.InsertOneAsync(aluno); // Insere o aluno no banco de dados
            return aluno; // Retorna o aluno inserido
        }

        // Método assíncrono para atualizar os dados de um aluno existente
        public async Task<bool> AtualizarAsync(string id, Aluno alunoAtualizado)
        {
            // Substitui o aluno com o Id informado pelos dados atualizados
            var resultado = await _colecaoAlunos.ReplaceOneAsync(a => a.Id == id, alunoAtualizado);
            return resultado.MatchedCount > 0; // Retorna true se algum documento foi encontrado e atualizado
        }

        // Método assíncrono para remover um aluno pelo Id
        public async Task<bool> RemoverAsync(string id)
        {
            // Remove o aluno com o Id informado da coleção
            var resultado = await _colecaoAlunos.DeleteOneAsync(a => a.Id == id);
            return resultado.DeletedCount > 0; // Retorna true se algum documento foi removido
        }

        // Método assíncrono para obter alunos paginados
        // Este método permite buscar apenas uma parte (página) dos alunos, ao invés de todos de uma vez.
        // Isso é útil para exibir listas grandes em partes menores, facilitando a navegação e economizando recursos.
        public async Task<List<Aluno>> ObterPaginadoAsync(int pageNumber, int pageSize)
        {
             return await _colecaoAlunos
                .Find(_ => true) //Busca todos os documentos na coleção de alunos.
                .Skip((pageNumber - 1) * pageSize) //Pula os registros das páginas anteriores.
                             // Por exemplo, se estiver na página 2 e cada página tem 10 alunos, irá pular os 10 primeiros.
                .Limit(pageSize) //Limita a quantidade de alunos retornados para o tamanho da página.
                .ToListAsync(); // Converte o resultado em uma lista de alunos de forma assíncrona.
        }

        // Método assíncrono para contar o número total de alunos na coleção
        // Este método retorna quantos alunos existem no banco de dados.
        // É importante para saber quantas páginas existem no total.
        public async Task<long> ContarAsync()
        {
            return await _colecaoAlunos.CountDocumentsAsync(_ => true);
        }
        public AlunoHateoasDto MontarAlunoComLinks(Aluno aluno, string urlBase) // Método para montar um DTO de aluno com links HATEOAS.
        {
            var dto = new AlunoHateoasDto // Cria uma instância do DTO que será retornado.
            {
                Id = aluno.Id, // Atribui o ID do aluno ao DTO.
                Nome = aluno.Nome, // Atribui o nome do aluno ao DTO.
                Idade = aluno.Idade, // Atribui a idade do aluno ao DTO.
                Curso = aluno.Curso, // Atribui o curso do aluno ao DTO.
                DataCadastro = aluno.DataCadastro, // Atribui a data de cadastro do aluno ao DTO.
                Links = new List<LinkDto> // Inicializa a lista de links HATEOAS.
                {
                    // Link para obter os detalhes do aluno (GET).
                    new LinkDto { Href = $"{urlBase}/alunos/{aluno.Id}", Rel = "self", Method = "GET" }, 
                    // Link para atualizar os dados do aluno (PUT).
                    new LinkDto { Href = $"{urlBase}/alunos/{aluno.Id}", Rel = "update", Method = "PUT" }, 
                    // Link para deletar o aluno (DELETE).
                    new LinkDto { Href = $"{urlBase}/alunos/{aluno.Id}", Rel = "delete", Method = "DELETE" } 
                }
            };
            return dto; // Retorna o DTO com os dados do aluno e os links HATEOAS.
        }
    }
}