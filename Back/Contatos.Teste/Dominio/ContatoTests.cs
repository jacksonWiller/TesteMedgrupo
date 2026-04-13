using Clientes.Dominio.Entidades;
using Contatos.Dominio.ObjetosDeValor;

namespace Contatos.Teste.Dominio
{
    public class ContatoTests
    {
        [Fact]
        public void Contato_DeveCriarComSucesso_QuandoDadosValidos()
        {
            var nome = "João Silva";
            var dataNascimento = DateTime.Now.AddYears(-25);
            var sexo = Sexo.Masculino;

            var contato = new Contato(nome, dataNascimento, sexo);

            Assert.NotEqual(Guid.Empty, contato.Id);
            Assert.Equal(nome, contato.Nome);
            Assert.Equal(dataNascimento, contato.DataNascimento);
            Assert.True(contato.Ativo);
            Assert.False(contato.Removido);
        }

        [Fact]
        public void Idade_DeveCalcularCorretamente()
        {
            var dataNascimento = DateTime.Today.AddYears(-25);
            var contato = new Contato("João Silva", dataNascimento, Sexo.Masculino);

            Assert.Equal(25, contato.Idade);
        }

        [Fact]
        public void Idade_DeveConsiderarAniversarioNaoCompleto()
        {
            var dataNascimento = DateTime.Today.AddYears(-25).AddDays(1);
            var contato = new Contato("João Silva", dataNascimento, Sexo.Masculino);

            Assert.Equal(24, contato.Idade);
        }

        [Fact]
        public void AtualizarDados_DeveAlterarPropriedades()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            var novoNome = "João da Silva";
            var novaDataNascimento = DateTime.Now.AddYears(-26);
            var novoSexo = "M";

            contato.AtualizarDados(novoNome, novaDataNascimento, novoSexo);

            Assert.Equal(novoNome, contato.Nome);
            Assert.Equal(novaDataNascimento, contato.DataNascimento);
        }

        [Fact]
        public void Desativar_DeveAlterarAtivoParaFalse()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            contato.Desativar();

            Assert.False(contato.Ativo);
        }

        [Fact]
        public void Ativar_DeveAlterarAtivoParaTrue()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);
            contato.Desativar();

            contato.Ativar();

            Assert.True(contato.Ativo);
        }

        [Fact]
        public void Remover_DeveAlterarRemovidoParaTrue()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            contato.Remover();

            Assert.True(contato.Removido);
        }

        [Fact]
        public void Contato_DeveComecarAtivo()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            Assert.True(contato.Ativo);
        }

        [Fact]
        public void Contato_DeveComecarNaoRemovido()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            Assert.False(contato.Removido);
        }

        [Fact]
        public void AtualizarDados_DeveMudarSexoParaMasculino()
        {
            var contato = new Contato("Maria Silva", DateTime.Now.AddYears(-25), Sexo.Feminino);

            contato.AtualizarDados("Maria Silva", DateTime.Now.AddYears(-25), "Masculino");

            Assert.Equal(Sexo.Masculino, contato.Sexo);
        }

        [Fact]
        public void AtualizarDados_DeveMudarSexoParaFeminino()
        {
            var contato = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            contato.AtualizarDados("João Silva", DateTime.Now.AddYears(-25), "Feminino");

            Assert.Equal(Sexo.Feminino, contato.Sexo);
        }

        [Fact]
        public void AtualizarDados_DeveMudarSexoParaOutros()
        {
            var contato = new Contato("Alex Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            contato.AtualizarDados("Alex Silva", DateTime.Now.AddYears(-25), "Outros");

            Assert.Equal(Sexo.Outros, contato.Sexo);
        }
    }
}
