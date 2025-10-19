using System;
using EFT;
using EFT.UI;
using EFT.UI.Screens;

// Token: 0x02001DC5 RID: 7621
public interface GInterface475
{
	// Token: 0x140003C2 RID: 962
	// (add) Token: 0x0600E996 RID: 59798
	// (remove) Token: 0x0600E997 RID: 59799
	event Action<string> OnNickNameSubmitted;

	// Token: 0x140003C3 RID: 963
	// (add) Token: 0x0600E998 RID: 59800
	// (remove) Token: 0x0600E999 RID: 59801
	event Action<ENicknameError> OnNicknameError;

	// Token: 0x140003C4 RID: 964
	// (add) Token: 0x0600E99A RID: 59802
	// (remove) Token: 0x0600E99B RID: 59803
	event Action OnShowNextScreen;

	// Token: 0x17002812 RID: 10258
	// (get) Token: 0x0600E99C RID: 59804
	Profile BearProfile { get; }

	// Token: 0x17002813 RID: 10259
	// (get) Token: 0x0600E99D RID: 59805
	Profile UsecProfile { get; }

	// Token: 0x17002814 RID: 10260
	// (get) Token: 0x0600E99E RID: 59806
	GClass2305.GClass2307 ProfileData { get; }

	// Token: 0x17002815 RID: 10261
	// (get) Token: 0x0600E99F RID: 59807
	ESessionMode SessionMode { get; }

	// Token: 0x17002816 RID: 10262
	// (get) Token: 0x0600E9A0 RID: 59808
	bool ShowAsRoot { get; }

	// Token: 0x17002817 RID: 10263
	// (get) Token: 0x0600E9A1 RID: 59809
	string ReservedNickname { get; }

	// Token: 0x0600E9A2 RID: 59810
	void ShowNextScreen();

	// Token: 0x0600E9A3 RID: 59811
	void ShowScreen(EScreenState state);

	// Token: 0x0600E9A4 RID: 59812
	void SubmitNickname(string reservedNickname);

	// Token: 0x0600E9A5 RID: 59813
	void ShowNicknameError(ENicknameError error);
}
