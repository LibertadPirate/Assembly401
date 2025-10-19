using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008EF RID: 2287
public class GClass979
{
	// Token: 0x060049FF RID: 18943 RVA: 0x001A9140 File Offset: 0x001A7340
	public GClass979(ThermalVision thermalVision, Camera camera)
	{
		this.ThermalVision_0 = thermalVision;
		this.Camera_0 = camera;
	}

	// Token: 0x06004A00 RID: 18944 RVA: 0x003A3B14 File Offset: 0x003A1D14
	public void UpdateTexture(CommandBuffer commandBuffer)
	{
		if (this.ThermalVision_0 == null)
		{
			return;
		}
		GClass979.PixelationMode mode = this.ThermalVision_0.PixelationUtilities.Mode;
		if (mode == GClass979.PixelationMode.None)
		{
			return;
		}
		this.method_1();
		if (mode != GClass979.PixelationMode.None)
		{
			commandBuffer.GetTemporaryRT(GClass979.Int_4, -1, -1);
			commandBuffer.Blit(BuiltinRenderTextureType.CameraTarget, GClass979.Int_4, this.method_0(), (int)mode);
			commandBuffer.Blit(GClass979.Int_4, BuiltinRenderTextureType.CameraTarget);
			commandBuffer.ReleaseTemporaryRT(GClass979.Int_4);
		}
	}

	// Token: 0x06004A01 RID: 18945 RVA: 0x003A3BA0 File Offset: 0x003A1DA0
	public Material method_0()
	{
		if (this.Material_0 != null)
		{
			return this.Material_0;
		}
		return this.Material_0 = new Material(this.ThermalVision_0.PixelationUtilities.PixelationShader);
	}

	// Token: 0x06004A02 RID: 18946 RVA: 0x003A3BE0 File Offset: 0x003A1DE0
	public void method_1()
	{
		Material material = this.method_0();
		Vector2 vector = new Vector2(this.ThermalVision_0.PixelationUtilities.BlockCount, this.ThermalVision_0.PixelationUtilities.BlockCount / this.Camera_0.aspect);
		Vector2 v = new Vector2(1f / vector.x, 1f / vector.y);
		material.SetVector(GClass979.Int_0, vector);
		material.SetVector(GClass979.Int_1, v);
		material.SetTexture(GClass979.Int_2, this.ThermalVision_0.PixelationUtilities.PixelationMask);
		material.SetFloat(GClass979.Int_3, this.ThermalVision_0.PixelationUtilities.Alpha);
	}

	// Token: 0x04004009 RID: 16393
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x0400400A RID: 16394
	[NonSerialized]
	public ThermalVision ThermalVision_0;

	// Token: 0x0400400B RID: 16395
	[NonSerialized]
	public Material Material_0;

	// Token: 0x0400400C RID: 16396
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_PixelBlockCount");

	// Token: 0x0400400D RID: 16397
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_PixelBlockSize");

	// Token: 0x0400400E RID: 16398
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_PixelationMask");

	// Token: 0x0400400F RID: 16399
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_Alpha");

	// Token: 0x04004010 RID: 16400
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_PixelationTempRT");

	// Token: 0x020025A0 RID: 9632
	public enum PixelationMode
	{
		// Token: 0x0400DD88 RID: 56712
		Point,
		// Token: 0x0400DD89 RID: 56713
		CRT,
		// Token: 0x0400DD8A RID: 56714
		None = 10
	}
}
