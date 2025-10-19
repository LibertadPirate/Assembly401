using System;

// Token: 0x020018A5 RID: 6309
public class GClass3100
{
	// Token: 0x0600C57F RID: 50559 RVA: 0x001FA6CE File Offset: 0x001F88CE
	public void Increment(int total, int lose)
	{
		this.totalCount += total;
		this.loseCount += lose;
	}

	// Token: 0x0600C580 RID: 50560 RVA: 0x0054C884 File Offset: 0x0054AA84
	public void Commit()
	{
		if (this.totalCount == 0)
		{
			return;
		}
		this.lastLoseCountValue = this.loseCount;
		this.averageLoseCountValue = this.Gclass3102_0.Update(this.lastLoseCountValue);
		this.lastLosePercentValue = (float)this.loseCount / (float)this.totalCount;
		this.averageLosePercentValue = this.Gclass3103_0.Update(this.lastLosePercentValue);
		this.loseCount = 0;
		this.totalCount = 0;
	}

	// Token: 0x04009BA6 RID: 39846
	public int totalCount;

	// Token: 0x04009BA7 RID: 39847
	public int loseCount;

	// Token: 0x04009BA8 RID: 39848
	public int lastLoseCountValue;

	// Token: 0x04009BA9 RID: 39849
	public float averageLoseCountValue;

	// Token: 0x04009BAA RID: 39850
	public float lastLosePercentValue;

	// Token: 0x04009BAB RID: 39851
	public float averageLosePercentValue;

	// Token: 0x04009BAC RID: 39852
	[NonSerialized]
	public GClass3102 Gclass3102_0 = new GClass3102(16);

	// Token: 0x04009BAD RID: 39853
	[NonSerialized]
	public GClass3103 Gclass3103_0 = new GClass3103(16);
}
