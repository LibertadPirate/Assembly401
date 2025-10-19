using System;

// Token: 0x02001690 RID: 5776
public class GClass2739 : GClass2738
{
	// Token: 0x0600B6D9 RID: 46809 RVA: 0x001F063E File Offset: 0x001EE83E
	public GClass2739(EInteraction interaction)
	{
		this.Einteraction_0 = interaction;
	}

	// Token: 0x17001D0B RID: 7435
	// (get) Token: 0x0600B6DA RID: 46810 RVA: 0x005232A8 File Offset: 0x005214A8
	public override GStruct327 Instruction
	{
		get
		{
			return new GStruct327
			{
				Interaction = this.Einteraction_0,
				ResetQueue = true,
				Forced = true,
				IsOperation = true
			};
		}
	}

	// Token: 0x040092B4 RID: 37556
	[NonSerialized]
	public EInteraction Einteraction_0;
}
