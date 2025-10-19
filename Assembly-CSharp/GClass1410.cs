using System;
using ChatShared;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000D4D RID: 3405
[GAttribute29]
public class GClass1410
{
	// Token: 0x17000ECA RID: 3786
	// (get) Token: 0x060068F7 RID: 26871 RVA: 0x001BDE71 File Offset: 0x001BC071
	public string CorrectedNickname
	{
		get
		{
			if (this.Side == EPlayerSide.Savage)
			{
				return this.Nickname.Transliterate();
			}
			return this.Nickname;
		}
	}

	// Token: 0x060068F8 RID: 26872 RVA: 0x004296D8 File Offset: 0x004278D8
	public static GClass1410 GetFromChatMemberInfo(UpdatableChatMember.UpdatableChatMemberInfo info)
	{
		return new GClass1410
		{
			Nickname = info.Nickname,
			Side = info.Side.ToPlayerSide(),
			Level = info.Level,
			PrestigeLevel = info.PrestigeLevel,
			MemberCategory = info.MemberCategory,
			SelectedMemberCategory = info.SelectedMemberCategory
		};
	}

	// Token: 0x04005C58 RID: 23640
	[JsonProperty("Nickname")]
	public string Nickname;

	// Token: 0x04005C59 RID: 23641
	[JsonProperty("Side")]
	public EPlayerSide Side;

	// Token: 0x04005C5A RID: 23642
	[JsonProperty("Level")]
	public int Level;

	// Token: 0x04005C5B RID: 23643
	[JsonProperty("PrestigeLevel")]
	public int PrestigeLevel;

	// Token: 0x04005C5C RID: 23644
	[JsonProperty("MemberCategory")]
	public EMemberCategory MemberCategory;

	// Token: 0x04005C5D RID: 23645
	[JsonProperty("SelectedMemberCategory")]
	public EMemberCategory SelectedMemberCategory;

	// Token: 0x04005C5E RID: 23646
	[JsonProperty("SavageLockTime")]
	public double SavageLockTime;

	// Token: 0x04005C5F RID: 23647
	[JsonProperty("SavageNickname")]
	public string SavageNickname;

	// Token: 0x04005C60 RID: 23648
	[JsonProperty("GameVersion")]
	public string GameVersion;

	// Token: 0x04005C61 RID: 23649
	[JsonProperty("HasCoopExtension")]
	public bool HasCoopExtension;

	// Token: 0x04005C62 RID: 23650
	[JsonProperty("Health")]
	public Profile.ProfileHealthClass Health;
}
