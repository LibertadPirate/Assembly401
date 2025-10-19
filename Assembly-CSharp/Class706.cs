using System;
using System.Collections.Generic;
using GPUInstancer;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200097F RID: 2431
public class Class706
{
	// Token: 0x06004FD0 RID: 20432 RVA: 0x003C5354 File Offset: 0x003C3554
	public void Release()
	{
		if (this.CmdBufAfterTransparent != null)
		{
			this.CmdBufAfterTransparent.Release();
		}
		this.CmdBufAfterTransparent = null;
		if (this.CmdBufBeforeTransparent != null)
		{
			this.CmdBufBeforeTransparent.Release();
		}
		this.CmdBufBeforeTransparent = null;
		if (this.CmdBufCulling != null)
		{
			this.CmdBufCulling.Release();
		}
		this.CmdBufCulling = null;
		this.method_1();
		if (this._particlesRenderers != null)
		{
			for (int i = 0; i < this._particlesRenderers.Length; i++)
			{
				this._particlesRenderers[i] = null;
			}
		}
		this.ReleaseRenderTextures();
	}

	// Token: 0x06004FD1 RID: 20433 RVA: 0x001AD1AD File Offset: 0x001AB3AD
	public void method_0(ref ComputeBuffer buf)
	{
		if (buf != null)
		{
			buf.Release();
			buf = null;
		}
	}

	// Token: 0x06004FD2 RID: 20434 RVA: 0x003C53E0 File Offset: 0x003C35E0
	public void method_1()
	{
		this.method_0(ref this.InstancesIDsAfterFrustumCullingForeground);
		this.method_0(ref this.InstancesIDsAfterFrustumCullingBackground);
		this.method_0(ref this.InstancesIDsCountForeground);
		this.method_0(ref this.InstancesIDsCountBackground);
		this.method_0(ref this.OcclusionComputeGroupsCountForegroundBuffer);
		this.method_0(ref this.OcclusionComputeGroupsCountBackgroundBuffer);
		this.method_0(ref this.CameraProjViewMatrixBuffer);
		this.method_0(ref this.CameraParameters);
		this.method_0(ref this.FrustumPlanes);
		this.method_0(ref this.FrustumPNFactors);
		this.method_0(ref this.DrawArgsBufferForeground);
		this.method_0(ref this.DrawArgsBufferBackground);
		this.method_0(ref this.UnpackedOffsetsBuffer);
	}

