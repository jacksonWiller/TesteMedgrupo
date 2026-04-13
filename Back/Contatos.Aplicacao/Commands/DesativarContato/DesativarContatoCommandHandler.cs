using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using Clientes.Dominio.Interfaces;
using FluentValidation;
using MediatR;

namespace Clientes.Aplicacao.Commands.DesativarContato
{
    public class DesativarContatoCommandHandler : IRequestHandler<DesativarContatoCommand, Result<DesativarContatoResponse>>
    {
        private readonly IValidator<DesativarContatoCommand> _validator;
        private readonly IContatoRepository _contatoRepository;

        public DesativarContatoCommandHandler(
            IValidator<DesativarContatoCommand> validator,
            IContatoRepository contatoRepository)
        {
            _validator = validator;
            _contatoRepository = contatoRepository;
        }

        public async Task<Result<DesativarContatoResponse>> Handle(DesativarContatoCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result<DesativarContatoResponse>.Invalid(validationResult.AsErrors());
            }

            var contato = await _contatoRepository.GetContatoByIdAsync(command.Id);
            if (contato == null)
            {
                return Result<DesativarContatoResponse>.NotFound("Contato não encontrado.");
            }

            contato.Desativar();

            await _contatoRepository.AtualizarAsync(contato);

            var response = new DesativarContatoResponse(contato.Id);
            return Result<DesativarContatoResponse>.Success(response, "Contato desativado com sucesso.");
        }
    }
}
