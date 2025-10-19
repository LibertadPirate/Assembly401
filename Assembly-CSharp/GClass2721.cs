using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;

// Token: 0x02001668 RID: 5736
public class GClass2721
{
	// Token: 0x0600B5F2 RID: 46578 RVA: 0x001EFDC8 File Offset: 0x001EDFC8
	public GClass2721(GInterface303 model)
	{
		this.Ginterface303_0 = model;
	}

	// Token: 0x0600B5F3 RID: 46579 RVA: 0x001EFDD7 File Offset: 0x001EDFD7
	public void Tick(List<VaultingPoint> points)
	{
		this.Ginterface303_0.CalculateWeights(points);
	}

	// Token: 0x0400917D RID: 37245
	[NonSerialized]
	public GInterface303 Ginterface303_0;
}
