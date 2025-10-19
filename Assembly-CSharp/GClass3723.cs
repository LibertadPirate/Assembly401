using System;

// Token: 0x02001D2F RID: 7471
public class GClass3723
{
	// Token: 0x0600E4D1 RID: 58577 RVA: 0x002101FE File Offset: 0x0020E3FE
	public override string ToString()
	{
		return string.Format("RandomsSetupInfo  Seed: {0}, Count: {1}, Index: {2}", this.Seed, this.Count, this.Index);
	}

	// Token: 0x0400ACC3 RID: 44227
	public int Seed;

	// Token: 0x0400ACC4 RID: 44228
	public int Count;

	// Token: 0x0400ACC5 RID: 44229
	public int Index;
}
