using System;

// Token: 0x02001693 RID: 5779
public class GClass2742 : GClass2741
{
	// Token: 0x17001D0D RID: 7437
	// (get) Token: 0x0600B6DE RID: 46814 RVA: 0x00523320 File Offset: 0x00521520
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerCloseDefault,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
