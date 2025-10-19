using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;

// Token: 0x02001665 RID: 5733
public class GClass2719
{
	// Token: 0x0600B5E9 RID: 46569 RVA: 0x001EFD70 File Offset: 0x001EDF70
	public GClass2719(GInterface296 model)
	{
		this.Ginterface296_0 = model;
	}

	// Token: 0x0600B5EA RID: 46570 RVA: 0x001EFD7F File Offset: 0x001EDF7F
	public List<VaultingPoint> Approximate(List<VaultingPoint> points)
	{
		return this.Ginterface296_0.Approximate(points);
	}

	// Token: 0x04009173 RID: 37235
	[NonSerialized]
	public GInterface296 Ginterface296_0;
}
