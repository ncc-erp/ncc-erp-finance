using System;
using System.Threading.Tasks;
using Abp.Configuration;
using Abp.Zero.Configuration;
using FinanceManagement.Authorization.Accounts.Dto;
using FinanceManagement.Authorization.Users;
using FinanceManagement.IoC;

namespace FinanceManagement.Authorization.Accounts
{
    public class AccountAppService : FinanceManagementAppServiceBase, IAccountAppService
    {
        // from: http://regexlib.com/REDetails.aspx?regexp_id=1923
        public const string PasswordRegex = "(?=^.{8,}$)(?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?!.*\\s)[0-9a-zA-Z!@#$%^&*()]*$";

        private readonly UserRegistrationManager _userRegistrationManager;

        public AccountAppService(
            UserRegistrationManager userRegistrationManager,
            IWorkScope workScope)
            : base(workScope)
        {
            _userRegistrationManager = userRegistrationManager;
        }

        public async Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input)
        {
            var tenant = await TenantManager.FindByTenancyNameAsync(input.TenancyName);
            if (tenant == null)
            {
                return new IsTenantAvailableOutput(TenantAvailabilityState.NotFound);
            }

            if (!tenant.IsActive)
            {
                return new IsTenantAvailableOutput(TenantAvailabilityState.InActive);
            }

            return new IsTenantAvailableOutput(TenantAvailabilityState.Available, tenant.Id);
        }
       
        public async Task<RegisterOutput> Register(RegisterInput input)
        {
          throw new NotImplementedException();      
        }
    }
}
