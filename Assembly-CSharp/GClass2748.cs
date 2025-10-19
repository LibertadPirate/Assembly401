using System;

// Token: 0x02001699 RID: 5785
public class GClass2748 : GClass2741
{
	// Token: 0x17001D13 RID: 7443
	// (get) Token: 0x0600B6EA RID: 46826 RVA: 0x00523440 File Offset: 0x00521640
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ContainerOpenPull,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
