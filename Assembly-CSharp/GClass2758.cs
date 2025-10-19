using System;

// Token: 0x020016A3 RID: 5795
public class GClass2758 : GClass2750
{
	// Token: 0x17001D1C RID: 7452
	// (get) Token: 0x0600B6FD RID: 46845 RVA: 0x005235F0 File Offset: 0x005217F0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.PushHingeRight,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
