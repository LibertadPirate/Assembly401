using System;

// Token: 0x020016BC RID: 5820
public class GClass2781 : GClass2780
{
	// Token: 0x17001D29 RID: 7465
	// (get) Token: 0x0600B726 RID: 46886 RVA: 0x00523830 File Offset: 0x00521A30
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = EInteraction.DropItem,
				IsOperation = true,
				ResetQueue = true,
				DenySchedule = true
			};
		}
	}
}
