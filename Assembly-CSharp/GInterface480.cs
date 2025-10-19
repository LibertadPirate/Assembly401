using System;
using EFT.UI;
using EFT.UI.Screens;

// Token: 0x02001E4A RID: 7754
public interface GInterface480
{
	// Token: 0x140003E1 RID: 993
	// (add) Token: 0x0600EEAE RID: 61102
	// (remove) Token: 0x0600EEAF RID: 61103
	event Action OnRestore;

	// Token: 0x140003E2 RID: 994
	// (add) Token: 0x0600EEB0 RID: 61104
	// (remove) Token: 0x0600EEB1 RID: 61105
	event Action<string, string, bool, Action<string, double>> OnLogin;

	// Token: 0x170028C8 RID: 10440
	// (get) Token: 0x0600EEB2 RID: 61106
	string Login { get; }

	// Token: 0x170028C9 RID: 10441
	// (get) Token: 0x0600EEB3 RID: 61107
	string Password { get; }

	// Token: 0x170028CA RID: 10442
	// (get) Token: 0x0600EEB4 RID: 61108
	bool SavePassword { get; }

	// Token: 0x170028CB RID: 10443
	// (get) Token: 0x0600EEB5 RID: 61109
	QueueScreen QueueScreen { get; }

	// Token: 0x0600EEB6 RID: 61110
	void LogIn(string login, string password, bool savePassword, Action<string, double> onError);

	// Token: 0x0600EEB7 RID: 61111
	void ShowScreen(EScreenState state);

	// Token: 0x0600EEB8 RID: 61112
	void SetNextButtonStatus(bool active);
}
