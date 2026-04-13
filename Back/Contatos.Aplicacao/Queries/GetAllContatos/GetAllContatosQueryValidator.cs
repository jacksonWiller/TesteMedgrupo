using Clientes.Aplicacao.Queries.GetAllContatos;
using FluentValidation;

namespace Contatos .Aplicacao.Queries.GetAllContatos
{
    public class GetAllContatosQueryValidator : AbstractValidator<GetAllContatosQuery>
    {
        public GetAllContatosQueryValidator()
        {
            RuleFor(q => q.PageNumber)
                .GreaterThan(0).WithMessage("O número da página deve ser maior que 0");

            RuleFor(q => q.PageSize)
                .GreaterThan(0).WithMessage("O tamanho da página deve ser maior que 0")
                .LessThanOrEqualTo(100).WithMessage("O tamanho da página não pode ser maior que 100");
        }
    }
}
