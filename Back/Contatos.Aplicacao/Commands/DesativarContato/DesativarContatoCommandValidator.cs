using FluentValidation;

namespace Clientes.Aplicacao.Commands.DesativarContato
{
    public class DesativarContatoCommandValidator : AbstractValidator<DesativarContatoCommand>
    {
        public DesativarContatoCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("O Id do contato é obrigatório");
        }
    }
}
