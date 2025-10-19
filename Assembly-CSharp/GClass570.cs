using System;

// Token: 0x0200042D RID: 1069
public class GClass570
{
	// Token: 0x060022D6 RID: 8918 RVA: 0x0018DE4C File Offset: 0x0018C04C
	public float GetOffset()
	{
		this.Int_0++;
		if (this.Int_0 >= 4)
		{
			this.Int_0 = 0;
		}
		return this.Float_0[this.Int_0];
	}

	// Token: 0x040018C4 RID: 6340
	[NonSerialized]
	public float[] Float_0 = new float[]
	{
		45f,
		135f,
		-45f,
		-135f
	};

	// Token: 0x040018C5 RID: 6341
	[NonSerialized]
	public int Int_0;
}
