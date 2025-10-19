using System;
using EFT;
using EFT.UI;

// Token: 0x0200122C RID: 4652
public class GClass2309 : GClass2308<ISession>
{
	// Token: 0x06009262 RID: 37474 RVA: 0x001D9F6D File Offset: 0x001D816D
	public static GClass2309 Execute(IBackendInterface<ISession> backend, Login login)
	{
		GClass2309 gclass = new GClass2309();
		gclass.Ginterface36_0 = backend;
		gclass.Login_0 = login;
		gclass.method_0();
		return gclass;
	}

	// Token: 0x06009263 RID: 37475 RVA: 0x001D9F88 File Offset: 0x001D8188
	public override GInterface480 GetLoginScreenController(string login, string password, bool savePassword)
	{
		return new EftLoginScreen.GClass3868(login, password, savePassword);
	}

	// Token: 0x06009264 RID: 37476 RVA: 0x001D9F92 File Offset: 0x001D8192
	public override GInterface491 GetLoginScreenController()
	{
		return new EftValidateDeviceIdScreen.GClass3869();
	}
}
