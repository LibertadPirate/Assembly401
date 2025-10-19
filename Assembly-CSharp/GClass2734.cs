using System;
using System.Collections.Generic;

// Token: 0x02001689 RID: 5769
public class GClass2734 : GClass2729, GInterface309
{
	// Token: 0x0600B6C7 RID: 46791 RVA: 0x0052316C File Offset: 0x0052136C
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return new GStruct327
		{
			Interaction = interaction
		};
	}

	// Token: 0x0600B6C8 RID: 46792 RVA: 0x0052318C File Offset: 0x0052138C
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.ThereGesture,
				new GClass2776()
			},
			{
				EInteraction.HoldGesture,
				new GClass2770()
			},
			{
				EInteraction.FriendlyGesture,
				new GClass2768()
			},
			{
				EInteraction.GetOffGesture,
				new GClass2769()
			},
			{
				EInteraction.OkGesture,
				new GClass2772()
			},
			{
				EInteraction.NoGesture,
				new GClass2771()
			},
			{
				EInteraction.ComeWithMeGesture,
				new GClass2767()
			},
			{
				EInteraction.RockGesture,
				new GClass2774()
			},
			{
				EInteraction.PaperGesture,
				new GClass2773()
			},
			{
				EInteraction.ScissorGesture,
				new GClass2775()
			},
			{
				EInteraction.AllRightGesture,
				new GClass2766()
			}
		};
	}
}
