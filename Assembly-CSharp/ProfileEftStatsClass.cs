using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x020011A3 RID: 4515
[GAttribute29]
public class ProfileEftStatsClass
{
	// Token: 0x06008E2B RID: 36395 RVA: 0x004A418C File Offset: 0x004A238C
	public ProfileEftStatsClass()
	{
	}

	// Token: 0x06008E2C RID: 36396 RVA: 0x004A41E4 File Offset: 0x004A23E4
	public ProfileEftStatsClass(ProfileStats stats)
	{
		this.SessionCounters = new GClass2219(stats.SessionCounters);
		this.OverallCounters = new GClass2219(stats.OverallCounters);
		this.SessionExperienceMult = stats.SessionExperienceMult;
		this.ExperienceBonusMult = stats.ExperienceBonusMult;
		this.TotalSessionExperience = stats.TotalSessionExperience;
		this.LastSessionDate = stats.LastSessionDate;
		this.Aggressor = stats.Aggressor.Clone();
		this.DroppedItems = stats.DroppedItems.Select(new Func<GClass2185, GClass2185>(GClass3694.ClonePolymorph<GClass2185>)).ToList<GClass2185>();
		this.FoundInRaidItems = stats.FoundInRaidItems.Select(new Func<GClass2186, GClass2186>(GClass3694.ClonePolymorph<GClass2186>)).ToList<GClass2186>();
		this.Victims = stats.Victims.Select(new Func<GClass2201, GClass2201>(GClass3694.ClonePolymorph<GClass2201>)).ToList<GClass2201>();
		this.CarriedQuestItems = stats.CarriedQuestItems.ToList<MongoID>();
		if (stats.DamageHistory != null)
		{
			this.DamageHistory = new GClass2216(stats.DamageHistory);
		}
		if (stats.DeathCause != null)
		{
			this.DeathCause = GClass3694.ClonePolymorph<GClass2199>(stats.DeathCause);
		}
		if (stats.LastPlayerState != null)
		{
			this.LastPlayerState = new GClass2214(stats.LastPlayerState);
		}
		this.TotalInGameTime = stats.TotalInGameTime;
		this.SurvivorClass = stats.SurvivorClass;
	}

	// Token: 0x040075E1 RID: 30177
	[JsonProperty("SessionCounters", NullValueHandling = NullValueHandling.Ignore)]
	public GClass2219 SessionCounters = new GClass2219();

	// Token: 0x040075E2 RID: 30178
	[JsonProperty("OverallCounters", NullValueHandling = NullValueHandling.Ignore)]
	public GClass2219 OverallCounters = new GClass2219();

	// Token: 0x040075E3 RID: 30179
	[JsonProperty("SessionExperienceMult")]
	public float SessionExperienceMult;

	// Token: 0x040075E4 RID: 30180
	[JsonProperty("ExperienceBonusMult")]
	public float ExperienceBonusMult;

	// Token: 0x040075E5 RID: 30181
	[JsonProperty("TotalSessionExperience")]
	public int TotalSessionExperience;

	// Token: 0x040075E6 RID: 30182
	[JsonProperty("LastSessionDate")]
	public int LastSessionDate;

	// Token: 0x040075E7 RID: 30183
	[JsonProperty("Aggressor", NullValueHandling = NullValueHandling.Ignore)]
	[GAttribute30]
	[CanBeNull]
	public GClass788 Aggressor;

	// Token: 0x040075E8 RID: 30184
	[JsonProperty("DroppedItems", NullValueHandling = NullValueHandling.Ignore)]
	public List<GClass2185> DroppedItems = new List<GClass2185>();

	// Token: 0x040075E9 RID: 30185
	[JsonProperty("FoundInRaidItems", NullValueHandling = NullValueHandling.Ignore)]
	public List<GClass2186> FoundInRaidItems = new List<GClass2186>();

	// Token: 0x040075EA RID: 30186
	[JsonProperty("Victims", NullValueHandling = NullValueHandling.Ignore)]
	public List<GClass2201> Victims = new List<GClass2201>();

	// Token: 0x040075EB RID: 30187
	[JsonProperty("CarriedQuestItems", NullValueHandling = NullValueHandling.Ignore)]
	public List<MongoID> CarriedQuestItems = new List<MongoID>();

	// Token: 0x040075EC RID: 30188
	[JsonProperty("DamageHistory", NullValueHandling = NullValueHandling.Ignore)]
	[GAttribute30]
	[CanBeNull]
	public GClass2216 DamageHistory;

	// Token: 0x040075ED RID: 30189
	[JsonProperty("DeathCause", NullValueHandling = NullValueHandling.Ignore)]
	[GAttribute30]
	[CanBeNull]
	public GClass2199 DeathCause;

	// Token: 0x040075EE RID: 30190
	[JsonProperty("LastPlayerState", NullValueHandling = NullValueHandling.Ignore)]
	[GAttribute30]
	[CanBeNull]
	public GClass2214 LastPlayerState;

	// Token: 0x040075EF RID: 30191
	[JsonProperty("TotalInGameTime")]
	public long TotalInGameTime;

	// Token: 0x040075F0 RID: 30192
	[JsonProperty("SurvivorClass")]
	public ProfileStats.ESurvivorClass SurvivorClass;
}
