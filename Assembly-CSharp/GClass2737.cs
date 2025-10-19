using System;
using System.Collections.Generic;

// Token: 0x0200168E RID: 5774
public class GClass2737 : GClass2729
{
	// Token: 0x0600B6D0 RID: 46800 RVA: 0x001F05C6 File Offset: 0x001EE7C6
	public override GStruct327 HandleInteraction(EInteraction interaction)
	{
		return this.Dictionary_0[interaction].Instruction;
	}

	// Token: 0x0600B6D1 RID: 46801 RVA: 0x001F05D9 File Offset: 0x001EE7D9
	public override void InitializeStates()
	{
		this.Dictionary_0 = new Dictionary<EInteraction, GClass2738>
		{
			{
				EInteraction.CompassStart,
				new GClass2782()
			},
			{
				EInteraction.CompassEnd,
				new GClass2781()
			}
		};
	}
}
