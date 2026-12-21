using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Configuration;
using Abp.Runtime.Session;
using Abp.UI;
using FinanceManagement.Authorization;
using FinanceManagement.Configuration.Dto;
using FinanceManagement.Entities;
using FinanceManagement.IoC;
using FinanceManagement.Managers.Settings;
using FinanceManagement.Managers.Settings.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FinanceManagement.Configuration
{

    
    public class ConfigurationAppService : FinanceManagementAppServiceBase, IConfigurationAppService
    {
        private readonly IConfiguration _appConfiguration;

        public ConfigurationAppService(IWorkScope workScope, IConfiguration configuration) : base(workScope)
        {
            _appConfiguration = configuration;
        }

       
      
        public async Task<LoginSettingDto> GetLoginSetting()
        {
            return new LoginSettingDto
            {
                EnableLoginGoogle = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableLoginGoogle)),
                GoogleClientId = await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.ClientAppId),
                EnableNormalLogin = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableNormalLogin)),
                MezonClientId = _appConfiguration.GetValue<string>("Oauth2Mezon:Client_Id"),
                EnableLoginMezon = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableLoginMezon)),
			};
        }
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
        public async Task<string> GetGoogleClientAppId()
        {
            return await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.ClientAppId);
        }
        public async Task<bool> GetCanLinkWithOutcomingEnd()
        {
            return await MySettingManager.GetCanLinkWithOutComingEnd();
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration_EditLinkToRequestChiDaHoanThanh)]
        public async Task SetCanLinkWithOutcomingEnd(string canLinkWithOutComingEnd)
        {
            await MySettingManager.SetCanLinkWithOutComingEnd(canLinkWithOutComingEnd.ToString());
        }
        public async Task<string> GetApplyToMultiCurrencyOutcome()
        {
            return await MySettingManager.GetApplyToMultiCurrencyOutcome();
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration_EditRequestChiSetting)]
        public async Task SetApplyToMultiCurrencyOutcome(string canApplyToMultiCurrencyOutcome)
        {
            await MySettingManager.SetApplyToMultiCurrencyOutcome(canApplyToMultiCurrencyOutcome.ToString());
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_ViewRequestChiSetting)]
        public async Task<RequestChiSettingDto> GetRequestChiSetting()
        {
            return await MySettingManager.GetRequestChiSetting();
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_ViewRequestChiSetting)]
        public async Task<string> CheckStatusOfMaLoaiChi(string input)
        {
            return await MySettingManager.CheckStatusOfMaLoaiChi(input);
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_EditRequestChiSetting)]
        public async Task UpdateRequestChiSetting(RequestChiSettingDto input)
        {
            await MySettingManager.UpdateRequestChiSetting(input);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<string> GetDefaultMaLoaiThuBanNgoaiTe()
        {
            return await MySettingManager.GetDefaultMaLoaiThuBanNgoaiTe();
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetDefaultMaLoaiThuBanNgoaiTe(DefaultIncomingEntryTypeDto input)
        {
            await MySettingManager.SetDefaultMaLoaiThuBanNgoaiTe(input.Id);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task ClearDefaultMaLoaiThuBanNgoaiTe()
        {
            await MySettingManager.SetDefaultMaLoaiThuBanNgoaiTe(default);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<string> GetDefaultMaLoaiThuKhachHangBonus()
        {
            return await MySettingManager.GetDefaultMaLoaiThuKhachHangBonus();
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetDefaultMaLoaiThuKhachHangBonus(DefaultIncomingEntryTypeDto input)
        {
            await MySettingManager.SetDefaultMaLoaiThuKhachHangBonus(input.Id);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task ClearDefaultMaLoaiThuKhachHangBonus()
        {
            await MySettingManager.SetDefaultMaLoaiThuKhachHangBonus(default);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<string> GetDefaultMaLoaiMuaNgoaiTe()
        {
            return await MySettingManager.GetDefaultMaLoaiMuaNgoaiTe();
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetDefaultMaLoaiMuaNgoaiTe(DefaultIncomingEntryTypeDto input)
        {
            await MySettingManager.SetDefaultMaLoaiMuaNgoaiTe(input.Id);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task ClearDefaultMaLoaiMuaNgoaiTe()
        {
            await MySettingManager.SetDefaultMaLoaiMuaNgoaiTe(default);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<string> GetDefaultLoaiThuIdKhiChiChuyenDoi()
        {
            return await MySettingManager.GetDefaultLoaiThuIdKhiChiChuyenDoi();
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetDefaultLoaiThuIdKhiChiChuyenDoi(DefaultIncomingEntryTypeDto input)
        {
            await MySettingManager.SetDefaultLoaiThuIdKhiChiChuyenDoi(input.Id);
        }
		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task ClearDefaultLoaiThuIdKhiChiChuyenDoi()
        {
            await MySettingManager.SetDefaultLoaiThuIdKhiChiChuyenDoi(default);
        }


        [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<AppSettingDto> Get()
        {
            var notificationPlatform = await MySettingManager.GetNotifyPlatformSettingAsync(AbpSession.TenantId);
            var channel = notificationPlatform == "komu" ? await MySettingManager.GetNotifyKomuChannelIdAsync(AbpSession.TenantId) 
                                                         : await MySettingManager.GetNotifyMezonChannelUrlAsync(AbpSession.TenantId);
            return new AppSettingDto
            {
                EnableLoginGoogle = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableLoginGoogle)),
                ClientAppId = await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.ClientAppId),
                SecretKey = await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.SecretKey),
                NotificationPlatform = notificationPlatform,
                NotifyToChannel = channel,
                EnableNormalLogin = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableNormalLogin)),
                EnableLoginMezon = bool.Parse(await SettingManager.GetSettingValueForApplicationAsync(AppSettingNames.EnableLoginMezon)),
            };
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<Oauth2MezonConfig> GetOauth2MezonConfig()
        {
            return new Oauth2MezonConfig
            {
                Client_Id = _appConfiguration.GetValue<string>("Oauth2Mezon:Client_Id"),
                Client_Secret = _appConfiguration.GetValue<string>("Oauth2Mezon:Client_Secret"),
                Redirect_URI = _appConfiguration.GetValue<string>("Oauth2Mezon:Redirect_URI"),
                Url_Oauth2Mezon = _appConfiguration.GetValue<string>("Oauth2Mezon:Grant_Type"),
                Grant_Type = _appConfiguration.GetValue<string>("Oauth2Mezon:Url_Oauth2Mezon"),
                Url_UserInfo = _appConfiguration.GetValue<string>("Oauth2Mezon:BaseAddress"),
            };
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task ChangeLoginSetting(ConfigEnableLogin input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableLoginGoogle, input.EnableLoginGoogle.ToString());
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableLoginMezon, input.EnableLoginMezon.ToString());
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.EnableNormalLogin, input.EnableNormalLogin.ToString());
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration_EditGoogleSetting)]
        public async Task ChangeClientAppId(ClienAppDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.ClientAppId, input.ClientAppId);
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_EditSecretKey)]
        public async Task ChangeFinanceSecretKey(SecretKeyDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettingNames.SecretKey, input.SecretKey);
        }
        [AbpAuthorize(PermissionNames.Admin_Configuration_EditKomuSetting)]
        public async Task ChangeNotifyKomuChannel(NotifyToChannelDto input)
        {
            await MySettingManager.SetNotifyKomuChannelIdAsync(input.NotifyToChannel);
        }


        [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<OutputEspecialIncomingEntryTypeDto> GetEspecialIncomingEntryType()
        {
            var debtClient = await MySettingManager.GetDebtClientAsync();
            var balanceClient = await MySettingManager.GetBalanceClientAsync();
            var deviantClient = await MySettingManager.GetDeviantClientAsync();
            return new OutputEspecialIncomingEntryTypeDto()
            {
                DebtIncomingEntryTypeCode = debtClient.Code,
                DebtIncomingEntryTypeStatus = debtClient.Status,
                BalanceIncomingEntryTypeCode = balanceClient.Code,
                BalanceIncomingEntryTypeStatus = balanceClient.Status,
                DeviantIncomingEntryTypeCode = deviantClient.Code,
                DeviantIncomingEntryTypeStatus = deviantClient.Status,
            };
        }
        [AbpAuthorize(PermissionNames.Finance_BĐSD_CaiDatThanhToanKhachHang)]
        public async Task<OutputEspecialIncomingEntryTypeDto> SetEspecialIncomingEntryType(InputEspecialIncomingEntryTypeDto input)
        {
            var listEspecialIncomingEntryTypeStatus = await GetListEspecialIncomingEntryTypeStatus(input);

            await MySettingManager.SetValueSettingAsync(AppSettingNames.HostIncommingTypeCodeForPayingInvoice, AppSettingNames.TenantIncommingTypeCodeForPayingInvoice, input.DebtIncomingEntryTypeCode);
            await MySettingManager.SetValueSettingAsync(AppSettingNames.HostIncommingTypeCodeForClientPrePaid, AppSettingNames.TenantIncommingTypeCodeForClientPrePaid, input.BalanceIncomingEntryTypeCode);
            await MySettingManager.SetValueSettingAsync(AppSettingNames.HostIncomingTypeCodeForClientPayDeviant, AppSettingNames.TenantIncomingTypeCodeForClientPayDeviant, input.DeviantIncomingEntryTypeCode);

            return listEspecialIncomingEntryTypeStatus;
        }
        private async Task<OutputEspecialIncomingEntryTypeDto> GetListEspecialIncomingEntryTypeStatus(InputEspecialIncomingEntryTypeDto input)
        {
            return new OutputEspecialIncomingEntryTypeDto
            {
                DebtIncomingEntryTypeCode = input.DebtIncomingEntryTypeCode,
                DebtIncomingEntryTypeStatus = await GetIncomingEntryTypeStatus(input.DebtIncomingEntryTypeCode),
                BalanceIncomingEntryTypeCode = input.BalanceIncomingEntryTypeCode,
                BalanceIncomingEntryTypeStatus = await GetIncomingEntryTypeStatus(input.BalanceIncomingEntryTypeCode),
                DeviantIncomingEntryTypeCode = input.DeviantIncomingEntryTypeCode,
                DeviantIncomingEntryTypeStatus = await GetIncomingEntryTypeStatus(input.DeviantIncomingEntryTypeCode),
            };
        }
        private async Task<string> GetIncomingEntryTypeStatus(string IncomingEntryTypeCode)
        {
            var IncomingEntryType = await WorkScope.GetAll<IncomingEntryType>()
                .Where(s => s.Code == IncomingEntryTypeCode)
                .FirstOrDefaultAsync();
            if (IncomingEntryType == default)
                return "Not found";

            return IncomingEntryType.IsActive ? "Active" : "Inactive";
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<OutcomingSalaryDto> GetOutcomingSalary()
        {
            var bankAccountId = await MySettingManager.GetOutcomingSalary();
            return new OutcomingSalaryDto()
            {
                BankAccountId = bankAccountId
            };
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetOutcomingSalary(OutcomingSalaryDto input)
        {
            await MySettingManager.SetToBankAcountFromOutcomingSalary(input.BankAccountId);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task ClearDefaultToBankAccount()
        {
            await MySettingManager.SetToBankAcountFromOutcomingSalary("");
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<string> GetDeviantCode()
        {
            var res = await MySettingManager.GetDeviantClientAsync();
            return res.Code;
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<bool> GetAllowChangeEntityInPeriodClosed()
        {
            await Task.CompletedTask;
            return MySettingManager.GetAllowChangeEntityInPeriodClosed();
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetAllowChangeEntityInPeriodClosed(string config)
        {
            await Task.CompletedTask;
            MySettingManager.SetAllowChangeEntityInPeriodClosed(config);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task<bool> GetEnableCrawlBTransactionNoti()
        {
            var setting = await MySettingManager.GetEnableCrawlBTransactionNoti();
            return bool.Parse(setting);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public async Task SetEnableCrawlBTransactionNoti(bool isEnable)
        {
            await MySettingManager.SetEnableCrawlBTransactionNoti(isEnable);
        }

		 [AbpAuthorize(PermissionNames.Admin_Configuration)]
        public InternalToolConfigDto GetHrmConfig()
        {
            return new InternalToolConfigDto()
            {
                BaseAddress = _appConfiguration.GetValue<string>("HRMService:BaseAddress"),
                SecurityCode = _appConfiguration.GetValue<string>("HRMService:SecurityCode")
            };
        }

        [AbpAuthorize(PermissionNames.Admin_Configuration_EditKomuSetting)]
        public async Task ChangeNotifyChannel(NotifyToChannelDto input)
        {
            await MySettingManager.SetNotifySettingAsync(input.NotificationPlatform, input.NotifyToChannel);
        }
    }
}
