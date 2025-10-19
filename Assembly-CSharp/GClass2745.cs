using System;

// Token: 0x02001696 RID: 5782
public class GClass2745 : GClass2741
{
	// Token: 0x17001D10 RID: 7440
	// (get) Token: 0x0600B6E4 RID: 46820 RVA: 0x005233B0 File Offset: 0x005215B0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerHingeUpClose,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
