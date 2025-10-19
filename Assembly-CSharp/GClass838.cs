using System;

// Token: 0x020006A4 RID: 1700
public class GClass838
{
	// Token: 0x17000940 RID: 2368
	// (get) Token: 0x06003830 RID: 14384 RVA: 0x0019C42E File Offset: 0x0019A62E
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

	// Token: 0x17000941 RID: 2369
	// (get) Token: 0x06003831 RID: 14385 RVA: 0x0019C451 File Offset: 0x0019A651
	public double Sum
	{
		get
		{
			return this.Double_0;
		}
	}

	// Token: 0x17000942 RID: 2370
	// (get) Token: 0x06003832 RID: 14386 RVA: 0x0019C459 File Offset: 0x0019A659
	public double Count
	{
		get
		{
			return (double)this.Int_0;
		}
	}

	// Token: 0x06003833 RID: 14387 RVA: 0x0019C462 File Offset: 0x0019A662
	public void AddValue(double value)
	{
		this.Double_0 += value;
		this.Int_0++;
	}

	// Token: 0x04002C5B RID: 11355
	[NonSerialized]
	public double Double_0;

	// Token: 0x04002C5C RID: 11356
	[NonSerialized]
	public int Int_0;
}
