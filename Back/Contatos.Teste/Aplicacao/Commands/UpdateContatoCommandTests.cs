using Clientes.Aplicacao.Commands.UpdateContato;
using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using Contatos.Dominio.ObjetosDeValor;
using FluentValidation.TestHelper;
using Moq;

namespace Contatos.Teste.Aplicacao.Commands
{
    public class UpdateContatoCommandTests
    {
        private readonly Mock<IContatoRepository> _contatoRepositoryMock;
        private readonly UpdateContatoCommandValidator _validator;
        private readonly UpdateContatoCommandHandler _handler;

        public UpdateContatoCommandTests()
        {
            _contatoRepositoryMock = new Mock<IContatoRepository>();
            _validator = new UpdateContatoCommandValidator();
            _handler = new UpdateContatoCommandHandler(
                _validator,
                _contatoRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoContatoExisteEDadosSaoValidos()
        {
            var contatoId = Guid.NewGuid();
            var contatoExistente = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            var command = new UpdateContatoCommand
            {
                Id = contatoId,
                Nome = "João da Silva Atualizado",
                DataNascimento = DateTime.Now.AddYears(-26),
                Sexo = "M"
            };

            _contatoRepositoryMock
                .Setup(x => x.GetContatoByIdAsync(contatoId))
                .ReturnsAsync(contatoExistente);

            _contatoRepositoryMock
                .Setup(x => x.AtualizarAsync(It.IsAny<Contato>()))
                .Returns(Task.CompletedTask);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            _contatoRepositoryMock.Verify(x => x.GetContatoByIdAsync(contatoId), Times.Once);
            _contatoRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Contato>()), Times.Once);
        }

        [Fact]
        public async Task Handle_DeveRetornarNotFound_QuandoContatoNaoExiste()
        {
            var contatoId = Guid.NewGuid();

            var command = new UpdateContatoCommand
            {
                Id = contatoId,
                Nome = "João da Silva",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = "M"
            };

            _contatoRepositoryMock
                .Setup(x => x.GetContatoByIdAsync(contatoId))
                .ReturnsAsync((Contato)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(Ardalis.Result.ResultStatus.NotFound, result.Status);
            _contatoRepositoryMock.Verify(x => x.AtualizarAsync(It.IsAny<Contato>()), Times.Never);
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoIdVazio()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.Empty,
                Nome = "João Silva",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = "M"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Id)
                .WithErrorMessage("O Id do contato é obrigatório");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoNomeVazio()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.NewGuid(),
                Nome = "",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = "M"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Nome)
                .WithErrorMessage("O nome do contato é obrigatório");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoSexoInvalido()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.NewGuid(),
                Nome = "João Silva",
                DataNascimento = DateTime.Now.AddYears(-25),
                Sexo = "X"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Sexo)
                .WithErrorMessage("O sexo deve ser 'M' (Masculino), 'F' (Feminino) ou 'O' (Outro)");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoIdadeMenorQue18Anos()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.NewGuid(),
                Nome = "João Silva",
                DataNascimento = DateTime.Today.AddYears(-17),
                Sexo = "M"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.DataNascimento)
                .WithErrorMessage("O contato deve ser maior de idade (18 anos ou mais)");
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoSexoMasculino()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.NewGuid(),
                Nome = "João Silva",
                DataNascimento = DateTime.Today.AddYears(-25),
                Sexo = "M"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveValidationErrorFor(c => c.Sexo);
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoSexoFeminino()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.NewGuid(),
                Nome = "Maria Silva",
                DataNascimento = DateTime.Today.AddYears(-25),
                Sexo = "F"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveValidationErrorFor(c => c.Sexo);
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoSexoOutro()
        {
            var command = new UpdateContatoCommand
            {
                Id = Guid.NewGuid(),
                Nome = "Alex Silva",
                DataNascimento = DateTime.Today.AddYears(-25),
                Sexo = "O"
            };

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveValidationErrorFor(c => c.Sexo);
        }
    }
}
