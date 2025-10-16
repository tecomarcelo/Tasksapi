using FluentValidation;
using TasksAPI.Domain.Models;

namespace TasksAPI.Domain.Validations
{
    public class UserValidation : AbstractValidator<User>
    {
        public UserValidation()
        {
            RuleFor(user => user.Id)
                .NotEmpty().WithMessage("O ID do usuário é obrigatório.");

            RuleFor(user => user.Name)
                    .NotEmpty().WithMessage("O Nome do usuário é obrigatório")
                    .Length(6, 50).WithMessage("A Descrição da tarefa deve ter de 6 a 50 caracteres.");

            RuleFor(user => user.Password)
                    .NotEmpty().WithMessage("A senha do usuário é obrigatório")
                    .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$")
                    .WithMessage("Informe uma senha forte com pelo menos 8 caracteres, letras maiusculas/minuscular, número e caracter especial.");

            //RuleFor(user => user.PasswordConfirm)
            //        .NotEmpty().WithMessage("A confirmação de senha do usuário é obrigatório")
            //        .Equal(user => user.Password)
            //        .WithMessage("As senhas não conferem.");
        }        
    }
}
