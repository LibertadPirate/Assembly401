using System;
using Newtonsoft.Json;

// Token: 0x02000F7D RID: 3965
public class RagfairSettingsClass
{
	// Token: 0x17001238 RID: 4664
	// (get) Token: 0x06007C40 RID: 31808 RVA: 0x001CAF8C File Offset: 0x001C918C
	public TimeSpan DefaultDuration
	{
		get
		{
			return TimeSpan.FromHours((double)this.offerDurationTimeInHour);
		}
	}

	// Token: 0x040068ED RID: 26861
	public bool enabled;

	// Token: 0x040068EE RID: 26862
	public int minUserLevel;

	// Token: 0x040068EF RID: 26863
	public float communityItemTax;

	// Token: 0x040068F0 RID: 26864
	public float communityRequirementTax;

	// Token: 0x040068F1 RID: 26865
	public float offerDurationTimeInHour;

	// Token: 0x040068F2 RID: 26866
	public float offerDurationTimeInHourAfterRemove;

	// Token: 0x040068F3 RID: 26867
	public int delaySinceOfferAdd;

	// Token: 0x040068F4 RID: 26868
	public double RagfairTurnOnTimestamp;

	// Token: 0x040068F5 RID: 26869
	public float renewCommunityTax;

	// Token: 0x040068F6 RID: 26870
	public float renewPricePerHour;

	// Token: 0x040068F7 RID: 26871
	public bool isOnlyFoundInRaidAllowed;

	// Token: 0x040068F8 RID: 26872
	public RagfairSettingsClass.GClass1793[] maxActiveOfferCount;

	// Token: 0x040068F9 RID: 26873
	[JsonProperty("sellInOnePiece")]
	public int SellInOnePiece;

	// Token: 0x040068FA RID: 26874
	[JsonProperty("ItemRestrictions")]
	public GClass1794[] ItemRestrictions = Array.Empty<GClass1794>();

	// Token: 0x0200290A RID: 10506
	public class GClass1793
	{
		// Token: 0x060121B7 RID: 74167 RVA: 0x0023CE61 File Offset: 0x0023B061
		public GClass1793(float from, float to, int count, int countForSpecialEditions)
		{
			this.from = from;
			this.to = to;
			this.count = count;
			this.countForSpecialEditions = countForSpecialEditions;
		}

		// Token: 0x0400EBC3 RID: 60355
		public float from;

		// Token: 0x0400EBC4 RID: 60356
		public float to;

		// Token: 0x0400EBC5 RID: 60357
		public int count;

		// Token: 0x0400EBC6 RID: 60358
		public int countForSpecialEditions;
	}
}
