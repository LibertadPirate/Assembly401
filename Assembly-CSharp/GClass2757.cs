using System;

// Token: 0x020016A2 RID: 5794
public class GClass2757 : GClass2750
{
	// Token: 0x17001D1B RID: 7451
	// (get) Token: 0x0600B6FB RID: 46843 RVA: 0x005235C0 File Offset: 0x005217C0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.PushHingeLeft,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
