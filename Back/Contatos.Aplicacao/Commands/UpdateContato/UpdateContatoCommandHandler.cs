using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using Clientes.Dominio.Interfaces;
using FluentValidation;
using MediatR;

namespace Clientes.Aplicacao.Commands.UpdateContato
{
    public class UpdateContatoCommandHandler : IRequestHandler<UpdateContatoCommand, Result<UpdateContatoResponse>>
    {
        private readonly IValidator<UpdateContatoCommand> _validator;
        private readonly IContatoRepository _contatoRepository;

        public UpdateContatoCommandHandler(
            IValidator<UpdateContatoCommand> validator,
            IContatoRepository contatoRepository)
        {
            _validator = validator;
            _contatoRepository = contatoRepository;
        }

        public async Task<Result<UpdateContatoResponse>> Handle(UpdateContatoCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result<UpdateContatoResponse>.Invalid(validationResult.AsErrors());
            }

            var contato = await _contatoRepository.GetContatoByIdAsync(command.Id);
            if (contato == null || !contato.Ativo)
            {
                return Result<UpdateContatoResponse>.NotFound("Contato não encontrado ou está inativo.");
            }

            contato.AtualizarDados(
                command.Nome,
                command.DataNascimento,
                command.Sexo);

            await _contatoRepository.AtualizarAsync(contato);

            var response = new UpdateContatoResponse(contato.Id);
            return Result<UpdateContatoResponse>.Success(response, "Contato atualizado com sucesso.");
        }
    }
}
