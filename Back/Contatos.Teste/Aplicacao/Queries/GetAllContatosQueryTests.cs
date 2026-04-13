using Clientes.Aplicacao.Queries.GetAllContatos;
using Clientes.Dominio.Dtos;
using Clientes.Dominio.Interfaces;
using Contatos.Aplicacao.Queries.GetAllContatos;
using FluentValidation.TestHelper;
using Moq;

namespace Contatos.Teste.Aplicacao.Queries
{
    public class GetAllContatosQueryTests
    {
        private readonly Mock<IContatoRepository> _contatoRepositoryMock;
        private readonly GetAllContatosQueryValidator _validator;
        private readonly GetAllContatosQueryHandler _handler;

        public GetAllContatosQueryTests()
        {
            _contatoRepositoryMock = new Mock<IContatoRepository>();
            _validator = new GetAllContatosQueryValidator();
            _handler = new GetAllContatosQueryHandler(
                _validator,
                _contatoRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoExistemContatos()
        {
            var contatos = new List<ContatoDto>
            {
                new ContatoDto
                {
                    Id = Guid.NewGuid(),
                    Nome = "João Silva",
                    DataNascimento = DateTime.Now.AddYears(-25),
                    Sexo = "Masculino",
                    Idade = 25,
                    Ativo = true
                },
                new ContatoDto
                {
                    Id = Guid.NewGuid(),
                    Nome = "Maria Silva",
                    DataNascimento = DateTime.Now.AddYears(-30),
                    Sexo = "Feminino",
                    Idade = 30,
                    Ativo = true
                }
            };

            var query = new GetAllContatosQuery
            {
                PageNumber = 1,
                PageSize = 10
            };

            _contatoRepositoryMock
                .Setup(x => x.GetAllContatosAsync(null, null, 1, 10))
                .ReturnsAsync((contatos, 2));

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(2, result.Value.Contatos.Count);
        }

        [Fact]
        public async Task Handle_DeveRetornarListaVazia_QuandoNaoExistemContatos()
        {
            var query = new GetAllContatosQuery
            {
                PageNumber = 1,
                PageSize = 10
            };

            _contatoRepositoryMock
                .Setup(x => x.GetAllContatosAsync(null, null, 1, 10))
                .ReturnsAsync((new List<ContatoDto>(), 0));

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Empty(result.Value.Contatos);
        }

        [Fact]
        public async Task Handle_DeveAplicarFiltro_QuandoFiltroInformado()
        {
            var contatos = new List<ContatoDto>
            {
                new ContatoDto
                {
                    Id = Guid.NewGuid(),
                    Nome = "João Silva",
                    DataNascimento = DateTime.Now.AddYears(-25),
                    Sexo = "Masculino",
                    Idade = 25,
                    Ativo = true
                }
            };

            var query = new GetAllContatosQuery
            {
                Filter = "João",
                PageNumber = 1,
                PageSize = 10
            };

            _contatoRepositoryMock
                .Setup(x => x.GetAllContatosAsync("João", null, 1, 10))
                .ReturnsAsync((contatos, 1));

            var result = await _handler.Handle(query, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Single(result.Value.Contatos);
            _contatoRepositoryMock.Verify(x => x.GetAllContatosAsync("João", null, 1, 10), Times.Once);
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoPageNumberMenorQue1()
        {
            var query = new GetAllContatosQuery
            {
                PageNumber = 0,
                PageSize = 10
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.PageNumber)
                .WithErrorMessage("O número da página deve ser maior que 0");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoPageSizeMenorQue1()
        {
            var query = new GetAllContatosQuery
            {
                PageNumber = 1,
                PageSize = 0
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.PageSize)
                .WithErrorMessage("O tamanho da página deve ser entre 1 e 100");
        }

        [Fact]
        public async Task Validacao_DeveFalhar_QuandoPageSizeMaiorQue100()
        {
            var query = new GetAllContatosQuery
            {
                PageNumber = 1,
                PageSize = 101
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldHaveValidationErrorFor(q => q.PageSize)
                .WithErrorMessage("O tamanho da página deve ser entre 1 e 100");
        }

        [Fact]
        public async Task Validacao_DevePassar_QuandoParametrosSaoValidos()
        {
            var query = new GetAllContatosQuery
            {
                PageNumber = 1,
                PageSize = 10
            };

            var result = await _validator.TestValidateAsync(query);

            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
