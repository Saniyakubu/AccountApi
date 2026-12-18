namespace AccountApi.Model.DTO
{
    public class AccountResDTO
    {
        public Guid ID { get; set; } = new Guid();
        public string AccountName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string Amount { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
