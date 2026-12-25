using Abp.Dependency;
using FinanceManagement.APIs.Public.Dto;
using FinanceManagement.Authorization;
using FinanceManagement.Configuration;
using FinanceManagement.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;




namespace FinanceManagement.APIs.Public
{
    public class PublicAppService : FinanceManagementAppServiceBase
    {
        protected IHttpContextAccessor _httpContextAccessor { get; set; }

        public PublicAppService(IWorkScope workScope) : base(workScope)
        {
            _httpContextAccessor = IocManager.Instance.Resolve<IHttpContextAccessor>();
        }

        [HttpGet]
        //[NccAuth]
        public GetResultConnectDto CheckConnect()
        {
            var secretCode = SettingManager.GetSettingValue(AppSettingNames.SecretKey);
            var header = _httpContextAccessor.HttpContext.Request.Headers;
            var securityCodeHeader = header["X-Secret-Key"];
            var result = new GetResultConnectDto();
            if (secretCode != securityCodeHeader)
            {
                result.IsConnected = false;
                result.Message = $"SecretCode does not match: " + securityCodeHeader + " != ***" + secretCode.Substring(secretCode.Length - 3);
                return result;
            }
            result.IsConnected = true;
            result.Message = "Connected";
            return result;
        }
       
    }
}
