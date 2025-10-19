using System;

// Token: 0x0200067A RID: 1658
public class GClass804
{
	// Token: 0x06003735 RID: 14133 RVA: 0x0019B7BD File Offset: 0x001999BD
	public GClass804(int lookBack)
	{
		this.Float_0 = 2f / (float)(lookBack + 1);
	}

	// Token: 0x17000928 RID: 2344
	// (get) Token: 0x06003736 RID: 14134 RVA: 0x0019B7E0 File Offset: 0x001999E0
	public float Value
	{
		get
		{
			return this.Float_1;
		}
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x00348648 File Offset: 0x00346848
	public float NextValue(float value)
	{
		return this.Float_1 = (float.IsNaN(this.Float_1) ? value : ((value - this.Float_1) * this.Float_0 + this.Float_1));
	}

	// Token: 0x04002BD8 RID: 11224
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002BD9 RID: 11225
	[NonSerialized]
	public float Float_1 = float.NaN;
}
