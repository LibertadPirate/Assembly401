using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020001F7 RID: 503
public class GClass410
{
	// Token: 0x06000BC5 RID: 3013 RVA: 0x0017D788 File Offset: 0x0017B988
	public static void ShowMultipleDecisionLog(bool state)
	{
		GClass410.Bool_0 = state;
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x0017D790 File Offset: 0x0017B990
	public GClass410(BotOwner owner)
	{
		this.BotOwner_0 = owner;
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x0017D7B5 File Offset: 0x0017B9B5
	public BotLogicDecision LogDecision(BotLogicDecision decision, ShortDecision shortDecision = ShortDecision.None, int id = -1, EDecisionMethod method = EDecisionMethod.Unknown)
	{
		this.Class134_0.SetDecision(decision, id);
		if (this.Class134_0.Amount > 5 && this.method_0())
		{
			this.Float_1 = Time.time;
		}
		return decision;
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x0017D7E6 File Offset: 0x0017B9E6
	public bool method_0()
	{
		return GClass410.Bool_0 && this.Float_1 + 10f < Time.time;
	}

	// Token: 0x04000A79 RID: 2681
	[NonSerialized]
	public const float Float_0 = 10f;

	// Token: 0x04000A7A RID: 2682
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x04000A7B RID: 2683
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04000A7C RID: 2684
	[NonSerialized]
	public GClass410.Class134 Class134_0 = new GClass410.Class134();

	// Token: 0x04000A7D RID: 2685
	[NonSerialized]
	public float Float_1 = -10f;

	// Token: 0x02002236 RID: 8758
	public class Class134
	{
		// Token: 0x17002CB1 RID: 11441
		// (get) Token: 0x06010DB3 RID: 69043 RVA: 0x0022F45E File Offset: 0x0022D65E
		// (set) Token: 0x06010DB4 RID: 69044 RVA: 0x0022F466 File Offset: 0x0022D666
		public int Amount { get; set; }

		// Token: 0x06010DB5 RID: 69045 RVA: 0x00644840 File Offset: 0x00642A40
		public void SetDecision(BotLogicDecision decision, int id)
		{
			if (this.BotLogicDecision_0 == decision && this.Int_0 == id)
			{
				int amount = this.Amount;
				this.Amount = amount + 1;
				return;
			}
			this.BotLogicDecision_0 = decision;
			this.Int_0 = id;
			this.Amount = 0;
		}

		// Token: 0x0400D022 RID: 53282
		[NonSerialized]
		public BotLogicDecision BotLogicDecision_0;

		// Token: 0x0400D023 RID: 53283
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400D024 RID: 53284
		[CompilerGenerated]
		[NonSerialized]
		public int Int_1;
	}
}
