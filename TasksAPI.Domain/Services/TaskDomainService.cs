using FluentValidation;
using TasksAPI.Domain.Exceptions;
using TasksAPI.Domain.Ports.Data.Repositories;
using TasksAPI.Domain.Ports.Messages.Producers;
using TasksAPI.Domain.Services.Interfaces;
using Task = TasksAPI.Domain.Models.Task;

namespace TasksAPI.Domain.Services
{
    public class TaskDomainService : ITaskDomainService
    {
        private readonly ITaskRepository? _taskRepository;
        private readonly ITaskMessageProducer? _taskMessageProduce;

        public TaskDomainService(ITaskRepository? taskRepository, ITaskMessageProducer? taskMessageProduce)
        {
            _taskRepository = taskRepository;
            _taskMessageProduce = taskMessageProduce;
        }

        public void Create(Task task)
        {
            var result = task.validate;
            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            _taskRepository?.Add(task);
            _taskMessageProduce?.CreateLog(task, OperationType.Create);
        }

        public void Update(Task task)
        {
            var result = task.validate;
            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            if (GetById(task.Id.Value, task.UserId.Value) == null)
                throw new TaskNotFoundException();

            _taskRepository?.Update(task);
            _taskMessageProduce?.CreateLog(task, OperationType.Update);
        }

        public void Delete(Guid id, Guid userId)
        {
            var task = GetById(id, userId);

            if (task == null)
                throw new TaskNotFoundException();

            _taskRepository?.Delete(task);
            _taskMessageProduce?.CreateLog(task, OperationType.Delete);
        }

        public List<Task> GetAll(DateTime dataMin, DateTime dataMax, Guid userId)
        {
            return _taskRepository.GetAll(task =>
                task.Date >= dataMin && task.Date <= dataMax && task.UserId == userId)
                    .OrderByDescending(task => task.Date)
                    .ToList();
        }

        public Task GetById(Guid id, Guid userId)
        {
            return _taskRepository.Get(task =>
                task.Id == id && task.UserId == userId);
        }

        public void Dispose()
        {
            _taskRepository?.Dispose();
        }
    }
}
