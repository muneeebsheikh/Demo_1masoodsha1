using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TaskManagerBackend.Models
{
    public class BulkUpdateDTO
    {
        [Required]
        public long[] Ids { get; set; }
        
        [Required(ErrorMessage="Status is Required.")]
        public TaskStatus Status { get; set; }
    }
}
