using System;
using EFT.Weather;

// Token: 0x0200155D RID: 5469
public abstract class GClass2600
{
	// Token: 0x0600AD91 RID: 44433 RVA: 0x00507E20 File Offset: 0x00506020
	public static float ToValue(this ECloudinessType currentEnum)
	{
		switch (currentEnum)
		{
		case ECloudinessType.Clear:
			return -1f;
		case ECloudinessType.PartlyCloudy:
			return -0.5f;
		case ECloudinessType.Cloudy:
			return -0.3f;
		case ECloudinessType.CloudyWithGaps:
			return 0f;
		case ECloudinessType.HeavyCloudCover:
			return 0.2f;
		case ECloudinessType.Thundercloud:
			return 1f;
		default:
			return -1f;
		}
	}

	// Token: 0x04008BDC RID: 35804
	[NonSerialized]
	public const float Float_0 = -1f;

	// Token: 0x04008BDD RID: 35805
	[NonSerialized]
	public const float Float_1 = -0.5f;

	// Token: 0x04008BDE RID: 35806
	[NonSerialized]
	public const float Float_2 = -0.3f;

	// Token: 0x04008BDF RID: 35807
	[NonSerialized]
	public const float Float_3 = 0f;

	// Token: 0x04008BE0 RID: 35808
	[NonSerialized]
	public const float Float_4 = 0.2f;

	// Token: 0x04008BE1 RID: 35809
	[NonSerialized]
	public const float Float_5 = 1f;
}
