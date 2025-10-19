using System;
using EFT.UI.Screens;

// Token: 0x02001F58 RID: 8024
public interface GInterface491
{
	// Token: 0x0600F76D RID: 63341
	void ValidateDeviceId(string deviceId);

	// Token: 0x0600F76E RID: 63342
	void ShowScreen(EScreenState queued);

	// Token: 0x1400040A RID: 1034
	// (add) Token: 0x0600F76F RID: 63343
	// (remove) Token: 0x0600F770 RID: 63344
	event Action<string> OnValidateDeviceId;

	// Token: 0x0600F771 RID: 63345
	void CloseScreen();

	// Token: 0x0600F772 RID: 63346
	void ErrorShow(string resultError);
}
