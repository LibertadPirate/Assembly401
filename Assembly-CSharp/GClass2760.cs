using System;

// Token: 0x020016A5 RID: 5797
public class GClass2760 : GClass2759
{
	// Token: 0x17001D1E RID: 7454
	// (get) Token: 0x0600B701 RID: 46849 RVA: 0x00523650 File Offset: 0x00521850
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.FaceshieldOffGear,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
