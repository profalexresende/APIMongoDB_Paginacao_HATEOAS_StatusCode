namespace APIMongoDB.DTO
{
    public class AlunoHateoasDto
    {
        public string? Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Curso { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public List<LinkDto> Links { get; set; } = new();
    }
}
