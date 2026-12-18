using System.ComponentModel.DataAnnotations;

namespace AccountApi.Model.Domain
{

    public class AccountModel
    {
        public Guid ID { get; set; } = new Guid();

        [Required]
        public string AccountName { get; set; } = string.Empty;

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(current|saving)$", ErrorMessage = "Account type must be current or saving.")]
        public string AccountType { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression("^(Active|Frozen|Closed)$", ErrorMessage = "Account status must be (Active | Frozen | Closed).")]
        public string Status { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        //public Guid userId { get; set; } = null
    }
}
