using HRMS.Entities.Shared;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharedService.Models
{
    public class BankDTO
    {
        public int Id { get; set; }
        public string BankName { get; set; }
        public string Description { get; set; }
        public string CreateDdate { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string Status { get; set; }
    }
}
