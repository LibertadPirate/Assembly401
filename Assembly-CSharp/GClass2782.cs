using System;

// Token: 0x020016BD RID: 5821
public class GClass2782 : GClass2780
{
	// Token: 0x17001D2A RID: 7466
	// (get) Token: 0x0600B728 RID: 46888 RVA: 0x00523868 File Offset: 0x00521A68
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.TakeItem,
				IsOperation = true,
				ResetQueue = true,
				DenySchedule = true
			};
		}
	}
}
