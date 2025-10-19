using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200092D RID: 2349
public struct Struct160
{
	// Token: 0x06004C15 RID: 19477 RVA: 0x003B0004 File Offset: 0x003AE204
	public static Struct160 smethod_0(int width, int height, bool allowHDR)
	{
		RenderTexture renderTexture_ = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
		{
			name = "SnowShadowMap"
		};
		RenderTexture renderTexture_2 = new RenderTexture(width, height, 0, RenderTextureFormat.RFloat)
		{
			name = "DisableSnowMask",
			enableRandomWrite = true
		};
		return new Struct160
		{
			RenderTexture_0 = renderTexture_,
			RenderTexture_1 = renderTexture_2,
			RenderTargetIdentifier_0 = new RenderTargetIdentifier[]
			{
				BuiltinRenderTextureType.GBuffer0,
				BuiltinRenderTextureType.GBuffer1,
				BuiltinRenderTextureType.GBuffer2,
				allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3,
				SnowWetRenderer._wetOffMask
			}
		};
	}

	// Token: 0x06004C16 RID: 19478 RVA: 0x001AA853 File Offset: 0x001A8A53
	public static void smethod_1(in Struct160 rendererData)
	{
		rendererData.RenderTexture_0.Release();
		GClass972.SafeDestroy(rendererData.RenderTexture_0);
		rendererData.RenderTexture_1.Release();
		GClass972.SafeDestroy(rendererData.RenderTexture_1);
	}

	// Token: 0x04004341 RID: 17217
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x04004342 RID: 17218
	[NonSerialized]
	public RenderTexture RenderTexture_1;

	// Token: 0x04004343 RID: 17219
	[NonSerialized]
	public RenderTargetIdentifier[] RenderTargetIdentifier_0;
}
