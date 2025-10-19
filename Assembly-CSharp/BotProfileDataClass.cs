using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x0200058C RID: 1420
public class BotProfileDataClass : IGetProfileData
{
	// Token: 0x170007E2 RID: 2018
	// (get) Token: 0x06002E29 RID: 11817 RVA: 0x00195719 File Offset: 0x00193919
	public bool KeepZoneOnSpawn
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x170007E3 RID: 2019
	// (get) Token: 0x06002E2A RID: 11818 RVA: 0x00195721 File Offset: 0x00193921
	public EPlayerSide? Side { get; }

	// Token: 0x06002E2B RID: 11819 RVA: 0x0032CF74 File Offset: 0x0032B174
	public BotProfileDataClass(EPlayerSide side, WildSpawnType role, BotDifficulty botDifficulty, float spawnTime, BotSpawnParams spawnParams = null, bool keepZoneOnSpawn = false)
	{
		this.Float_1 = spawnTime;
		this.Side = new EPlayerSide?(side);
		this.WildSpawnType_0 = role;
		this.Int_0 = BotProfileDataClass.Int_1;
		BotProfileDataClass.Int_1++;
		this.Bool_0 = keepZoneOnSpawn;
		this.SpawnParams = spawnParams;
		this.BotDifficulty_0 = botDifficulty;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x00195729 File Offset: 0x00193929
	public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
	{
		role = this.WildSpawnType_0;
		difficulty = this.BotDifficulty_0;
		return true;
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x0032CFD0 File Offset: 0x0032B1D0
	public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
	{
		List<Profile> list = profiles2Select.Where(new Func<Profile, bool>(this.method_1)).ToList<Profile>();
		if (list.Count == 0)
		{
			return null;
		}
		Profile profile = list.RandomElement<Profile>();
		if (withDelete)
		{
			profiles2Select.Remove(profile);
		}
		return profile;
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x0032D014 File Offset: 0x0032B214
	public WaveInfoClass[] PrepareToLoadBackend(int count)
	{
		WaveInfoClass waveInfoClass = new WaveInfoClass(count, this.WildSpawnType_0, this.BotDifficulty_0);
		return new WaveInfoClass[]
		{
			waveInfoClass
		};
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x0019573C File Offset: 0x0019393C
	public bool IsValidSpawnType(WildSpawnType wildSpawnType)
	{
		return wildSpawnType == this.WildSpawnType_0;
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x0032D040 File Offset: 0x0032B240
	public bool SameSide(EPlayerSide side)
	{
		EPlayerSide? side2 = this.Side;
		return side == side2.GetValueOrDefault() & side2 != null;
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x0032D068 File Offset: 0x0032B268
	public string GetDebugLocalName()
	{
		EPlayerSide? side = this.Side;
		if (side != null)
		{
			switch (side.GetValueOrDefault())
			{
			case EPlayerSide.Usec:
				return "Usec" + ((int)GClass856.Random(0f, 1f)).ToString() + "Profile";
			case EPlayerSide.Bear:
				return null;
			case EPlayerSide.Savage:
			{
				string str = "Savage";
				if (this.WildSpawnType_0 != WildSpawnType.assault && this.WildSpawnType_0 != WildSpawnType.marksman)
				{
					return str + this.WildSpawnType_0.ToString() + "Profile";
				}
				return str + GClass3591.GetRnd().ToString() + "Profile";
			}
			}
		}
		throw new Exception("Profile not found");
	}

	// Token: 0x170007E4 RID: 2020
	// (get) Token: 0x06002E32 RID: 11826 RVA: 0x00195747 File Offset: 0x00193947
	// (set) Token: 0x06002E33 RID: 11827 RVA: 0x0019574F File Offset: 0x0019394F
	public BotSpawnParams SpawnParams { get; set; }

	// Token: 0x06002E34 RID: 11828 RVA: 0x0032D140 File Offset: 0x0032B340
	public string GetDebugData()
	{
		return string.Format(" Side:{0} Type:{1}  BotDifficulty:{2}  id:{3}", new object[]
		{
			this.Side.ToString(),
			this.WildSpawnType_0.ToString(),
			this.BotDifficulty_0.ToString(),
			this.Int_0
		});
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x00195758 File Offset: 0x00193958
	public bool ShallChooseByData()
	{
		if (this.WildSpawnType_0 != WildSpawnType.exUsec && this.WildSpawnType_0 != WildSpawnType.pmcBot && this.WildSpawnType_0 != WildSpawnType.assaultGroup)
		{
			if (this.WildSpawnType_0 != WildSpawnType.arenaFighter)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002E36 RID: 11830 RVA: 0x00195787 File Offset: 0x00193987
	public bool IsZeroWave()
	{
		return this.Float_1 < 0f;
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x00195796 File Offset: 0x00193996
	public bool IsBossOrFollower()
	{
		return this.WildSpawnType_0.IsBossOrFollower();
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x001957A3 File Offset: 0x001939A3
	public bool IsSpawnOnStart()
	{
		return this.Float_1 < 60f && this.Float_1 >= 0f;
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x001957C4 File Offset: 0x001939C4
	public bool CanAtZoneByType(BotZone botZone, ZoneLeaveControllerClass botsControllerZonesLeaveController)
	{
		return !botsControllerZonesLeaveController.IsZoneBlockFor(botZone, this.WildSpawnType_0);
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x0032D1AC File Offset: 0x0032B3AC
	public bool CanSpawnByHour(int timeHour)
	{
		WildSpawnType wildSpawnType_ = this.WildSpawnType_0;
		if (wildSpawnType_ != WildSpawnType.assault)
		{
			return wildSpawnType_ - WildSpawnType.sectantWarrior > 1 || !this.method_0(timeHour);
		}
		return this.method_0(timeHour);
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x001957D6 File Offset: 0x001939D6
	public bool method_0(int timeHour)
	{
		return timeHour > 7 && timeHour < 22;
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x001957E3 File Offset: 0x001939E3
	public bool IsBossOrFollowerByTime()
	{
		return this.Float_1 < 10f && this.Float_1 > 0f && this.IsBossOrFollower();
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x0032D1E0 File Offset: 0x0032B3E0
	[CompilerGenerated]
	public bool method_1(Profile x)
	{
		EPlayerSide side = x.Info.Side;
		EPlayerSide? side2 = this.Side;
		return (side == side2.GetValueOrDefault() & side2 != null) && x.Info.Settings.Role == this.WildSpawnType_0 && x.Info.Settings.BotDifficulty == this.BotDifficulty_0;
	}

	// Token: 0x040024B8 RID: 9400
	[NonSerialized]
	public const float Float_0 = 10f;

	// Token: 0x040024B9 RID: 9401
	public const float LESS_TIME_SPAWN_SEC = 60f;

	// Token: 0x040024BA RID: 9402
	[NonSerialized]
	public WildSpawnType WildSpawnType_0;

	// Token: 0x040024BB RID: 9403
	[NonSerialized]
	public BotDifficulty BotDifficulty_0;

	// Token: 0x040024BC RID: 9404
	[NonSerialized]
	public float Float_1;

	// Token: 0x040024BD RID: 9405
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040024BE RID: 9406
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerSide? Nullable_0;

	// Token: 0x040024BF RID: 9407
	[NonSerialized]
	public int Int_0;

	// Token: 0x040024C0 RID: 9408
	[NonSerialized]
	public static int Int_1;

	// Token: 0x040024C1 RID: 9409
	[CompilerGenerated]
	[NonSerialized]
	public BotSpawnParams BotSpawnParams_0;
}
