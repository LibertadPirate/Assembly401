using System;
using EFT.UI.Screens;

// Token: 0x02001DCF RID: 7631
public interface GInterface477
{
	// Token: 0x140003CA RID: 970
	// (add) Token: 0x0600EA03 RID: 59907
	// (remove) Token: 0x0600EA04 RID: 59908
	event Action OnShowNextScreen;

	// Token: 0x1700281E RID: 10270
	// (get) Token: 0x0600EA05 RID: 59909
	IBackEndSession Session { get; }

	// Token: 0x0600EA06 RID: 59910
	void ShowNextScreen();

	// Token: 0x0600EA07 RID: 59911
	void SetButtonAvailability(bool active);

	// Token: 0x0600EA08 RID: 59912
	void ShowScreen(EScreenState state);
}
