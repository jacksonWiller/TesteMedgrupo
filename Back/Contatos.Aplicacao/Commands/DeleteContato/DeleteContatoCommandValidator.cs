using FluentValidation;

namespace Clientes.Aplicacao.Commands.DeleteContato
{
    public class DeleteContatoCommandValidator : AbstractValidator<DeleteContatoCommand>
    {
        public DeleteContatoCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("O Id do contato é obrigatório");
        }
    }
}
