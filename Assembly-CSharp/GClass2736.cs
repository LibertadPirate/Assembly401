using System;
using System.Collections.Generic;

// Token: 0x0200168D RID: 5773
public class GClass2736 : GClass2729
{
	// Token: 0x0600B6CD RID: 46797 RVA: 0x001F0585 File Offset: 0x001EE785
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return this.Dictionary_0[interaction].Instruction;
	}

	// Token: 0x0600B6CE RID: 46798 RVA: 0x001F0598 File Offset: 0x001EE798
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.TakeItem,
				new GClass2782()
			},
			{
				EInteraction.DropItem,
				new GClass2781()
			}
		};
	}
}
