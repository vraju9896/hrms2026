using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Entities.Shared
{
    public abstract class BaseEntity
    {
    }

    public abstract class Entity<T> : BaseEntity, IEntity<T>
        where T : struct
    {
        public virtual T ID { get; set; }

        public virtual EntityStatus Status { get; set; }
    }

    public enum EntityStatus
    {
        Active,
        Inactive
    }
}
