namespace Clientes.Aplicacao.Queries.GetContatoById
{
    public class GetContatoByIdQueryResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Sexo { get; set; }
        public int Idade { get; set; }
        public bool Ativo { get; set; }

        public GetContatoByIdQueryResponse(Guid id, string nome, DateTime dataNascimento, string sexo, int idade, bool ativo)
        {
            Id = id;
            Nome = nome;
            DataNascimento = dataNascimento;
            Sexo = sexo;
            Idade = idade;
            Ativo = ativo;
        }
    }
}
