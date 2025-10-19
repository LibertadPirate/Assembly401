using System;

// Token: 0x0200169E RID: 5790
public class GClass2753 : GClass2750
{
	// Token: 0x17001D17 RID: 7447
	// (get) Token: 0x0600B6F3 RID: 46835 RVA: 0x00523500 File Offset: 0x00521700
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.DoorPullBackward,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
