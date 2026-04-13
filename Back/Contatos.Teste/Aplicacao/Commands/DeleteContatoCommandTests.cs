using Clientes.Aplicacao.Commands.DeleteContato;
using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using Contatos.Dominio.ObjetosDeValor;
using FluentValidation.TestHelper;
using Moq;

namespace Contatos.Teste.Aplicacao.Commands
{
    public class DeleteContatoCommandTests
    {
        private readonly Mock<IContatoRepository> _contatoRepositoryMock;
        private readonly DeleteContatoCommandValidator _validator;
        private readonly DeleteContatoCommandHandler _handler;

        public DeleteContatoCommandTests()
        {
            _contatoRepositoryMock = new Mock<IContatoRepository>();
            _validator = new DeleteContatoCommandValidator();
            _handler = new DeleteContatoCommandHandler(
                _validator,
                _contatoRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoContatoExiste()
        {
            var contatoId = Guid.NewGuid();
            var contatoExistente = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            var command = new DeleteContatoCommand(contatoId);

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
            var command = new DeleteContatoCommand(contatoId);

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
            var command = new DeleteContatoCommand(Guid.Empty);

            var result = await _validator.TestValidateAsync(command);

            result.ShouldHaveValidationErrorFor(c => c.Id)
                .WithErrorMessage("O Id do contato é obrigatório");
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoIdValido()
        {
            var command = new DeleteContatoCommand(Guid.NewGuid());

            var result = await _validator.TestValidateAsync(command);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public async Task Handle_DeveChamarRemoverNoContato()
        {
            var contatoId = Guid.NewGuid();
            var contatoExistente = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);
            var command = new DeleteContatoCommand(contatoId);

            _contatoRepositoryMock
                .Setup(x => x.GetContatoByIdAsync(contatoId))
                .ReturnsAsync(contatoExistente);

            _contatoRepositoryMock
                .Setup(x => x.AtualizarAsync(It.Is<Contato>(c => c.Removido == true)))
                .Returns(Task.CompletedTask);

            await _handler.Handle(command, CancellationToken.None);

            _contatoRepositoryMock.Verify(x => x.AtualizarAsync(It.Is<Contato>(c => c.Removido == true)), Times.Once);
        }
    }
}
