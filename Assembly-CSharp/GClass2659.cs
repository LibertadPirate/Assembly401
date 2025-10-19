using System;

// Token: 0x020015CC RID: 5580
public class GClass2659
{
	// Token: 0x0600B087 RID: 45191 RVA: 0x00514EC8 File Offset: 0x005130C8
	public GClass2659(HideoutSeedDataStruct seed)
	{
		this.Int_0 = seed.x;
		this.Int_1 = seed.y;
		this.Int_2 = seed.z;
		this.Int_3 = seed.w;
	}

	// Token: 0x0600B088 RID: 45192 RVA: 0x001ED7C4 File Offset: 0x001EB9C4
	public int Random(int min, int max)
	{
		return this.method_0() % (max - min) + min;
	}

	// Token: 0x0600B089 RID: 45193 RVA: 0x00514F38 File Offset: 0x00513138
	public int method_0()
	{
		int num = (this.Int_0 ^ this.Int_0 << 11) & int.MaxValue;
		this.Int_0 = this.Int_1;
		this.Int_1 = this.Int_2;
		this.Int_2 = this.Int_3;
		this.Int_3 = (this.Int_3 ^ this.Int_3 >> 19 ^ (num ^ num >> 8));
		return this.Int_3;
	}

	// Token: 0x0600B08A RID: 45194 RVA: 0x001ED7D2 File Offset: 0x001EB9D2
	public HideoutSeedDataStruct GetNewSeed()
	{
		return new HideoutSeedDataStruct(this.Int_0, this.Int_1, this.Int_2, this.Int_3);
	}

	// Token: 0x04008F0A RID: 36618
	[NonSerialized]
	public int Int_0 = 123456789;

	// Token: 0x04008F0B RID: 36619
	[NonSerialized]
	public int Int_1 = 362436069;

	// Token: 0x04008F0C RID: 36620
	[NonSerialized]
	public int Int_2 = 521288629;

	// Token: 0x04008F0D RID: 36621
	[NonSerialized]
	public int Int_3 = 273326509;
}
