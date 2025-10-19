using System;
using Audio.SpatialSystem.Data;

// Token: 0x02000B44 RID: 2884
public struct GStruct108
{
	// Token: 0x06005B5C RID: 23388 RVA: 0x001B53D2 File Offset: 0x001B35D2
	public GStruct108(float score, float distanceToListener, PortalData portalData)
	{
		this.score = score;
		this.distanceToListener = distanceToListener;
		this.portalData = portalData;
	}

	// Token: 0x06005B5D RID: 23389 RVA: 0x001B53E9 File Offset: 0x001B35E9
	public static GStruct108 Default()
	{
		return new GStruct108(float.MaxValue, float.MaxValue, PortalData.Default());
	}

	// Token: 0x040050AA RID: 20650
	public float score;

	// Token: 0x040050AB RID: 20651
	public float distanceToListener;

	// Token: 0x040050AC RID: 20652
	public readonly PortalData portalData;
}
