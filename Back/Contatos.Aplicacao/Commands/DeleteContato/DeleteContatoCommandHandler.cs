using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using Clientes.Dominio.Interfaces;
using FluentValidation;
using MediatR;

namespace Clientes.Aplicacao.Commands.DeleteContato
{
    public class DeleteContatoCommandHandler : IRequestHandler<DeleteContatoCommand, Result<DeleteContatoResponse>>
    {
        private readonly IValidator<DeleteContatoCommand> _validator;
        private readonly IContatoRepository _contatoRepository;

        public DeleteContatoCommandHandler(
            IValidator<DeleteContatoCommand> validator,
            IContatoRepository contatoRepository)
        {
            _validator = validator;
            _contatoRepository = contatoRepository;
        }

        public async Task<Result<DeleteContatoResponse>> Handle(DeleteContatoCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result<DeleteContatoResponse>.Invalid(validationResult.AsErrors());
            }

            var contato = await _contatoRepository.GetContatoByIdAsync(command.Id);
            if (contato == null)
            {
                return Result<DeleteContatoResponse>.NotFound("Contato não encontrado.");
            }

            contato.Remover();

            await _contatoRepository.AtualizarAsync(contato);

            var response = new DeleteContatoResponse(contato.Id);
            return Result<DeleteContatoResponse>.Success(response, "Contato excluído com sucesso.");
        }
    }
}
