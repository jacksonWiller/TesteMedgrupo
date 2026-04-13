using FluentValidation;

namespace Clientes.Aplicacao.Queries.GetContatoById
{
    public class GetContatoByIdQueryValidator : AbstractValidator<GetContatoByIdQuery>
    {
        public GetContatoByIdQueryValidator()
        {
            RuleFor(q => q.Id)
                .NotEmpty().WithMessage("O Id do contato é obrigatório");
        }
    }
}
