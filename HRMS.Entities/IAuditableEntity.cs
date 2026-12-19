using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HRMS.Entities.Shared
{
    public interface IAuditableEntity
    {
        [JsonIgnore]
        DateTime CREATEDDATE { get; set; }
        [JsonIgnore]
        string CREATEDBY { get; set; }
        [JsonIgnore]
        DateTime UPDATEDDATE { get; set; }
        [JsonIgnore]
        string UPDATEDBY { get; set; }
    }
}
