using FluentValidation.Results;
using TasksAPI.Domain.Validations;

namespace TasksAPI.Domain.Models
{
    public class User
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Password { get; set; }
        //public string? PasswordConfirm { get; set; }

        public List<Task>? Tasks { get; set; }

        //metodo para retornar as validations do "fluentValidation"
        public ValidationResult? validate
            => new UserValidation().Validate(this);
    }
}
