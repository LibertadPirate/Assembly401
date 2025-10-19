using System;
using System.Globalization;
using Newtonsoft.Json;

// Token: 0x020014F0 RID: 5360
public class GClass2532 : GClass2531
{
	// Token: 0x170019BA RID: 6586
	// (get) Token: 0x0600AAB8 RID: 43704 RVA: 0x001E99CE File Offset: 0x001E7BCE
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170019BB RID: 6587
	// (get) Token: 0x0600AAB9 RID: 43705 RVA: 0x001E99D1 File Offset: 0x001E7BD1
	public override string Description
	{
		get
		{
			return this.Rating.ToString(CultureInfo.InvariantCulture);
		}
	}

	// Token: 0x040089A7 RID: 35239
	[JsonProperty("rating")]
	public float Rating;

	// Token: 0x040089A8 RID: 35240
	[JsonProperty("isRatingGrowing")]
	public bool IsRatingGrowing;
}
