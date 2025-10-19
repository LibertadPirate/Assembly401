using System;
using EFT.Weather;

// Token: 0x0200155F RID: 5471
public abstract class GClass2601
{
	// Token: 0x0600AD92 RID: 44434 RVA: 0x001EB518 File Offset: 0x001E9718
	public static float ToValue(this EWindSpeed currentEnum)
	{
		switch (currentEnum)
		{
		case EWindSpeed.Light:
			return 0.8f;
		case EWindSpeed.Moderate:
			return 1.6f;
		case EWindSpeed.Strong:
			return 2.4f;
		case EWindSpeed.VeryStrong:
			return 3.2f;
		case EWindSpeed.Hurricane:
			return 4f;
		default:
			return 0.8f;
		}
	}

	// Token: 0x04008BE8 RID: 35816
	[NonSerialized]
	public const float Float_0 = 4f;

	// Token: 0x04008BE9 RID: 35817
	[NonSerialized]
	public const float Float_1 = 0.8f;

	// Token: 0x04008BEA RID: 35818
	[NonSerialized]
	public const float Float_2 = 1.6f;

	// Token: 0x04008BEB RID: 35819
	[NonSerialized]
	public const float Float_3 = 2.4f;

	// Token: 0x04008BEC RID: 35820
	[NonSerialized]
	public const float Float_4 = 3.2f;

	// Token: 0x04008BED RID: 35821
	[NonSerialized]
	public const float Float_5 = 4f;
}
