using System;

// Token: 0x02000CAF RID: 3247
public struct GStruct124
{
	// Token: 0x060064C4 RID: 25796 RVA: 0x0041FD30 File Offset: 0x0041DF30
	public GStruct124(int n)
	{
		this.Float_0 = 2f / (float)(n + 1);
		this.Bool_0 = false;
		this.Value = 0.0;
		this.Variance = 0.0;
		this.StandardDeviation = 0.0;
	}

	// Token: 0x060064C5 RID: 25797 RVA: 0x001BB34C File Offset: 0x001B954C
	public void SetAlpha(int n)
	{
		this.Float_0 = 2f / (float)(n + 1);
	}

	// Token: 0x060064C6 RID: 25798 RVA: 0x0041FD84 File Offset: 0x0041DF84
	public void Add(double newValue)
	{
		if (this.Bool_0)
		{
			double num = newValue - this.Value;
			this.Value += (double)this.Float_0 * num;
			this.Variance = (double)(1f - this.Float_0) * (this.Variance + (double)this.Float_0 * num * num);
			this.StandardDeviation = Math.Sqrt(this.Variance);
			return;
		}
		this.Value = newValue;
		this.Bool_0 = true;
	}

	// Token: 0x0400591F RID: 22815
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005920 RID: 22816
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04005921 RID: 22817
	public double Value;

	// Token: 0x04005922 RID: 22818
	public double Variance;

	// Token: 0x04005923 RID: 22819
	public double StandardDeviation;
}
