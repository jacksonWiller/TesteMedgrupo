using FluentValidation;

namespace Clientes.Aplicacao.Commands.UpdateContato
{
    public class UpdateContatoCommandValidator : AbstractValidator<UpdateContatoCommand>
    {
        public UpdateContatoCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotEmpty().WithMessage("O Id do contato é obrigatório");

            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O nome do contato é obrigatório")
                .Length(2, 200).WithMessage("O nome deve ter entre 2 e 200 caracteres");

            RuleFor(c => c.DataNascimento)
                .NotEmpty().WithMessage("A data de nascimento é obrigatória")
                .Must(dataNascimento => dataNascimento <= DateTime.Today)
                .WithMessage("A data de nascimento não pode ser maior que a data de hoje")
                .Must(dataNascimento => CalcularIdade(dataNascimento) > 0)
                .WithMessage("A idade não pode ser igual a 0")
                .Must(dataNascimento => CalcularIdade(dataNascimento) >= 18)
                .WithMessage("O contato deve ser maior de idade (18 anos ou mais)");

            RuleFor(c => c.Sexo)
                .NotEmpty().WithMessage("O sexo é obrigatório")
                .Must(sexo => sexo == "M" || sexo == "F" || sexo == "O")
                .WithMessage("O sexo deve ser 'M' (Masculino), 'F' (Feminino) ou 'O' (Outro)");
        }

        private static int CalcularIdade(DateTime dataNascimento)
        {
            var hoje = DateTime.Today;
            var idade = hoje.Year - dataNascimento.Year;
            if (dataNascimento.Date > hoje.AddYears(-idade))
                idade--;
            return idade;
        }
    }
}
