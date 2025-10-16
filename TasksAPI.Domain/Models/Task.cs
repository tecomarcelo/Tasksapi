using FluentValidation.Results;
using TasksAPI.Domain.Validations;

namespace TasksAPI.Domain.Models
{
    public class Task
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? Date { get; set; }
        public TimeSpan? Time { get; set; }
        public Guid? UserId { get; set; }

        public User? User { get; set; }

        //metodo para retornar as validations do "fluentValidation"
        public ValidationResult? validate
            => new TaskValidation().Validate(this);
    }
}
