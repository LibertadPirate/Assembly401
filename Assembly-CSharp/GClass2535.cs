using System;
using EFT.UI.Ragfair;
using UnityEngine;

// Token: 0x020014F3 RID: 5363
public class GClass2535 : GClass2531
{
	// Token: 0x170019BF RID: 6591
	// (get) Token: 0x0600AAC0 RID: 43712 RVA: 0x001E9A3C File Offset: 0x001E7C3C
	public override Color? TextColor
	{
		get
		{
			return new Color?(GClass2535.Color_0);
		}
	}

	// Token: 0x170019C0 RID: 6592
	// (get) Token: 0x0600AAC1 RID: 43713 RVA: 0x004FE028 File Offset: 0x004FC228
	public override string Description
	{
		get
		{
			if (this.Offer_0.Expired)
			{
				return string.Format("ragfair/Your offer ({0}) is expired!".Localized(null), this.Offer_0.ShortName.Localized(null));
			}
			TimeSpan timeSpan = this.Offer_0.EndTime - EFTDateTimeClass.UtcNow;
			return string.Format("ragfair/Offer{0}ExpirationTime{1}".Localized(null), this.Offer_0.ShortName.Localized(null), timeSpan.TimeLeftShortFormat(' '));
		}
	}

	// Token: 0x0600AAC2 RID: 43714 RVA: 0x001E9A48 File Offset: 0x001E7C48
	public GClass2535(Offer offer)
	{
		this.Offer_0 = offer;
	}

	// Token: 0x040089B1 RID: 35249
	[NonSerialized]
	public static Color Color_0 = new Color32(229, 0, 0, byte.MaxValue);

	// Token: 0x040089B2 RID: 35250
	[NonSerialized]
	public Offer Offer_0;
}
