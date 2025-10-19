using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000650 RID: 1616
public class ProfileStats
{
	// Token: 0x1700090F RID: 2319
	// (get) Token: 0x06003692 RID: 13970 RVA: 0x0034517C File Offset: 0x0034337C
	public ProfileStats.ESurvivorClass SurvivorClass
	{
		get
		{
			ProfileStats.ESurvivorClass result = ProfileStats.ESurvivorClass.Unknown;
			long num = 0L;
			long @long = this.OverallCounters.GetLong(SessionCounterTypesAbstractClass.ExpKill);
			if (@long > 0L)
			{
				num = @long;
				result = ProfileStats.ESurvivorClass.Neutralizer;
			}
			long long2 = this.OverallCounters.GetLong(SessionCounterTypesAbstractClass.ExpLooting);
			if (long2 > num)
			{
				num = long2;
				result = ProfileStats.ESurvivorClass.Marauder;
			}
			long long3 = this.OverallCounters.GetLong(SessionCounterTypesAbstractClass.ExpHeal);
			if (long3 > num)
			{
				num = long3;
				result = ProfileStats.ESurvivorClass.Paramedic;
			}
			if (this.OverallCounters.GetLong(SessionCounterTypesAbstractClass.ExpExitStatus) <= num)
			{
				return result;
			}
			return ProfileStats.ESurvivorClass.Survivor;
		}
	}

	// Token: 0x06003693 RID: 13971 RVA: 0x00345204 File Offset: 0x00343404
	public ProfileStats(ProfileEftStatsClass descriptor)
	{
		this.SessionCounters = new SessionCountersClass(descriptor.SessionCounters);
		this.OverallCounters = new SessionCountersClass(descriptor.OverallCounters);
		this.SessionExperienceMult = descriptor.SessionExperienceMult;
		this.ExperienceBonusMult = descriptor.ExperienceBonusMult;
		this.TotalSessionExperience = descriptor.TotalSessionExperience;
		this.LastSessionDate = descriptor.LastSessionDate;
		this.TotalInGameTime = descriptor.TotalInGameTime;
		this.Aggressor = descriptor.Aggressor;
		this.DroppedItems = descriptor.DroppedItems;
		this.FoundInRaidItems = descriptor.FoundInRaidItems;
		this.Victims = new GClass1630<GClass2201>(descriptor.Victims);
		this.CarriedQuestItems = descriptor.CarriedQuestItems;
		this.DeathCause = descriptor.DeathCause;
		if (descriptor.DamageHistory != null)
		{
			this.DamageHistory = new GClass2198(descriptor.DamageHistory);
		}
		if (descriptor.LastPlayerState != null)
		{
			this.LastPlayerState = new LastPlayerStateClass(descriptor.LastPlayerState);
		}
	}

	// Token: 0x04002B16 RID: 11030
	public SessionCountersClass SessionCounters;

	// Token: 0x04002B17 RID: 11031
	public readonly SessionCountersClass OverallCounters;

	// Token: 0x04002B18 RID: 11032
	public float SessionExperienceMult;

	// Token: 0x04002B19 RID: 11033
	public float ExperienceBonusMult;

	// Token: 0x04002B1A RID: 11034
	public int TotalSessionExperience;

	// Token: 0x04002B1B RID: 11035
	public int LastSessionDate;

	// Token: 0x04002B1C RID: 11036
	public GClass788 Aggressor;

	// Token: 0x04002B1D RID: 11037
	public readonly List<GClass2185> DroppedItems;

	// Token: 0x04002B1E RID: 11038
	public readonly List<GClass2186> FoundInRaidItems;

	// Token: 0x04002B1F RID: 11039
	public readonly GClass1630<GClass2201> Victims;

	// Token: 0x04002B20 RID: 11040
	public readonly List<MongoID> CarriedQuestItems;

	// Token: 0x04002B21 RID: 11041
	[CanBeNull]
	public readonly GClass2198 DamageHistory;

	// Token: 0x04002B22 RID: 11042
	[CanBeNull]
	public GClass2199 DeathCause;

	// Token: 0x04002B23 RID: 11043
	[CanBeNull]
	public LastPlayerStateClass LastPlayerState;

	// Token: 0x04002B24 RID: 11044
	public long TotalInGameTime;

	// Token: 0x020023EF RID: 9199
	public class GClass787
	{
		// Token: 0x0400D60A RID: 54794
		public string Caption;

		// Token: 0x0400D60B RID: 54795
		public object Value;

		// Token: 0x0400D60C RID: 54796
		public ProfileStats.EStatType Type;
	}

	// Token: 0x020023F0 RID: 9200
	public enum ESurvivorClass
	{
		// Token: 0x0400D60E RID: 54798
		Unknown,
		// Token: 0x0400D60F RID: 54799
		Neutralizer,
		// Token: 0x0400D610 RID: 54800
		Marauder,
		// Token: 0x0400D611 RID: 54801
		Paramedic,
		// Token: 0x0400D612 RID: 54802
		Survivor
	}

	// Token: 0x020023F1 RID: 9201
	public enum EStatType
	{
		// Token: 0x0400D614 RID: 54804
		Date,
		// Token: 0x0400D615 RID: 54805
		DateTime,
		// Token: 0x0400D616 RID: 54806
		Experience,
		// Token: 0x0400D617 RID: 54807
		Litres,
		// Token: 0x0400D618 RID: 54808
		Number,
		// Token: 0x0400D619 RID: 54809
		BodyPart,
		// Token: 0x0400D61A RID: 54810
		Health,
		// Token: 0x0400D61B RID: 54811
		SurvivorClass,
		// Token: 0x0400D61C RID: 54812
		Text
	}
}
