using System;

// Token: 0x02001691 RID: 5777
public class GClass2740 : GClass2738
{
	// Token: 0x0600B6DB RID: 46811 RVA: 0x001F064D File Offset: 0x001EE84D
	public GClass2740(EInteraction interaction)
	{
		this.Einteraction_0 = interaction;
	}

	// Token: 0x17001D0C RID: 7436
	// (get) Token: 0x0600B6DC RID: 46812 RVA: 0x005232E4 File Offset: 0x005214E4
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

	// Token: 0x040092B5 RID: 37557
	[NonSerialized]
	public EInteraction Einteraction_0;
}
