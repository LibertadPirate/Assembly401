using System;

// Token: 0x02000E96 RID: 3734
public class GClass1621
{
	// Token: 0x17001020 RID: 4128
	// (get) Token: 0x0600732C RID: 29484 RVA: 0x001C56C4 File Offset: 0x001C38C4
	public double Average
	{
		get
		{
			if (this.Int_0 <= 0)
			{
				return 0.0;
			}
			return this.Double_0 / (double)this.Int_0;
		}
	}

	// Token: 0x17001021 RID: 4129
	// (get) Token: 0x0600732D RID: 29485 RVA: 0x001C56E7 File Offset: 0x001C38E7
	public double Sum
	{
		get
		{
			return this.Double_0;
		}
	}

	// Token: 0x17001022 RID: 4130
	// (get) Token: 0x0600732E RID: 29486 RVA: 0x001C56EF File Offset: 0x001C38EF
	public double Count
	{
		get
		{
			return (double)this.Int_0;
		}
	}

	// Token: 0x0600732F RID: 29487 RVA: 0x001C56F8 File Offset: 0x001C38F8
	public void AddValue(double value)
	{
		this.Double_0 += value;
		this.Int_0++;
	}

	// Token: 0x040063B8 RID: 25528
	[NonSerialized]
	public double Double_0;

	// Token: 0x040063B9 RID: 25529
	[NonSerialized]
	public int Int_0;
}
