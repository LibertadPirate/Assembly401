using System;
using UnityEngine;

// Token: 0x02000990 RID: 2448
public class GClass1019
{
	// Token: 0x06005032 RID: 20530 RVA: 0x003C78A4 File Offset: 0x003C5AA4
	public void Draw()
	{
		if (this.Gclass1013_0 != this.newNode && Event.current.type == EventType.Layout)
		{
			this.Gclass1013_0 = this.newNode;
		}
		if (this.Gclass1013_0 != null)
		{
			this.Gclass1013_0.Info();
		}
	}

	// Token: 0x040046E2 RID: 18146
	[NonSerialized]
	public GClass1013 Gclass1013_0;

	// Token: 0x040046E3 RID: 18147
	public GClass1013 newNode;
}
