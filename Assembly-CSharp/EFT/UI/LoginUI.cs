using System;
using EFT.UI.Screens;

namespace EFT.UI
{
	// Token: 0x02001E4C RID: 7756
	public class LoginUI : MonoBehaviourSingleton<LoginUI>
	{
		// Token: 0x0600EEC6 RID: 61126 RVA: 0x005CC1E0 File Offset: 0x005CA3E0
		public override void Awake()
		{
			base.Awake();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.RegisterScreen<EftLoginScreen.GClass3868, LoginScreen<EftLoginScreen.GClass3868, EEftScreenType>>(EEftScreenType.Login, this.LoginScreen);
			instance.RegisterScreen<EftValidateDeviceIdScreen.GClass3869, ValidateDeviceIdScreen<EftValidateDeviceIdScreen.GClass3869, EEftScreenType>>(EEftScreenType.ValidateDeviceId, this.ValidateDeviceIdScreen);
			instance.RegisterScreen<EftWelcomeScreen.GClass3907, WelcomeScreen<EftWelcomeScreen.GClass3907, EEftScreenType>>(EEftScreenType.Welcome, this.WelcomeScreen);
			instance.RegisterScreen<EftAccountSideSelectionScreen.GClass3905, AccountSideSelectionScreen<EftAccountSideSelectionScreen.GClass3905, EEftScreenType>>(EEftScreenType.SelectPlayerSide, this.SideSelectionScreen);
			instance.RegisterScreen<RestorePasswordScreen.GClass3886, RestorePasswordScreen>(EEftScreenType.RestorePassword, this.RestorePasswordScreen);
			instance.RegisterScreen<ProfileLoadingScreen.GClass3884, ProfileLoadingScreen>(EEftScreenType.ProfileLoading, this.ProfileLoadingScreen);
		}

		// Token: 0x0600EEC7 RID: 61127 RVA: 0x005CC248 File Offset: 0x005CA448
		public override void OnDestroy()
		{
			base.OnDestroy();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.ReleaseScreen<EftLoginScreen.GClass3868, LoginScreen<EftLoginScreen.GClass3868, EEftScreenType>>(EEftScreenType.Login, this.LoginScreen);
			instance.ReleaseScreen<EftValidateDeviceIdScreen.GClass3869, ValidateDeviceIdScreen<EftValidateDeviceIdScreen.GClass3869, EEftScreenType>>(EEftScreenType.ValidateDeviceId, this.ValidateDeviceIdScreen);
			instance.ReleaseScreen<EftWelcomeScreen.GClass3907, WelcomeScreen<EftWelcomeScreen.GClass3907, EEftScreenType>>(EEftScreenType.Welcome, this.WelcomeScreen);
			instance.ReleaseScreen<EftAccountSideSelectionScreen.GClass3905, AccountSideSelectionScreen<EftAccountSideSelectionScreen.GClass3905, EEftScreenType>>(EEftScreenType.SelectPlayerSide, this.SideSelectionScreen);
			instance.ReleaseScreen<RestorePasswordScreen.GClass3886, RestorePasswordScreen>(EEftScreenType.RestorePassword, this.RestorePasswordScreen);
			instance.ReleaseScreen<ProfileLoadingScreen.GClass3884, ProfileLoadingScreen>(EEftScreenType.ProfileLoading, this.ProfileLoadingScreen);
		}

		// Token: 0x0400B58C RID: 46476
		public EftLoginScreen LoginScreen;

		// Token: 0x0400B58D RID: 46477
		public EftValidateDeviceIdScreen ValidateDeviceIdScreen;

		// Token: 0x0400B58E RID: 46478
		public EftWelcomeScreen WelcomeScreen;

		// Token: 0x0400B58F RID: 46479
		public EftAccountSideSelectionScreen SideSelectionScreen;

		// Token: 0x0400B590 RID: 46480
		public RestorePasswordScreen RestorePasswordScreen;

		// Token: 0x0400B591 RID: 46481
		public ProfileLoadingScreen ProfileLoadingScreen;
	}
}
