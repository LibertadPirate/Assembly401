using System;

// Token: 0x02000652 RID: 1618
public class GClass789
{
	// Token: 0x0600369B RID: 13979 RVA: 0x0019B116 File Offset: 0x00199316
	public GClass789(ProfileStatsClass descriptor)
	{
		if (descriptor.Eft != null)
		{
			this.Eft = new ProfileStats(descriptor.Eft);
		}
		if (descriptor.Arena != null)
		{
			this.Arena = new ProfileStats(descriptor.Arena);
		}
	}

	// Token: 0x04002B2F RID: 11055
	public ProfileStats Eft;

	// Token: 0x04002B30 RID: 11056
	public ProfileStats Arena;
}
