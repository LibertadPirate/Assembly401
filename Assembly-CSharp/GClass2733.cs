using System;
using System.Collections.Generic;

// Token: 0x02001688 RID: 5768
public class GClass2733 : GClass2729
{
	// Token: 0x0600B6C4 RID: 46788 RVA: 0x001F0520 File Offset: 0x001EE720
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return this.Dictionary_0[interaction].Instruction;
	}

	// Token: 0x0600B6C5 RID: 46789 RVA: 0x00523110 File Offset: 0x00521310
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.NightVisionOnGear,
				new GClass2764()
			},
			{
				EInteraction.NightVisionOffGear,
				new GClass2763()
			},
			{
				EInteraction.FaceshieldOnGear,
				new GClass2761()
			},
			{
				EInteraction.FaceshieldOffGear,
				new GClass2760()
			},
			{
				EInteraction.HelmetRailGear,
				new GClass2762()
			}
		};
	}
}
