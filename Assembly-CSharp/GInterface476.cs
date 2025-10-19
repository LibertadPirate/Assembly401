using System;
using EFT.UI;
using EFT.UI.Screens;

// Token: 0x02001DCC RID: 7628
public interface GInterface476
{
	// Token: 0x140003C8 RID: 968
	// (add) Token: 0x0600E9E4 RID: 59876
	// (remove) Token: 0x0600E9E5 RID: 59877
	event Action<string> OnNickNameSubmitted;

	// Token: 0x140003C9 RID: 969
	// (add) Token: 0x0600E9E6 RID: 59878
	// (remove) Token: 0x0600E9E7 RID: 59879
	event Action<ENicknameError> OnNicknameError;

	// Token: 0x1700281D RID: 10269
	// (get) Token: 0x0600E9E8 RID: 59880
	string ReservedNickname { get; }

	// Token: 0x0600E9E9 RID: 59881
	void SubmitNickname(string reservedNickname);

	// Token: 0x0600E9EA RID: 59882
	void ShowNicknameError(ENicknameError error);

	// Token: 0x0600E9EB RID: 59883
	void ShowScreen(EScreenState state);
}
