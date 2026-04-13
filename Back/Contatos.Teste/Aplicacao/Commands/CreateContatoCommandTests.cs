using Clientes.Aplicacao.Commands.CreateContato;
using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using Contatos.Dominio.ObjetosDeValor;
using FluentValidation.TestHelper;
using Moq;

namespace Contatos.Teste.Aplicacao.Commands
{
    public class CreateContatoCommandTests
    {
        private readonly Mock<IContatoRepository> _contatoRepositoryMock;
        private readonly CreateContatoCommandValidator _validator;
        private readonly CreateContatoCommandHandler _handler;

        public CreateContatoCommandTests()
        {
            _contatoRepositoryMock = new Mock<IContatoRepository>();
            _validator = new CreateContatoCommandValidator();
            _handler = new CreateContatoCommandHandler(
                _validator,
                _contatoRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoCommandValido()
        {
            var command = new CreateContatoCommand
            {
                Nome = "João Silva",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = Sexo.Masculino
            };

            _contatoRepositoryMock
                .Setup(x => x.AdicionarAsync(It.IsAny<Contato>()))
                .Returns(Task.CompletedTask);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.NotEqual(Guid.Empty, result.Value.Id);
            _contatoRepositoryMock.Verify(x => x.AdicionarAsync(It.IsAny<Contato>()), Times.Once);
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoNomeVazio()
        {
            var command = new CreateContatoCommand
            {
                Nome = "",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Nome)
                .WithErrorMessage("O nome do contato é obrigatório");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoNomeMenorQue2Caracteres()
        {
            var command = new CreateContatoCommand
            {
                Nome = "A",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Nome)
                .WithErrorMessage("O nome deve ter entre 2 e 200 caracteres");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoNomeMaiorQue200Caracteres()
        {
            var command = new CreateContatoCommand
            {
                Nome = new string('A', 201),
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Nome)
                .WithErrorMessage("O nome deve ter entre 2 e 200 caracteres");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoDataNascimentoFutura()
        {
            var command = new CreateContatoCommand
            {
                Nome = "João Silva",
                DataNascimento = DateTime.Today.AddDays(1),
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.DataNascimento)
                .WithErrorMessage("A data de nascimento não pode ser maior que a data de hoje");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoIdadeIgualAZero()
        {
            var command = new CreateContatoCommand
            {
                Nome = "João Silva",
                DataNascimento = DateTime.Today,
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.DataNascimento)
                .WithErrorMessage("A idade não pode ser igual a 0");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoIdadeMenorQue18Anos()
        {
            var command = new CreateContatoCommand
            {
                Nome = "João Silva",
                DataNascimento = DateTime.Today.AddYears(-17),
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.DataNascimento)
                .WithErrorMessage("O contato deve ser maior de idade (18 anos ou mais)");
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoIdadeIgual18Anos()
        {
            var command = new CreateContatoCommand
            {
                Nome = "João Silva",
                DataNascimento = DateTime.Today.AddYears(-18),
                Sexo = Sexo.Masculino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveValidationErrorFor(c => c.DataNascimento);
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoTodosOsCamposSaoValidos()
        {
            var command = new CreateContatoCommand
            {
                Nome = "Maria Silva",
                DataNascimento = DateTime.Today.AddYears(-30),
                Sexo = Sexo.Feminino
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
