using System;

// Token: 0x0200069B RID: 1691
public class GClass830
{
	// Token: 0x17000936 RID: 2358
	// (get) Token: 0x06003809 RID: 14345 RVA: 0x0019C230 File Offset: 0x0019A430
	public double Average
	{
		get
		{
			return this.Double_0;
		}
	}

	// Token: 0x0600380A RID: 14346 RVA: 0x0034C0F8 File Offset: 0x0034A2F8
	public void AddValue(double value)
	{
		double num = this.Alpha * value + (1.0 - this.Alpha) * this.Double_1;
		this.Double_1 = this.Beta * (num - this.Double_0) + (1.0 - this.Beta) * this.Double_1;
		this.Double_0 = num;
	}

	// Token: 0x04002C3B RID: 11323
	public double Alpha = 0.6000000238418579;

	// Token: 0x04002C3C RID: 11324
	public double Beta = 0.800000011920929;

	// Token: 0x04002C3D RID: 11325
	[NonSerialized]
	public double Double_0;

	// Token: 0x04002C3E RID: 11326
	[NonSerialized]
	public double Double_1;
}
