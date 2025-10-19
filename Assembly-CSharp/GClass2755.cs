using System;

// Token: 0x020016A0 RID: 5792
public class GClass2755 : GClass2750
{
	// Token: 0x17001D19 RID: 7449
	// (get) Token: 0x0600B6F7 RID: 46839 RVA: 0x00523560 File Offset: 0x00521760
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.PullHingeRight,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
