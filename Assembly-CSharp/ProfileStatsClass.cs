using System;
using Newtonsoft.Json;

// Token: 0x020011A4 RID: 4516
[GAttribute29]
public class ProfileStatsClass
{
	// Token: 0x06008E2D RID: 36397 RVA: 0x001D75F3 File Offset: 0x001D57F3
	public ProfileStatsClass()
	{
	}

	// Token: 0x06008E2E RID: 36398 RVA: 0x001D75FB File Offset: 0x001D57FB
	public ProfileStatsClass(GClass789 statsSeparator)
	{
		if (statsSeparator.Eft != null)
		{
			this.Eft = new ProfileEftStatsClass(statsSeparator.Eft);
		}
		if (statsSeparator.Arena != null)
		{
			this.Arena = new ProfileEftStatsClass(statsSeparator.Arena);
		}
	}

	// Token: 0x040075F1 RID: 30193
	[GAttribute30]
	[JsonProperty("Eft", NullValueHandling = NullValueHandling.Ignore)]
	public ProfileEftStatsClass Eft;

	// Token: 0x040075F2 RID: 30194
	[GAttribute30]
	[JsonProperty("Arena", NullValueHandling = NullValueHandling.Ignore)]
	public ProfileEftStatsClass Arena;
}
