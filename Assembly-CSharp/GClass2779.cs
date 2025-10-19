using System;

// Token: 0x020016BA RID: 5818
public class GClass2779 : GClass2777
{
	// Token: 0x17001D28 RID: 7464
	// (get) Token: 0x0600B723 RID: 46883 RVA: 0x00523800 File Offset: 0x00521A00
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.ThrowInventory,
				ResetQueue = true,
				Forced = true
			};
		}
	}
}
