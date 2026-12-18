using System.ComponentModel.DataAnnotations;

namespace AccountApi.Model.DTO
{
    public class AccountReqDTO
    {
        [Required]
        public string AccountName { get; set; } = string.Empty;

        [Required]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(current|saving)$", ErrorMessage = "Account type must be current or saving.")]
        public string AccountType { get; set; } = string.Empty;
    }

    public class Account { 
        public string AccountNumber { get; set; } = string.Empty;
    }

    public class RequestPayload
    {
        [Required]
        [RegularExpression("^(Android|iOS|Web)$", ErrorMessage = "Platform type must be (Android|iOS|Web).")]
        public string Platform { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public string IpAddress { get; set; } = string.Empty;
    }

}
