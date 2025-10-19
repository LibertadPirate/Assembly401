using System;
using EFT.Rendering.Clouds;

// Token: 0x02001309 RID: 4873
public readonly struct GStruct289
{
	// Token: 0x06009CAA RID: 40106 RVA: 0x001DFE73 File Offset: 0x001DE073
	public void Apply(CloudLayer settings)
	{
		settings.Resolution = this.Resolution;
		settings.ShadowResolution = this.ShadowResolution;
		settings.LayerA.Steps = this.RaycastSteps;
		settings.LayerA.CastShadows = this.CastShadow;
	}

	// Token: 0x06009CAB RID: 40107 RVA: 0x001DFEAF File Offset: 0x001DE0AF
	public GStruct289(CloudResolution resolution, CloudShadowsResolution shadowResolution, int raycastSteps, bool castShadow)
	{
		this.Resolution = resolution;
		this.ShadowResolution = shadowResolution;
		this.RaycastSteps = raycastSteps;
		this.CastShadow = castShadow;
	}

	// Token: 0x04007F33 RID: 32563
	public static readonly GStruct289 Low = new GStruct289(CloudResolution.CloudResolution2048, CloudShadowsResolution.Low, 5, true);

	// Token: 0x04007F34 RID: 32564
	public static readonly GStruct289 Medium = new GStruct289(CloudResolution.CloudResolution2048, CloudShadowsResolution.Medium, 7, true);

	// Token: 0x04007F35 RID: 32565
	public static readonly GStruct289 High = new GStruct289(CloudResolution.CloudResolution2048, CloudShadowsResolution.High, 12, true);

	// Token: 0x04007F36 RID: 32566
	public static readonly GStruct289 Ultra = new GStruct289(CloudResolution.CloudResolution4096, CloudShadowsResolution.High, 16, true);

	// Token: 0x04007F37 RID: 32567
	public readonly CloudResolution Resolution;

	// Token: 0x04007F38 RID: 32568
	public readonly CloudShadowsResolution ShadowResolution;

	// Token: 0x04007F39 RID: 32569
	public readonly int RaycastSteps;

	// Token: 0x04007F3A RID: 32570
	public readonly bool CastShadow;
}
