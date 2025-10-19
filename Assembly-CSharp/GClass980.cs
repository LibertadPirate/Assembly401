using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008F1 RID: 2289
public class GClass980
{
	// Token: 0x06004A05 RID: 18949 RVA: 0x001A9174 File Offset: 0x001A7374
	public GClass980(ThermalVision thermalVision)
	{
		this.ThermalVision_0 = thermalVision;
	}

	// Token: 0x06004A06 RID: 18950 RVA: 0x003A3CF4 File Offset: 0x003A1EF4
	public void UpdateTexture(CommandBuffer commandBuffer, Camera camera)
	{
		if (this.ThermalVision_0 == null)
		{
			return;
		}
		if (this.RenderTexture_0 == null)
		{
			this.RenderTexture_0 = new RenderTexture(camera.pixelWidth, camera.pixelHeight, 0)
			{
				name = "Last Frame StuckFPSController"
			};
		}
		int num = UnityEngine.Random.Range(this.ThermalVision_0.StuckFpsUtilities.MinFramerate, this.ThermalVision_0.StuckFpsUtilities.MaxFramerate);
		if (Time.time - this.Float_0 > 1f / (float)num)
		{
			commandBuffer.Blit(BuiltinRenderTextureType.CameraTarget, this.RenderTexture_0);
			this.Float_0 = Time.time;
		}
		commandBuffer.Blit(this.RenderTexture_0, BuiltinRenderTextureType.CameraTarget);
	}

	// Token: 0x06004A07 RID: 18951 RVA: 0x001A9183 File Offset: 0x001A7383
	public void Destroy()
	{
		if (this.RenderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.RenderTexture_0);
		}
	}

	// Token: 0x04004016 RID: 16406
	[NonSerialized]
	public ThermalVision ThermalVision_0;

	// Token: 0x04004017 RID: 16407
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x04004018 RID: 16408
	[NonSerialized]
	public float Float_0;
}
