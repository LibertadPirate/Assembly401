using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x0200046B RID: 1131
public class GClass528 : GClass429
{
	// Token: 0x060024FD RID: 9469 RVA: 0x0018F737 File Offset: 0x0018D937
	public GClass528([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060024FE RID: 9470 RVA: 0x0030BB10 File Offset: 0x00309D10
	public bool CheckIsBadVal(float v, float isGood)
	{
		int num = this.Int_2;
		if (this.Int_2 >= 9)
		{
			num = 0;
		}
		else
		{
			num++;
		}
		float num2 = this.Float_0[num];
		this.Float_1 -= num2;
		this.Float_0[num] = v;
		this.Float_1 += v;
		this.Int_2 = num;
		return this.Float_1 < isGood;
	}

	// Token: 0x04001A2A RID: 6698
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x04001A2B RID: 6699
	[NonSerialized]
	public const int Int_1 = 9;

	// Token: 0x04001A2C RID: 6700
	[NonSerialized]
	public float[] Float_0 = new float[10];

	// Token: 0x04001A2D RID: 6701
	[NonSerialized]
	public int Int_2;

	// Token: 0x04001A2E RID: 6702
	[NonSerialized]
	public float Float_1;
}
