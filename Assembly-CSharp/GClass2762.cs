using System;

// Token: 0x020016A7 RID: 5799
public class GClass2762 : GClass2759
{
	// Token: 0x17001D20 RID: 7456
	// (get) Token: 0x0600B705 RID: 46853 RVA: 0x005236B0 File Offset: 0x005218B0
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.HelmetRailGear,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
