using System;

// Token: 0x02001697 RID: 5783
public class GClass2746 : GClass2741
{
	// Token: 0x17001D11 RID: 7441
	// (get) Token: 0x0600B6E6 RID: 46822 RVA: 0x005233E0 File Offset: 0x005215E0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerHingeUpOpen,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
