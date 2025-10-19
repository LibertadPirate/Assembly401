using System;
using System.Collections.Generic;
using EFT;
using Newtonsoft.Json;

// Token: 0x020011A6 RID: 4518
[GAttribute29]
public class ProfileInfoClass
{
	// Token: 0x06008E31 RID: 36401 RVA: 0x001D765D File Offset: 0x001D585D
	public ProfileInfoClass()
	{
	}

	// Token: 0x06008E32 RID: 36402 RVA: 0x004A4378 File Offset: 0x004A2578
	public ProfileInfoClass(InfoClass profileInfo)
	{
		this.Nickname = profileInfo.Nickname;
		this.MainProfileNickname = profileInfo.MainProfileNickname;
		this.Side = profileInfo.Side;
		this.Level = profileInfo.Level;
		this.Experience = profileInfo.Experience;
		this.RegistrationDate = profileInfo.RegistrationDate;
		this.GameVersion = profileInfo.GameVersion;
		this.MemberCategory = profileInfo.MemberCategory;
		this.SelectedMemberCategory = profileInfo.SelectedMemberCategory;
		this.SavageLockTime = profileInfo.SavageLockTime;
		this.Settings = profileInfo.Settings;
		this.NicknameChangeDate = profileInfo.NicknameChangeDate;
		this.IsStreamerModeAvailable = profileInfo.IsStreamerModeAvailable;
		this.GroupInviteRestriction = profileInfo.GroupInviteRestriction;
		this.HasCoopExtension = profileInfo.HasCoopExtension;
		this.HasPveGame = profileInfo.HasPveGame;
		this.GroupId = profileInfo.GroupId;
		this.TeamId = profileInfo.TeamId;
		this.EntryPoint = profileInfo.EntryPoint;
		this.Type = profileInfo.Type;
		this.LockedMoveCommands = profileInfo.LockedMoveCommands;
		this.PrestigeLevel = profileInfo.PrestigeLevel;
		this.Bans = new List<GClass2222>();
		foreach (EBanType type in GClass866<EBanType>.Values)
		{
			VOIPBanDataClass ban = profileInfo.GetBan(type);
			if (ban != null)
			{
				this.Bans.Add(new GClass2222(ban));
			}
		}
	}

	// Token: 0x040075F5 RID: 30197
	[JsonProperty("Nickname")]
	public string Nickname;

	// Token: 0x040075F6 RID: 30198
	[JsonProperty("MainProfileNickname")]
	public string MainProfileNickname;

	// Token: 0x040075F7 RID: 30199
	[JsonProperty("Side")]
	public EPlayerSide Side;

	// Token: 0x040075F8 RID: 30200
	[JsonProperty("PrestigeLevel")]
	public int PrestigeLevel;

	// Token: 0x040075F9 RID: 30201
	[JsonProperty("RegistrationDate")]
	public int RegistrationDate;

	// Token: 0x040075FA RID: 30202
	[JsonProperty("SavageLockTime")]
	public double SavageLockTime;

	// Token: 0x040075FB RID: 30203
	[JsonProperty("GroupId")]
	public string GroupId;

	// Token: 0x040075FC RID: 30204
	[JsonProperty("TeamId")]
	public string TeamId;

	// Token: 0x040075FD RID: 30205
	[JsonProperty("EntryPoint")]
	public string EntryPoint;

	// Token: 0x040075FE RID: 30206
	[JsonProperty("NicknameChangeDate")]
	public long NicknameChangeDate;

	// Token: 0x040075FF RID: 30207
	[JsonProperty("GameVersion")]
	public string GameVersion;

	// Token: 0x04007600 RID: 30208
	[JsonProperty("Type")]
	public EProfileType Type;

	// Token: 0x04007601 RID: 30209
	[JsonProperty("HasCoopExtension")]
	public bool HasCoopExtension;

	// Token: 0x04007602 RID: 30210
	[JsonProperty("HasPveGame")]
	public bool HasPveGame;

	// Token: 0x04007603 RID: 30211
	[JsonProperty("IsStreamerModeAvailable")]
	public bool IsStreamerModeAvailable;

	// Token: 0x04007604 RID: 30212
	[JsonProperty("SquadInviteRestriction")]
	public bool GroupInviteRestriction;

	// Token: 0x04007605 RID: 30213
	[JsonProperty("Bans")]
	public List<GClass2222> Bans = new List<GClass2222>();

	// Token: 0x04007606 RID: 30214
	[JsonProperty("Settings")]
	public ProfileInfoSettingsClass Settings = new ProfileInfoSettingsClass();

	// Token: 0x04007607 RID: 30215
	[JsonProperty("MemberCategory")]
	public EMemberCategory MemberCategory;

	// Token: 0x04007608 RID: 30216
	[JsonProperty("SelectedMemberCategory")]
	public EMemberCategory SelectedMemberCategory;

	// Token: 0x04007609 RID: 30217
	[JsonProperty("Experience")]
	public int Experience;

	// Token: 0x0400760A RID: 30218
	[JsonProperty("Level")]
	public int Level;

	// Token: 0x0400760B RID: 30219
	[JsonProperty("lockedMoveCommands")]
	public bool LockedMoveCommands;
}
