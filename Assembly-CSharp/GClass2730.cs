using System;
using System.Collections.Generic;

// Token: 0x02001685 RID: 5765
public class GClass2730 : GClass2729
{
	// Token: 0x0600B6BB RID: 46779 RVA: 0x001F04E2 File Offset: 0x001EE6E2
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return this.Dictionary_0[interaction].Instruction;
	}

	// Token: 0x0600B6BC RID: 46780 RVA: 0x00522F8C File Offset: 0x0052118C
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.BipodForwardOn,
				new GClass2740(EInteraction.BipodForwardOn)
			},
			{
				EInteraction.BipodForwardOff,
				new GClass2739(EInteraction.BipodForwardOff)
			},
			{
				EInteraction.BipodBackwardOn,
				new GClass2740(EInteraction.BipodBackwardOn)
			},
			{
				EInteraction.BipodBackwardOff,
				new GClass2739(EInteraction.BipodBackwardOff)
			}
		};
	}
}
