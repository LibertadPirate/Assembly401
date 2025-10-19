using System;

// Token: 0x0200169F RID: 5791
public class GClass2754 : GClass2750
{
	// Token: 0x17001D18 RID: 7448
	// (get) Token: 0x0600B6F5 RID: 46837 RVA: 0x00523530 File Offset: 0x00521730
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.PullHingeLeft,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
