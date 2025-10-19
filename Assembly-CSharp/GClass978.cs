using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008ED RID: 2285
public class GClass978
{
	// Token: 0x17000AE2 RID: 2786
	// (get) Token: 0x060049F7 RID: 18935 RVA: 0x001A90D5 File Offset: 0x001A72D5
	// (set) Token: 0x060049F8 RID: 18936 RVA: 0x001A90DD File Offset: 0x001A72DD
	public bool IsNeedClear { get; set; }

	// Token: 0x060049F9 RID: 18937 RVA: 0x001A90E6 File Offset: 0x001A72E6
	public GClass978(ThermalVision thermalVision)
	{
		this.ThermalVision_0 = thermalVision;
	}

	// Token: 0x060049FA RID: 18938 RVA: 0x003A3918 File Offset: 0x003A1B18
	public void UpdateTexture(CommandBuffer commandBuffer, Camera camera, SSAA ssaa, RenderTargetIdentifier cameraTarget)
	{
		if (this.ThermalVision_0 == null)
		{
			return;
		}
		Material material = this.method_0();
		int num = ssaa ? ssaa.GetInputWidth() : camera.pixelWidth;
		int num2 = ssaa ? ssaa.GetInputHeight() : camera.pixelHeight;
		if (this.RenderTexture_0 == null || this.RenderTexture_0.width != num || this.RenderTexture_0.height != num2)
		{
			UnityEngine.Object.DestroyImmediate(this.RenderTexture_0);
			this.RenderTexture_0 = new RenderTexture(num, num2, 0);
			this.RenderTexture_0.name = "MotionBlur RT";
			this.RenderTexture_0.hideFlags = HideFlags.HideAndDontSave;
			commandBuffer.Blit(cameraTarget, this.RenderTexture_0);
		}
		if (this.IsNeedClear)
		{
			commandBuffer.Blit(cameraTarget, this.RenderTexture_0);
			this.IsNeedClear = false;
		}
		if (this.ThermalVision_0.MotionBlurUtilities.ExtraBlur)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(num / 4, num2 / 4, 0);
			this.RenderTexture_0.MarkRestoreExpected();
			Graphics.Blit(this.RenderTexture_0, temporary);
			Graphics.Blit(temporary, this.RenderTexture_0);
			RenderTexture.ReleaseTemporary(temporary);
		}
		this.ThermalVision_0.MotionBlurUtilities.BlurAmount = Mathf.Clamp(this.ThermalVision_0.MotionBlurUtilities.BlurAmount, 0f, 0.92f);
		material.SetTexture(GClass978.Int_0, this.RenderTexture_0);
		material.SetFloat(GClass978.Int_1, 1f - this.ThermalVision_0.MotionBlurUtilities.BlurAmount);
		this.RenderTexture_0.MarkRestoreExpected();
		commandBuffer.Blit(cameraTarget, this.RenderTexture_0, material);
		commandBuffer.Blit(this.RenderTexture_0, cameraTarget);
	}

	// Token: 0x060049FB RID: 18939 RVA: 0x001A90F5 File Offset: 0x001A72F5
	public void Dispose()
	{
		UnityEngine.Object.DestroyImmediate(this.Material_0);
		UnityEngine.Object.DestroyImmediate(this.RenderTexture_0);
	}

	// Token: 0x060049FC RID: 18940 RVA: 0x003A3AD4 File Offset: 0x003A1CD4
	public Material method_0()
	{
		if (this.Material_0 != null)
		{
			return this.Material_0;
		}
		return this.Material_0 = new Material(this.ThermalVision_0.MotionBlurUtilities.Shader);
	}

	// Token: 0x04004000 RID: 16384
	[NonSerialized]
	public ThermalVision ThermalVision_0;

	// Token: 0x04004001 RID: 16385
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04004002 RID: 16386
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x04004003 RID: 16387
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004004 RID: 16388
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_MainTex");

	// Token: 0x04004005 RID: 16389
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_AccumOrig");
}
