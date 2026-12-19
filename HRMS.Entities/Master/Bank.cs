using HRMS.Entities.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedService.Models
{
    [Table("BANK")]
    public class Bank : AuditableEntity<int>
    {
        public string BANKNAME { get; set; }
        public string DESCRIPTION { get; set; }
    }
}
