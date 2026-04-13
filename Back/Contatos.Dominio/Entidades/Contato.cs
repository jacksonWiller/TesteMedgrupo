using Contatos.Dominio.ObjetosDeValor;

namespace Clientes.Dominio.Entidades
{
    public class Contato
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public DateTime DataNascimento { get; private set; }
        public Sexo Sexo { get; private set; }
        public bool Ativo { get; private set; } = true;
        public bool Removido { get; private set; } = false;

        /// <summary>
        /// Idade calculada em tempo de execução
        /// </summary>
        public int Idade
        {
            get
            {
                var hoje = DateTime.Today;
                var idade = hoje.Year - DataNascimento.Year;
                if (DataNascimento.Date > hoje.AddYears(-idade))
                    idade--;
                return idade;
            }
        }

        protected Contato() { }

        public Contato(string nome, DateTime dataNascimento, Sexo sexo)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            DataNascimento = dataNascimento;
            Sexo = sexo;
            Ativo = true;
        }

        public void AtualizarDados(string nome, DateTime dataNascimento, string sexo)
        {
            Nome = nome;
            DataNascimento = dataNascimento;
            Sexo = Enum.Parse<Sexo>(sexo, true);
        }

        public void Desativar() => Ativo = false;

        public void Ativar() => Ativo = true;

        public void Remover() => Removido = true;
    }
}
