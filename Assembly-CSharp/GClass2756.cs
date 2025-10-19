using System;

// Token: 0x020016A1 RID: 5793
public class GClass2756 : GClass2750
{
	// Token: 0x17001D1A RID: 7450
	// (get) Token: 0x0600B6F9 RID: 46841 RVA: 0x00523590 File Offset: 0x00521790
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.DoorPushForward,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
