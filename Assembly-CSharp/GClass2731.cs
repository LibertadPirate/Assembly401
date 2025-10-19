using System;
using System.Collections.Generic;

// Token: 0x02001686 RID: 5766
public class GClass2731 : GClass2729
{
	// Token: 0x0600B6BE RID: 46782 RVA: 0x001F04FD File Offset: 0x001EE6FD
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return this.Dictionary_0[interaction].Instruction;
	}

	// Token: 0x0600B6BF RID: 46783 RVA: 0x00522FE0 File Offset: 0x005211E0
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.ContainerOpenUp,
				new GClass2749()
			},
			{
				EInteraction.ContainerCloseDown,
				new GClass2743()
			},
			{
				EInteraction.ContainerOpenPull,
				new GClass2748()
			},
			{
				EInteraction.ContainerClosePush,
				new GClass2744()
			},
			{
				EInteraction.ContainerOpenDefault,
				new GClass2747()
			},
			{
				EInteraction.ContainerCloseDefault,
				new GClass2742()
			},
			{
				EInteraction.ContainerHingeUpOpen,
				new GClass2746()
			},
			{
				EInteraction.ContainerHingeUpClose,
				new GClass2745()
			}
		};
	}
}
