using System;

// Token: 0x0200169C RID: 5788
public class GClass2751 : GClass2750
{
	// Token: 0x17001D15 RID: 7445
	// (get) Token: 0x0600B6EF RID: 46831 RVA: 0x005234A0 File Offset: 0x005216A0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.DoorCardOpen,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
