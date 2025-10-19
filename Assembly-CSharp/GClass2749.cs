using System;

// Token: 0x0200169A RID: 5786
public class GClass2749 : GClass2741
{
	// Token: 0x17001D14 RID: 7444
	// (get) Token: 0x0600B6EC RID: 46828 RVA: 0x00523470 File Offset: 0x00521670
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerOpenUp,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