	// Token: 0x06004FD3 RID: 20435 RVA: 0x001AD1BD File Offset: 0x001AB3BD
	public void method_2(ref RenderTexture rt)
	{
		if (rt != null)
		{
			rt.Release();
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(rt);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(rt);
			}
			rt = null;
		}
	}

	// Token: 0x06004FD4 RID: 20436 RVA: 0x003C548C File Offset: 0x003C368C
	public void ReleaseRenderTextures()
	{
		this.method_2(ref this.MomentsRT);
		this.method_2(ref this.MomentsRTBackground);
		this.method_2(ref this.MomentsRT1);
		this.method_2(ref this.MomentsRT1Background);
		this.method_2(ref this.FogAlphaRT);
		this.method_2(ref this.FogAlphaRTBackground);
		this.method_2(ref this.MomentsRT_Quarter);
		this.method_2(ref this.MomentsRT1_Quarter);
		this.method_2(ref this.TransmittanceSumRcp);
		this.method_2(ref this.TransmittanceSumRcpQuarter);
		this.method_2(ref this.TransparentOutput_Quarter);
		this.method_2(ref this.TransparentOutput_HiRes);
		this.method_2(ref this.TransparentOutput_HiResBlurBuf);
		this.method_2(ref this.TransparentOutput_QuarterBlurBuf);
		this.method_2(ref this.StubDepth);
		this.method_2(ref this.OpaqueRT);
		this.method_2(ref this.ScatterBlurBuffer0);
		this.method_2(ref this.ScatterBlurBuffer1);
		this.method_2(ref this._intermediateRT);
	}

	// Token: 0x06004FD5 RID: 20437 RVA: 0x001AD1EA File Offset: 0x001AB3EA
	public int GetCameraWidth(Camera camera)
	{
		if (!(this._ssaa != null))
		{
			return camera.pixelWidth;
		}
		return this._ssaa.GetInputWidth();
	}

	// Token: 0x06004FD6 RID: 20438 RVA: 0x001AD20C File Offset: 0x001AB40C
	public int GetCameraHeight(Camera camera)
	{
		if (!(this._ssaa != null))
		{
			return camera.pixelHeight;
		}
		return this._ssaa.GetInputHeight();
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x001AD22E File Offset: 0x001AB42E
	public bool ResolutionMismatched(Camera camera)
	{
		return this.GetCameraWidth(camera) != this.RenderTexturesWidth || this.GetCameraHeight(camera) != this.RenderTexturesHeight;
	}

	// Token: 0x06004FD8 RID: 20440 RVA: 0x001AD253 File Offset: 0x001AB453
	public bool MBOITScatter()
	{
		return !(this.MBOITScattering == null) && this.MBOITScattering.isActiveAndEnabled && !this.MBOITScattering.ThermalVisionIsEnabled;
	}

	// Token: 0x06004FD9 RID: 20441 RVA: 0x001AD282 File Offset: 0x001AB482
	public bool IsMBOITScatterToggled()
	{
		return !(this.MBOITScattering == null) && (this.MBOITScattering.isActiveAndEnabled != this._mboitScattering || this.MBOITScattering.ThermalVisionIsEnabled != this._isScatterThermalVisionIsEnabled);
	}

	// Token: 0x04004634 RID: 17972
	public CommandBuffer CmdBufCulling;

	// Token: 0x04004635 RID: 17973
	public CommandBuffer CmdBufAfterTransparent;

	// Token: 0x04004636 RID: 17974
	public CommandBuffer CmdBufBeforeTransparent;

	// Token: 0x04004637 RID: 17975
	public ComputeBuffer FrustumPlanes;

	// Token: 0x04004638 RID: 17976
	public ComputeBuffer FrustumPNFactors;

	// Token: 0x04004639 RID: 17977
	public ComputeBuffer DrawArgsBufferForeground;

	// Token: 0x0400463A RID: 17978
	public ComputeBuffer DrawArgsBufferBackground;

	// Token: 0x0400463B RID: 17979
	public ComputeBuffer InstancesIDsAfterFrustumCullingForeground;

	// Token: 0x0400463C RID: 17980
	public ComputeBuffer InstancesIDsAfterFrustumCullingBackground;

	// Token: 0x0400463D RID: 17981
	public ComputeBuffer InstancesIDsCountForeground;

	// Token: 0x0400463E RID: 17982
	public ComputeBuffer InstancesIDsCountBackground;

	// Token: 0x0400463F RID: 17983
	public ComputeBuffer OcclusionComputeGroupsCountForegroundBuffer;

	// Token: 0x04004640 RID: 17984
	public ComputeBuffer OcclusionComputeGroupsCountBackgroundBuffer;

	// Token: 0x04004641 RID: 17985
	public ComputeBuffer CameraProjViewMatrixBuffer;

	// Token: 0x04004642 RID: 17986
	public ComputeBuffer CameraParameters;

	// Token: 0x04004643 RID: 17987
	public ComputeBuffer UnpackedOffsetsBuffer;

	// Token: 0x04004644 RID: 17988
	public List<Matrix4x4> ProjViewMatrix = new List<Matrix4x4>();

	// Token: 0x04004645 RID: 17989
	public GPUInstancerHiZOcclusionGenerator HiZGenerator;

	// Token: 0x04004646 RID: 17990
	public MBOIT_Scattering MBOITScattering;

	// Token: 0x04004647 RID: 17991
	public DistantShadow DistantShadowComponent;

	// Token: 0x04004648 RID: 17992
	public RenderTexture MomentsRT;

	// Token: 0x04004649 RID: 17993
	public RenderTexture MomentsRTBackground;

	// Token: 0x0400464A RID: 17994
	public RenderTexture MomentsRT1;

	// Token: 0x0400464B RID: 17995
	public RenderTexture MomentsRT1Background;

	// Token: 0x0400464C RID: 17996
	public RenderTexture FogAlphaRT;

	// Token: 0x0400464D RID: 17997
	public RenderTexture FogAlphaRTBackground;

	// Token: 0x0400464E RID: 17998
	public RenderTexture MomentsRT_Quarter;

	// Token: 0x0400464F RID: 17999
	public RenderTexture MomentsRT1_Quarter;

	// Token: 0x04004650 RID: 18000
	public RenderTexture TransparentOutput_Quarter;

	// Token: 0x04004651 RID: 18001
	public RenderTexture TransparentOutput_QuarterBlurBuf;

	// Token: 0x04004652 RID: 18002
	public RenderTexture TransparentOutput_HiRes;

	// Token: 0x04004653 RID: 18003
	public RenderTexture TransparentOutput_HiResBlurBuf;

	// Token: 0x04004654 RID: 18004
	public RenderTexture TransmittanceSumRcp;

	// Token: 0x04004655 RID: 18005
	public RenderTexture TransmittanceSumRcpBackground;

	// Token: 0x04004656 RID: 18006
	public RenderTexture TransmittanceSumRcpQuarter;

	// Token: 0x04004657 RID: 18007
	public RenderTexture StubDepth;

	// Token: 0x04004658 RID: 18008
	public RenderTexture StubDepth_Quarter;

	// Token: 0x04004659 RID: 18009
	public RenderTexture OpaqueRT;

	// Token: 0x0400465A RID: 18010
	public RenderTexture TransparentsRT;

	// Token: 0x0400465B RID: 18011
	public RenderTexture ForegroundRT;

	// Token: 0x0400465C RID: 18012
	public RenderTexture ScatterBlurBuffer0;

	// Token: 0x0400465D RID: 18013
	public RenderTexture ScatterBlurBuffer1;

	// Token: 0x0400465E RID: 18014
	public Material WindowsMaterial;

	// Token: 0x0400465F RID: 18015
	public int RenderTexturesWidth;

	// Token: 0x04004660 RID: 18016
	public int RenderTexturesHeight;

	// Token: 0x04004661 RID: 18017
	public Vector3[] PNFactorsBuffer = new Vector3[12];

	// Token: 0x04004662 RID: 18018
	public RenderTargetIdentifier[] _oitRTIs0 = new RenderTargetIdentifier[2];

	// Token: 0x04004663 RID: 18019
	public RenderTargetIdentifier[] _oitRTIsBackground = new RenderTargetIdentifier[2];

	// Token: 0x04004664 RID: 18020
	public RenderTargetIdentifier[] _oitQuarterRTIs = new RenderTargetIdentifier[2];

	// Token: 0x04004665 RID: 18021
	public RenderTargetIdentifier _oitSumRcp;

	// Token: 0x04004666 RID: 18022
	public RenderTargetIdentifier _oitSumRcpBackground;

	// Token: 0x04004667 RID: 18023
	public RenderTargetIdentifier _oitSumRcpQuarter;

	// Token: 0x04004668 RID: 18024
	public RenderTargetIdentifier _stubDepthRTI;

	// Token: 0x04004669 RID: 18025
	public RenderTargetIdentifier _stubDepthQuarterRTI;

	// Token: 0x0400466A RID: 18026
	public RenderTargetIdentifier _opaqueRTI;

	// Token: 0x0400466B RID: 18027
	public RenderTargetIdentifier _transparentsRTI;

	// Token: 0x0400466C RID: 18028
	public RenderTargetIdentifier _foregroundMBOITResult;

	// Token: 0x0400466D RID: 18029
	public RenderTargetIdentifier _transparentOutputQuarterRTI;

	// Token: 0x0400466E RID: 18030
	public RenderTargetIdentifier _transparentOutputQuarterBlurBufRTI;

	// Token: 0x0400466F RID: 18031
	public RenderTargetIdentifier _finalOutputTarget;

	// Token: 0x04004670 RID: 18032
	public GraphicsFence _unpackedIndexesWriteFence;

	// Token: 0x04004671 RID: 18033
	public RenderTargetIdentifier[] _rtisToClear = new RenderTargetIdentifier[5];

	// Token: 0x04004672 RID: 18034
	public RenderTargetIdentifier[] _rtisToClearBackground = new RenderTargetIdentifier[5];

	// Token: 0x04004673 RID: 18035
	public RenderTargetIdentifier[] _rtisQuarterToClear = new RenderTargetIdentifier[3];

	// Token: 0x04004674 RID: 18036
	public RenderTexture _intermediateRT;

	// Token: 0x04004675 RID: 18037
	public RenderTexture _intermediateRTOut;

	// Token: 0x04004676 RID: 18038
	public RenderTargetIdentifier _intermediateRTI;

	// Token: 0x04004677 RID: 18039
	public SSAA _ssaa;

	// Token: 0x04004678 RID: 18040
	public bool _mboitScattering;

	// Token: 0x04004679 RID: 18041
	public bool _isScatterThermalVisionIsEnabled;

	// Token: 0x0400467A RID: 18042
	public bool _todScatteringEnabled;

	// Token: 0x0400467B RID: 18043
	public RenderTexture _distantShadowLowResDepth;

	// Token: 0x0400467C RID: 18044
	public Renderer[] _particlesRenderers;
}
