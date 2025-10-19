using System;

// Token: 0x020016B9 RID: 5817
public class GClass2778 : GClass2777
{
	// Token: 0x17001D27 RID: 7463
	// (get) Token: 0x0600B721 RID: 46881 RVA: 0x005237C8 File Offset: 0x005219C8
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.DropBackpack,
				ResetQueue = true,
				Forced = true,
				IsOperation = true
			};
		}
	}
}
