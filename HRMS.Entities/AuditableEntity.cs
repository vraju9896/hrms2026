using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS.Entities.Shared
{
    public abstract class AuditableEntity<T> : Entity<T>, IAuditableEntity
        where T : struct
    {
        [ScaffoldColumn(false)]
        public DateTime CREATEDDATE { get; set; }

        [MaxLength(256)]
        [ScaffoldColumn(false)]
        public string CREATEDBY { get; set; }

        [ScaffoldColumn(false)]
        public DateTime UPDATEDDATE { get; set; }

        [MaxLength(256)]
        [ScaffoldColumn(false)]
        public string UPDATEDBY { get; set; }
    }
}
