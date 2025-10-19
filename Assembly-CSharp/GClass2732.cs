using System;
using System.Collections.Generic;

// Token: 0x02001687 RID: 5767
public class GClass2732 : GClass2729
{
	// Token: 0x0600B6C1 RID: 46785 RVA: 0x00523060 File Offset: 0x00521260
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return new GStruct327
		{
			Interaction = interaction,
			ResetQueue = true,
			DenySchedule = true
		};
	}

	// Token: 0x0600B6C2 RID: 46786 RVA: 0x00523090 File Offset: 0x00521290
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.PushHingeLeft,
				new GClass2757()
			},
			{
				EInteraction.PullHingeLeft,
				new GClass2754()
			},
			{
				EInteraction.PushHingeRight,
				new GClass2758()
			},
			{
				EInteraction.PullHingeRight,
				new GClass2755()
			},
			{
				EInteraction.DoorPushForward,
				new GClass2756()
			},
			{
				EInteraction.DoorPullBackward,
				new GClass2753()
			},
			{
				EInteraction.DoorKeyOpen,
				new GClass2752()
			},
			{
				EInteraction.DoorCardOpen,
				new GClass2751()
			}
		};
	}
}
