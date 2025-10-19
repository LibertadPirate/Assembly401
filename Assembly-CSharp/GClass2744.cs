using System;

// Token: 0x02001695 RID: 5781
public class GClass2744 : GClass2741
{
	// Token: 0x17001D0F RID: 7439
	// (get) Token: 0x0600B6E2 RID: 46818 RVA: 0x00523380 File Offset: 0x00521580
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerClosePush,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
