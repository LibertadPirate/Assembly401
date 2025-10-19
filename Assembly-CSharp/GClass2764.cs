using System;

// Token: 0x020016A9 RID: 5801
public class GClass2764 : GClass2759
{
	// Token: 0x17001D22 RID: 7458
	// (get) Token: 0x0600B709 RID: 46857 RVA: 0x00523710 File Offset: 0x00521910
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.NightVisionOnGear,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
