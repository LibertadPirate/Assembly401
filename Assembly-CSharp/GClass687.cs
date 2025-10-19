using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x0200058E RID: 1422
public class GClass687
{
	// Token: 0x170007E8 RID: 2024
	// (get) Token: 0x06002E51 RID: 11857 RVA: 0x00195860 File Offset: 0x00193A60
	public EPlayerSide? Side { get; }

	// Token: 0x06002E52 RID: 11858 RVA: 0x0032D3D0 File Offset: 0x0032B5D0
	public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
	{
		List<Profile> list = profiles2Select.Where(new Func<Profile, bool>(this.method_0)).ToList<Profile>();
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

	// Token: 0x06002E53 RID: 11859 RVA: 0x0032D414 File Offset: 0x0032B614
	public WaveInfoClass[] PrepareToLoadBackend(int count)
	{
		WaveInfoClass waveInfoClass = new WaveInfoClass(count, this.WildSpawnType_0, this.BotDifficulty_0);
		return new WaveInfoClass[]
		{
			waveInfoClass
		};
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x0032D440 File Offset: 0x0032B640
	[CompilerGenerated]
	public bool method_0(Profile x)
	{
		EPlayerSide side = x.Info.Side;
		EPlayerSide? side2 = this.Side;
		return (side == side2.GetValueOrDefault() & side2 != null) && x.Info.Settings.Role == this.WildSpawnType_0 && x.Info.Settings.BotDifficulty == this.BotDifficulty_0;
	}

	// Token: 0x040024C5 RID: 9413
	[NonSerialized]
	public WildSpawnType WildSpawnType_0;

	// Token: 0x040024C6 RID: 9414
	[NonSerialized]
	public BotDifficulty BotDifficulty_0;

	// Token: 0x040024C7 RID: 9415
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerSide? Nullable_0;
}
