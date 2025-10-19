using System;

// Token: 0x0200069A RID: 1690
public class GClass829
{
	// Token: 0x17000935 RID: 2357
	// (get) Token: 0x06003806 RID: 14342 RVA: 0x0019C1F8 File Offset: 0x0019A3F8
	public double Average
	{
		get
		{
			return this.Double_0;
		}
	}

	// Token: 0x06003807 RID: 14343 RVA: 0x0019C200 File Offset: 0x0019A400
	public void AddValue(double value)
	{
		this.Double_0 = this.Alpha * value + (1.0 - this.Alpha) * this.Double_0;
	}

	// Token: 0x04002C39 RID: 11321
	public double Alpha;

	// Token: 0x04002C3A RID: 11322
	[NonSerialized]
	public double Double_0;
}
