using AccountApi.Data;
using AccountApi.Model.Domain;
using AccountApi.Model.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using static AccountApi.Model.Payloads.Payloads;


namespace AccountApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly AccountDbContext _Acc;

        private static AccountResDTO ToDto(AccountModel payload)
        {
            return  new AccountResDTO
            {
                ID = payload.ID,
                AccountName = payload.AccountName,
                AccountNumber = payload.AccountNumber,
                AccountType = payload.AccountType,
                Amount = payload.Amount.ToString("C2", new CultureInfo("en-NG")),
                Status = payload.Status
            };
        }

        private static AccountModel ToModel(AccountReqDTO payload)
        {
            return new AccountModel
            {
                AccountName = payload.AccountName,
                AccountNumber = payload.AccountNumber,
                AccountType = payload.AccountType,
                Amount = 0,
                Status = "Active",
                IsDeleted = false,
            };
        }

        public AccountController(AccountDbContext Accounts)
        {
            _Acc = Accounts;
        }


        [HttpPost("/all")]
        public async Task<ActionResult<List<AccountResDTO?>>> GetAllAccount([FromBody] RequestPayload payload)
        {
            if (payload.IpAddress == "192.168.1.20") return BadRequest("responsemessage: you are banned for using this service & responsecode: 400");

            var allAccounts = await _Acc.Accounts.Where(s => s.IsDeleted != true).Select(acc => ToDto(acc)).ToListAsync();

            return Ok(allAccounts);
        }

        [HttpPost(":id")]
        public async Task<ActionResult<AccountResDTO>> GetAllById([FromQuery] Guid AccId, [FromBody] Account AccountNumber)
        {
            var selectedAccount = await _Acc.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == AccountNumber.AccountNumber);
            var selectedAccountId = await _Acc.Accounts.FirstOrDefaultAsync(u => u.ID == AccId);


            if (selectedAccount == null || selectedAccountId == null)
                return NotFound();

            return Ok(ToDto(selectedAccount));
        }

        [HttpPost]
        public async Task<ActionResult<AccountResDTO>> CreateNewAccount([FromBody] AccountReqDTO payload)
        {
            var reqPayload = ToModel(payload);

            var isAccountExist = await _Acc.Accounts.FirstOrDefaultAsync(acc => acc.AccountNumber == reqPayload.AccountNumber);

            if (isAccountExist is not null) return BadRequest();


            await _Acc.Accounts.AddAsync(reqPayload);
            await _Acc.SaveChangesAsync();

            var response = ToDto(reqPayload);

            return CreatedAtAction(nameof(GetAllById), new { accountNumber = response.AccountNumber }, response);
        }


        [HttpPost("update/:AccNum")]
        public async Task<ActionResult<AccountReqDTO>> UpdateAccount([FromBody] AccountReqDTO payload, [FromQuery] string AccNum)
        {
            var selectedAccount = await _Acc.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == AccNum);

            if (selectedAccount == null)
                return NotFound();

            selectedAccount.AccountName = string.IsNullOrWhiteSpace(payload.AccountName) ? selectedAccount.AccountName : payload.AccountName;
            selectedAccount.AccountType = string.IsNullOrWhiteSpace(payload.AccountType) ? selectedAccount.AccountType : payload.AccountType;

            await _Acc.SaveChangesAsync();

            return Ok(ToDto(selectedAccount));
        }

        [HttpPost("delete")]
        public async Task<ActionResult<AccountResDTO>> DeleteAccount([FromBody] AccountInfo payload)
        {
            var selectedAccount = await _Acc.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == payload.AccountNumber);
            var selectedAccountId = await _Acc.Accounts.FirstOrDefaultAsync(u => u.ID == payload.AccId);

            if (selectedAccount == null || selectedAccountId == null)
                return NotFound();


           var response = ToDto(selectedAccount);

           selectedAccount.IsDeleted = true;

           await _Acc.SaveChangesAsync();

           return Ok(new { msg = "Account Deleted Successfully", DeletedAccount = response });
        }


        [HttpPost("transfer")]
        public async Task<ActionResult> TransferMoney([FromBody] TransferPayload payload)
        {
            var selectedAccount = await _Acc.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == payload.AccountNumber);
            var selectedAccountId = await _Acc.Accounts.FirstOrDefaultAsync(u => u.ID == payload.AccId);

            if (selectedAccount == null || selectedAccountId == null)
                return NotFound();

            if (payload.Amount <= 0) return BadRequest("Amount Most be A Positive Value");


            selectedAccount.Amount = decimal.IsPositive(payload.Amount) ? payload.Amount : selectedAccount.Amount;

            await _Acc.SaveChangesAsync();

            return Ok(new {status = "Success", Msg = $"Transfer To {selectedAccount.AccountName}  Is Successful", Amount = payload.Amount.ToString("C2", new CultureInfo("en-NG"))});
        }


        [HttpPost("withdraw")]
        public async Task<ActionResult> WithdrawMoney([FromBody] TransferPayload payload)
        {
            var selectedAccount = await _Acc.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == payload.AccountNumber);
            var selectedAccountId = await _Acc.Accounts.FirstOrDefaultAsync(u => u.ID == payload.AccId);

            if (selectedAccount == null || selectedAccountId == null)
                return NotFound();

            if (payload.Amount <= 0) return BadRequest("Amount Most be A Positive Value");


            if (selectedAccount.Amount < payload.Amount) return BadRequest("You Dont Have Enough Money");


            selectedAccount.Amount = decimal.IsPositive(payload.Amount) ? selectedAccount.Amount - payload.Amount : selectedAccount.Amount;

            await _Acc.SaveChangesAsync();

            return Ok(new { status = "Success", Amount = $"-{payload.Amount.ToString("C2", new CultureInfo("en-NG"))}" });
        }


    }
}
