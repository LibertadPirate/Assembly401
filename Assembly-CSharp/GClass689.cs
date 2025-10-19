using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000592 RID: 1426
public class GClass689 : IGetProfileData
{
	// Token: 0x06002E80 RID: 11904 RVA: 0x00195907 File Offset: 0x00193B07
	public GClass689(Profile profile)
	{
		profile.Id = MongoID.Generate(true);
		this.Profile_0 = profile;
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x00195927 File Offset: 0x00193B27
	public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
	{
		role = this.WildSpawnType_0;
		difficulty = this.BotDifficulty_0;
		return true;
	}

	// Token: 0x06002E82 RID: 11906 RVA: 0x0019593A File Offset: 0x00193B3A
	public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
	{
		return this.Profile_0;
	}

	// Token: 0x06002E83 RID: 11907 RVA: 0x00195942 File Offset: 0x00193B42
	public bool CanAtZoneByType(BotZone botZone, ZoneLeaveControllerClass botsControllerZonesLeaveController)
	{
		return true;
	}

	// Token: 0x170007F2 RID: 2034
	// (get) Token: 0x06002E84 RID: 11908 RVA: 0x00195945 File Offset: 0x00193B45
	public bool KeepZoneOnSpawn { get; }

	// Token: 0x06002E85 RID: 11909 RVA: 0x0019594D File Offset: 0x00193B4D
	public WaveInfoClass[] PrepareToLoadBackend(int count)
	{
		return new WaveInfoClass[]
		{
			new WaveInfoClass(count, this.Profile_0.Info.Settings.Role, this.Profile_0.Info.Settings.BotDifficulty)
		};
	}

	// Token: 0x06002E86 RID: 11910 RVA: 0x00195988 File Offset: 0x00193B88
	public bool CanSpawnByHour(int timeHour)
	{
		return true;
	}

	// Token: 0x06002E87 RID: 11911 RVA: 0x0019598B File Offset: 0x00193B8B
	public bool IsSpawnOnStart()
	{
		return false;
	}

	// Token: 0x06002E88 RID: 11912 RVA: 0x0019598E File Offset: 0x00193B8E
	public bool IsValidSpawnType(WildSpawnType wildSpawnType)
	{
		return true;
	}

	// Token: 0x06002E89 RID: 11913 RVA: 0x00195991 File Offset: 0x00193B91
	public bool IsZeroWave()
	{
		return false;
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x00195994 File Offset: 0x00193B94
	public bool IsBossOrFollower()
	{
		return false;
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x00195997 File Offset: 0x00193B97
	public bool IsBossOrFollowerByTime()
	{
		return false;
	}

	// Token: 0x170007F3 RID: 2035
	// (get) Token: 0x06002E8C RID: 11916 RVA: 0x0032D4BC File Offset: 0x0032B6BC
	public EPlayerSide? Side
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x0019599A File Offset: 0x00193B9A
	public bool ShallChooseByData()
	{
		return false;
	}

	// Token: 0x170007F4 RID: 2036
	// (get) Token: 0x06002E8E RID: 11918 RVA: 0x0019599D File Offset: 0x00193B9D
	// (set) Token: 0x06002E8F RID: 11919 RVA: 0x001959A5 File Offset: 0x00193BA5
	public BotSpawnParams SpawnParams { get; set; }

	// Token: 0x06002E90 RID: 11920 RVA: 0x001959AE File Offset: 0x00193BAE
	public string GetDebugLocalName()
	{
		string str = "Savage";
		Profile profile_ = this.Profile_0;
		return str + ((profile_ != null) ? profile_.ToString() : null) + "Profile";
	}

	// Token: 0x06002E91 RID: 11921 RVA: 0x001959D1 File Offset: 0x00193BD1
	public string GetDebugData()
	{
		return " Debug";
	}

	// Token: 0x040024CB RID: 9419
	[NonSerialized]
	public WildSpawnType WildSpawnType_0;

	// Token: 0x040024CC RID: 9420
	[NonSerialized]
	public BotDifficulty BotDifficulty_0;

	// Token: 0x040024CD RID: 9421
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x040024CE RID: 9422
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040024CF RID: 9423
	[CompilerGenerated]
	[NonSerialized]
	public BotSpawnParams BotSpawnParams_0;
}
