using System.ComponentModel.DataAnnotations;

namespace AccountApi.Model.Payloads
{
    public class Payloads
    {
        public class AccountInfo
        {
            [Required]
            public Guid AccId { get; set; }

            [Required]
            public string AccountNumber { get; set; } = string.Empty;
        }

        public class TransferPayload
        {
            [Required]
            public Guid AccId { get; set; }

            [Required]
            public string AccountNumber { get; set; } = string.Empty;

            [Required]
            public decimal Amount { get; set; }

        }
    }
}
