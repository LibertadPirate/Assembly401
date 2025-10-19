using System;

// Token: 0x02001694 RID: 5780
public class GClass2743 : GClass2741
{
	// Token: 0x17001D0E RID: 7438
	// (get) Token: 0x0600B6E0 RID: 46816 RVA: 0x00523350 File Offset: 0x00521550
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerCloseDown,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
