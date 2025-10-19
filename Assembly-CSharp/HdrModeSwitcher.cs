using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000917 RID: 2327
[RequireComponent(typeof(Camera))]
public class HdrModeSwitcher : MonoBehaviour
{
	// Token: 0x06004B7E RID: 19326 RVA: 0x001A9F6F File Offset: 0x001A816F
	public void OnPreCull()
	{
		this.cameraHDRMode_0 = ((RuntimeUtilities.defaultHDRRenderTextureFormat == RenderTextureFormat.ARGBHalf) ? CameraHDRMode.FP16 : CameraHDRMode.R11G11B10);
		this.method_0(this.HdrMode);
	}

	// Token: 0x06004B7F RID: 19327 RVA: 0x001A9F8F File Offset: 0x001A818F
	public void OnPostRender()
	{
		this.method_0(this.cameraHDRMode_0);
	}

	// Token: 0x06004B80 RID: 19328 RVA: 0x001A9F9D File Offset: 0x001A819D
	public void method_0(CameraHDRMode hdrMode)
	{
		if (hdrMode == CameraHDRMode.FP16)
		{
			RuntimeUtilities.defaultHDRRenderTextureFormat = RenderTextureFormat.ARGBHalf;
			Graphics.activeTier = GraphicsTier.Tier3;
			return;
		}
		RuntimeUtilities.defaultHDRRenderTextureFormat = RenderTextureFormat.RGB111110Float;
		Graphics.activeTier = GraphicsTier.Tier2;
	}

	// Token: 0x04004247 RID: 16967
	[SerializeField]
	private CameraHDRMode HdrMode = CameraHDRMode.FP16;

	// Token: 0x04004248 RID: 16968
	private CameraHDRMode cameraHDRMode_0;
}
