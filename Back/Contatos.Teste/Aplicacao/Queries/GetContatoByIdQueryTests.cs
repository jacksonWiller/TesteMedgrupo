using Clientes.Aplicacao.Queries.GetContatoById;
using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using Contatos.Dominio.ObjetosDeValor;
using FluentValidation.TestHelper;
using Moq;

namespace Contatos.Teste.Aplicacao.Queries
{
    public class GetContatoByIdQueryTests
    {
        private readonly Mock<IContatoRepository> _contatoRepositoryMock;
        private readonly GetContatoByIdQueryValidator _validator;
        private readonly GetContatoByIdQueryHandler _handler;

        public GetContatoByIdQueryTests()
        {
            _contatoRepositoryMock = new Mock<IContatoRepository>();
            _validator = new GetContatoByIdQueryValidator();
            _handler = new GetContatoByIdQueryHandler(
                _validator,
                _contatoRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoContatoExisteEAtivo()
        {
            var contatoId = Guid.NewGuid();
            var contatoExistente = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);

            var query = new GetContatoByIdQuery(contatoId);

            _contatoRepositoryMock
                .Setup(x => x.GetContatoByIdAsync(contatoId))
                .ReturnsAsync(contatoExistente);

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(contatoExistente.Id, result.Value.Id);
            Assert.Equal(contatoExistente.Nome, result.Value.Nome);
        }

        [Fact]
        public async Task Handle_DeveRetornarNotFound_QuandoContatoNaoExiste()
        {
            var contatoId = Guid.NewGuid();
            var query = new GetContatoByIdQuery(contatoId);

            _contatoRepositoryMock
                .Setup(x => x.GetContatoByIdAsync(contatoId))
                .ReturnsAsync((Contato)null);

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(Ardalis.Result.ResultStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task Handle_DeveRetornarNotFound_QuandoContatoEstaInativo()
        {
            var contatoId = Guid.NewGuid();
            var contatoInativo = new Contato("João Silva", DateTime.Now.AddYears(-25), Sexo.Masculino);
            contatoInativo.Desativar();

            var query = new GetContatoByIdQuery(contatoId);

            _contatoRepositoryMock
                .Setup(x => x.GetContatoByIdAsync(contatoId))
                .ReturnsAsync(contatoInativo);

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal(Ardalis.Result.ResultStatus.NotFound, result.Status);
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoIdVazio()
        {
            var query = new GetContatoByIdQuery(Guid.Empty);

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.Id)
                .WithErrorMessage("O Id do contato é obrigatório");
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoIdValido()
        {
            var query = new GetContatoByIdQuery(Guid.NewGuid());

            var result = await _validator.TestValidateAsync(query);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
