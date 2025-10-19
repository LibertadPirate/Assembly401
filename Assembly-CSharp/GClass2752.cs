using System;

// Token: 0x0200169D RID: 5789
public class GClass2752 : GClass2750
{
	// Token: 0x17001D16 RID: 7446
	// (get) Token: 0x0600B6F1 RID: 46833 RVA: 0x005234D0 File Offset: 0x005216D0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.DoorKeyOpen,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
