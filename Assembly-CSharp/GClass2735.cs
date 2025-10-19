using System;
using System.Collections.Generic;

// Token: 0x0200168B RID: 5771
public class GClass2735 : GClass2729, GInterface310
{
	// Token: 0x0600B6CA RID: 46794 RVA: 0x001F0543 File Offset: 0x001EE743
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return this.Dictionary_0[interaction].Instruction;
	}

	// Token: 0x0600B6CB RID: 46795 RVA: 0x001F0556 File Offset: 0x001EE756
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.ThrowInventory,
				new GClass2779()
			},
			{
				EInteraction.DropBackpack,
				new GClass2778()
			}
		};
	}
}
