using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x0200058D RID: 1421
public class ProfileDataClass : IGetProfileData
{
	// Token: 0x06002E3E RID: 11838 RVA: 0x0019580A File Offset: 0x00193A0A
	public ProfileDataClass(EPlayerSide side)
	{
		this.Side = new EPlayerSide?(side);
	}

	// Token: 0x170007E5 RID: 2021
	// (get) Token: 0x06002E3F RID: 11839 RVA: 0x0019581E File Offset: 0x00193A1E
	public EPlayerSide? Side { get; }

	// Token: 0x06002E40 RID: 11840 RVA: 0x00195826 File Offset: 0x00193A26
	public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
	{
		role = WildSpawnType.assault;
		difficulty = BotDifficulty.normal;
		return false;
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x0032D244 File Offset: 0x0032B444
	public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
	{
		Profile[] array = profiles2Select.Where(new Func<Profile, bool>(this.method_0)).ToArray<Profile>();
		if (array.Length == 0)
		{
			return null;
		}
		Profile profile = array.RandomElement<Profile>();
		if (withDelete)
		{
			profiles2Select.Remove(profile);
		}
		return profile;
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x0019582F File Offset: 0x00193A2F
	public bool IsZeroWave()
	{
		return false;
	}

	// Token: 0x06002E43 RID: 11843 RVA: 0x00195832 File Offset: 0x00193A32
	public bool IsBossOrFollower()
	{
		return false;
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x00195835 File Offset: 0x00193A35
	public bool IsSpawnOnStart()
	{
		return false;
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x00195838 File Offset: 0x00193A38
	public bool CanAtZoneByType(BotZone botZone, ZoneLeaveControllerClass botsControllerZonesLeaveController)
	{
		return true;
	}

	// Token: 0x170007E6 RID: 2022
	// (get) Token: 0x06002E46 RID: 11846 RVA: 0x0019583B File Offset: 0x00193A3B
	public bool KeepZoneOnSpawn { get; }

	// Token: 0x06002E47 RID: 11847 RVA: 0x00195843 File Offset: 0x00193A43
	public bool IsBossOrFollowerByTime()
	{
		return false;
	}

	// Token: 0x06002E48 RID: 11848 RVA: 0x00195846 File Offset: 0x00193A46
	public bool CanSpawnByHour(int timeHour)
	{
		return true;
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x0032D284 File Offset: 0x0032B484
	public WaveInfoClass[] PrepareToLoadBackend(int count)
	{
		WaveInfoClass waveInfoClass = new WaveInfoClass(count, WildSpawnType.assault, BotDifficulty.normal);
		return new WaveInfoClass[]
		{
			waveInfoClass
		};
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x00195849 File Offset: 0x00193A49
	public bool IsValidSpawnType(WildSpawnType wildSpawnType)
	{
		return true;
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x0032D2A4 File Offset: 0x0032B4A4
	public string GetDebugLocalName()
	{
		string str = Enum.GetValues(typeof(DebugBotProfileChooser)).Cast<DebugBotProfileChooser>().Where(new Func<DebugBotProfileChooser, bool>(ProfileDataClass.Class355.class355_0.method_0)).ToArray<DebugBotProfileChooser>().RandomElement<DebugBotProfileChooser>().ToString();
		EPlayerSide? side = this.Side;
		if (side != null)
		{
			switch (side.GetValueOrDefault())
			{
			case EPlayerSide.Usec:
				return "Usec" + str + "Profile";
			case EPlayerSide.Bear:
				return "BearProfile" + str + "Profile";
			case EPlayerSide.Savage:
				return "Savage" + str + "Profile";
			}
		}
		throw new Exception("Profile not found");
	}

	// Token: 0x170007E7 RID: 2023
	// (get) Token: 0x06002E4C RID: 11852 RVA: 0x0019584C File Offset: 0x00193A4C
	// (set) Token: 0x06002E4D RID: 11853 RVA: 0x00195854 File Offset: 0x00193A54
	public BotSpawnParams SpawnParams { get; set; }

	// Token: 0x06002E4E RID: 11854 RVA: 0x0032D374 File Offset: 0x0032B574
	public string GetDebugData()
	{
		return " Side:" + this.Side.ToString();
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x0019585D File Offset: 0x00193A5D
	public bool ShallChooseByData()
	{
		return false;
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x0032D3A0 File Offset: 0x0032B5A0
	[CompilerGenerated]
	public bool method_0(Profile x)
	{
		EPlayerSide side = x.Info.Side;
		EPlayerSide? side2 = this.Side;
		return side == side2.GetValueOrDefault() & side2 != null;
	}

	// Token: 0x040024C2 RID: 9410
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerSide? Nullable_0;

	// Token: 0x040024C3 RID: 9411
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040024C4 RID: 9412
	[CompilerGenerated]
	[NonSerialized]
	public BotSpawnParams BotSpawnParams_0;

	// Token: 0x0200236F RID: 9071
	[CompilerGenerated]
	[Serializable]
	public class Class355
	{
		// Token: 0x060110C2 RID: 69826 RVA: 0x0023173C File Offset: 0x0022F93C
		public bool method_0(DebugBotProfileChooser item)
		{
			return item > DebugBotProfileChooser.Random;
		}

		// Token: 0x0400D458 RID: 54360
		public static readonly ProfileDataClass.Class355 class355_0 = new ProfileDataClass.Class355();

		// Token: 0x0400D459 RID: 54361
		public static Func<DebugBotProfileChooser, bool> func_0;
	}
}
