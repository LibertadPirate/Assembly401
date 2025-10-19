using System;

// Token: 0x020016A8 RID: 5800
public class GClass2763 : GClass2759
{
	// Token: 0x17001D21 RID: 7457
	// (get) Token: 0x0600B707 RID: 46855 RVA: 0x005236E0 File Offset: 0x005218E0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.NightVisionOffGear,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
