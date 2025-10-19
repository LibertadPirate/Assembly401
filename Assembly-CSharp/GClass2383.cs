using System;
using EFT.Rendering.Clouds;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200130D RID: 4877
public class GClass2383
{
	// Token: 0x06009CB4 RID: 40116 RVA: 0x004D7970 File Offset: 0x004D5B70
	public void CopyTo(GClass2383 other)
	{
		other.Time = this.Time;
		other.IsAnimate = this.IsAnimate;
		other.PixelCoordToViewDirMatrix = this.PixelCoordToViewDirMatrix;
		other.WorldSpaceCameraPos = this.WorldSpaceCameraPos;
		other.ViewMatrix = this.ViewMatrix;
		other.ScreenSize = this.ScreenSize;
		other.CommandBuffer = this.CommandBuffer;
		other.SunLight = this.SunLight;
		other.ColorBuffer = this.ColorBuffer;
		other.DepthBuffer = this.DepthBuffer;
		other.FrameIndex = this.FrameIndex;
		other.CloudSettings = this.CloudSettings;
		other.CubemapFace = this.CubemapFace;
		other.CloudOpacity = this.CloudOpacity;
		other.CloudAmbientProbe = this.CloudAmbientProbe;
		other.ExposureMultiplier = this.ExposureMultiplier;
	}

	// Token: 0x04007F41 RID: 32577
	public float Time;

	// Token: 0x04007F42 RID: 32578
	public bool IsAnimate = true;

	// Token: 0x04007F43 RID: 32579
	public Matrix4x4 PixelCoordToViewDirMatrix;

	// Token: 0x04007F44 RID: 32580
	public Vector3 WorldSpaceCameraPos;

	// Token: 0x04007F45 RID: 32581
	public Matrix4x4 ViewMatrix;

	// Token: 0x04007F46 RID: 32582
	public Vector4 ScreenSize;

	// Token: 0x04007F47 RID: 32583
	public CommandBuffer CommandBuffer;

	// Token: 0x04007F48 RID: 32584
	public Light SunLight;

	// Token: 0x04007F49 RID: 32585
	public RenderTargetIdentifier ColorBuffer;

	// Token: 0x04007F4A RID: 32586
	public RenderTargetIdentifier DepthBuffer;

	// Token: 0x04007F4B RID: 32587
	public RenderTargetIdentifier CloudOpacity;

	// Token: 0x04007F4C RID: 32588
	public ComputeBuffer CloudAmbientProbe;

	// Token: 0x04007F4D RID: 32589
	public int FrameIndex;

	// Token: 0x04007F4E RID: 32590
	public CloudSettings CloudSettings;

	// Token: 0x04007F4F RID: 32591
	public CubemapFace CubemapFace = CubemapFace.Unknown;

	// Token: 0x04007F50 RID: 32592
	public float ExposureMultiplier;
}
