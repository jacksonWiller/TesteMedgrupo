using Ardalis.Result;
using Ardalis.Result.FluentValidation;
using Clientes.Dominio.Entidades;
using Clientes.Dominio.Interfaces;
using FluentValidation;
using MediatR;

namespace Clientes.Aplicacao.Commands.CreateContato
{
    public class CreateContatoCommandHandler : IRequestHandler<CreateContatoCommand, Result<CreateContatoResponse>>
    {
        private readonly IValidator<CreateContatoCommand> _validator;
        private readonly IContatoRepository _contatoRepository;

        public CreateContatoCommandHandler(
            IValidator<CreateContatoCommand> validator,
            IContatoRepository contatoRepository)
        {
            _validator = validator;
            _contatoRepository = contatoRepository;
        }

        public async Task<Result<CreateContatoResponse>> Handle(CreateContatoCommand command, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Invalid(validationResult.AsErrors());
            }

            var contato = new Contato(
                command.Nome,
                command.DataNascimento,
                command.Sexo);

            await _contatoRepository.AdicionarAsync(contato);

            var response = new CreateContatoResponse(contato.Id);
            return Result<CreateContatoResponse>.Success(response, "Contato criado com sucesso.");
        }
    }
}
