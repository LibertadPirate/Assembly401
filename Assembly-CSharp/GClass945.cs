using System;
using Comfort.Common;
using EFT;

// Token: 0x0200083A RID: 2106
public abstract class GClass945
{
	// Token: 0x0600445C RID: 17500 RVA: 0x001A51FF File Offset: 0x001A33FF
	public static bool IsLocalStreamer(this GInterface214 profileData)
	{
		return Singleton<SharedGameSettingsClass>.Instance.Game.Controller.IsLocalStreamer(profileData.ProfileId);
	}

	// Token: 0x0600445D RID: 17501 RVA: 0x001A521B File Offset: 0x001A341B
	public static string GetCorrectedNickname(this GInterface214 profileData)
	{
		if (profileData.Side == EPlayerSide.Savage)
		{
			return profileData.Nickname.Transliterate();
		}
		return Singleton<SharedGameSettingsClass>.Instance.Game.Controller.GetCorrectedProfileNickname(profileData.ProfileId, profileData.Nickname);
	}
}
