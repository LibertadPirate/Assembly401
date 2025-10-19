using System;

// Token: 0x020018A4 RID: 6308
public class GClass3099
{
	// Token: 0x0600C57B RID: 50555 RVA: 0x001FA652 File Offset: 0x001F8852
	public void Increment()
	{
		this.totalValue++;
		this.currentValue++;
	}

	// Token: 0x0600C57C RID: 50556 RVA: 0x001FA670 File Offset: 0x001F8870
	public void Increment(int value)
	{
		this.totalValue += value;
		this.currentValue += value;
	}

	// Token: 0x0600C57D RID: 50557 RVA: 0x001FA68E File Offset: 0x001F888E
	public void Commit()
	{
		this.lastValue = this.currentValue;
		this.averageValue = this.Gclass3102_0.Update(this.lastValue);
		this.currentValue = 0;
	}

	// Token: 0x04009BA1 RID: 39841
	public int totalValue;

	// Token: 0x04009BA2 RID: 39842
	public int currentValue;

	// Token: 0x04009BA3 RID: 39843
	public int lastValue;

	// Token: 0x04009BA4 RID: 39844
	public float averageValue;

	// Token: 0x04009BA5 RID: 39845
	[NonSerialized]
	public GClass3102 Gclass3102_0 = new GClass3102(8);
}
