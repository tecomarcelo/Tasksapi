using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = TasksAPI.Domain.Models.Task;

namespace TasksAPI.Domain.Ports.Messages.Producers
{
    /// <summary>
    /// Porta (adaptador) para conexão com serviço de mensageria
    /// </summary>
    public interface ITaskMessageProducer
    {
        void CreateLog(Task task, OperationType operationType);
    }

    public enum OperationType
    {
        Create,
        Update,
        Delete
    }
}
