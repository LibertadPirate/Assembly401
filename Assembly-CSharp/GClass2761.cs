using System;

// Token: 0x020016A6 RID: 5798
public class GClass2761 : GClass2759
{
	// Token: 0x17001D1F RID: 7455
	// (get) Token: 0x0600B703 RID: 46851 RVA: 0x00523680 File Offset: 0x00521880
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.FaceshieldOnGear,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
