using System;
using System.Collections.Generic;
using EFT.Rendering.Clouds;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// Token: 0x02001307 RID: 4871
public class Class1821 : GClass2384
{
	// Token: 0x17001743 RID: 5955
	// (get) Token: 0x06009C9B RID: 40091 RVA: 0x001DFD51 File Offset: 0x001DDF51
	public RenderTargetIdentifier CloudTexture
	{
		get
		{
			return this.Class1819_0.cloudTextureRT;
		}
	}

	// Token: 0x06009C9C RID: 40092 RVA: 0x004D7188 File Offset: 0x004D5388
	public override void Build()
	{
		this.Material_0 = GClass2385.CreateEngineMaterial(CloudDataDefaultResources.Instance.CloudLayerPS);
		this.Material_0.renderQueue = 3000;
		Class1821.ComputeShader_0 = CloudDataDefaultResources.Instance.BakeCloudTextureCs;
		Class1821.Int_5 = Class1821.ComputeShader_0.FindKernel("BakeCloudTexture");
		Class1821.ComputeShader_1 = CloudDataDefaultResources.Instance.BakeCloudShadowsCs;
		Class1821.Int_6 = Class1821.ComputeShader_1.FindKernel("BakeCloudShadows");
	}

	// Token: 0x06009C9D RID: 40093 RVA: 0x001DFD63 File Offset: 0x001DDF63
	public override void Cleanup()
	{
		GClass2385.SafeDestroy(this.Material_0);
		if (this.Class1819_0 != null)
		{
			Class1821.Class1817_0.Release(this.Int_0);
			this.Int_0 = 0;
			this.Class1819_0 = null;
		}
		this.Reset();
	}

	// Token: 0x06009C9E RID: 40094 RVA: 0x004D7200 File Offset: 0x004D5400
	public bool method_0(CloudLayer cloudLayer, Light sunLight)
	{
		int num = cloudLayer.method_0(sunLight);
		if (num != this.Int_0)
		{
			Class1821.Class1817_0.Release(this.Int_0);
			this.Class1819_0 = Class1821.Class1817_0.Get(cloudLayer, num);
			this.Int_0 = num;
			return true;
		}
		return false;
	}

	// Token: 0x06009C9F RID: 40095 RVA: 0x001DFD9C File Offset: 0x001DDF9C
	public override bool vmethod_0(GClass2383 builtinParams)
	{
		return this.Struct576_0.NeedUpdate(builtinParams.FrameIndex) && this.method_0(builtinParams.CloudSettings as CloudLayer, builtinParams.SunLight);
	}

	// Token: 0x06009CA0 RID: 40096 RVA: 0x001DFDCA File Offset: 0x001DDFCA
	public void Reset()
	{
		this.Struct576_0.Reset();
		this.Struct576_1.Reset();
		this.Struct576_2.Reset();
	}

	// Token: 0x06009CA1 RID: 40097 RVA: 0x004D724C File Offset: 0x004D544C
	public override bool GetSunLightCookieParameters(CloudSettings settings, GClass2383 parameters, out GStruct292 cookieParams)
	{
		cookieParams = default(GStruct292);
		CloudLayer cloudLayer = (CloudLayer)settings;
		if (cloudLayer.Boolean_0)
		{
			Class1821.Class1819 class1819_ = this.Class1819_0;
			cookieParams.Texture = ((class1819_ != null) ? class1819_.cloudShadowsRT : null);
			cookieParams.Size = new Vector2(cloudLayer.ShadowSize, cloudLayer.ShadowSize);
			return true;
		}
		return false;
	}

	// Token: 0x06009CA2 RID: 40098 RVA: 0x004D72A4 File Offset: 0x004D54A4
	public override void RenderSunLightCookie(GStruct291 builtinParams)
	{
		CloudLayer cloudLayer = (CloudLayer)builtinParams.CloudSettings;
		Light sunLight = builtinParams.SunLight;
		CommandBuffer commandBuffer = builtinParams.CommandBuffer;
		if (this.Struct576_1.NeedUpdate(builtinParams.FrameIndex))
		{
			this.Class1819_0.BakeCloudShadows(cloudLayer, sunLight, commandBuffer);
		}
	}

	// Token: 0x06009CA3 RID: 40099 RVA: 0x001DFDED File Offset: 0x001DDFED
	public bool UpdateTexture(GStruct291 parameters)
	{
		return this.UpdateTexture(parameters.CloudSettings as CloudLayer, parameters.SunLight, parameters.CommandBuffer, parameters.FrameIndex);
	}

	// Token: 0x06009CA4 RID: 40100 RVA: 0x004D72EC File Offset: 0x004D54EC
	public bool UpdateTexture(GClass2383 parameters)
	{
		CloudLayer settings = (CloudLayer)parameters.CloudSettings;
		Light sunLight = parameters.SunLight;
		CommandBuffer commandBuffer = parameters.CommandBuffer;
		return this.UpdateTexture(settings, sunLight, commandBuffer, parameters.FrameIndex);
	}

	// Token: 0x06009CA5 RID: 40101 RVA: 0x001DFE12 File Offset: 0x001DE012
	public bool UpdateTexture(CloudLayer settings, Light sunLight, CommandBuffer cmd, int frameIndex)
	{
		return this.Struct576_2.NeedUpdate(frameIndex) && this.Class1819_0.InitIfNeeded(settings, sunLight, cmd);
	}

	// Token: 0x06009CA6 RID: 40102 RVA: 0x004D7324 File Offset: 0x004D5524
	public override void RenderClouds(GClass2383 builtinParams, bool renderForCubemap)
	{
		CommandBuffer commandBuffer = builtinParams.CommandBuffer;
		CloudLayer cloudLayer = builtinParams.CloudSettings as CloudLayer;
		if (cloudLayer == null)
		{
			throw new InvalidCastException(string.Format("Expected {0} but actual is {1}", typeof(CloudLayer), builtinParams.CloudSettings.GetType()));
		}
		if (cloudLayer.Opacity == 0f)
		{
			return;
		}
		float num = builtinParams.IsAnimate ? (builtinParams.Time - this.Float_0) : 0f;
		this.Float_0 = builtinParams.Time;
		this.Material_0.SetTexture(Class1821.Int_1, this.Class1819_0.cloudTextureRT);
		Vector4 value = cloudLayer.LayerA.method_0();
		value.w = cloudLayer.Opacity;
		this.Material_0.SetVector(Class1820._FlowmapParam, value);
		cloudLayer.LayerA.ScrollFactor += cloudLayer.LayerA.ScrollSpeed * num * 0.277778f;
		Color b = Color.black;
		if (builtinParams.SunLight != null)
		{
			this.Material_0.SetVector(Class1820._SunDirection, -builtinParams.SunLight.transform.forward);
			b = GClass2385.EvaluateLightColor(builtinParams.SunLight);
		}
		Vector4 value2 = cloudLayer.LayerA.Color_0 * b;
		value2.w = cloudLayer.LayerA.Altitude;
		this.Material_0.SetVector(Class1820._Params1, value2);
		Vector4 value3 = new Vector4(cloudLayer.LayerA.AmbientProbeDimmer, 0f, 0f, 0f);
		this.Material_0.SetVector(Class1820._Params2, value3);
		this.Material_0.SetBuffer(Class1821.Int_4, builtinParams.CloudAmbientProbe);
		commandBuffer.SetGlobalVector(Class1820._PlanetCenterRadius, cloudLayer.PlanetCenterRadius);
		commandBuffer.SetGlobalFloat(Class1820._ExposureMultiplier, builtinParams.ExposureMultiplier);
		this.MaterialPropertyBlock_0.SetMatrix(Class1820._PixelCoordToViewDirWS, builtinParams.PixelCoordToViewDirMatrix);
		if (renderForCubemap)
		{
			GClass2385.SetRenderTarget(commandBuffer, builtinParams.ColorBuffer, 0, builtinParams.CubemapFace, -1);
			GClass2385.DrawFullScreen(commandBuffer, this.Material_0, this.MaterialPropertyBlock_0, 0);
			return;
		}
		GClass2385.SetKeyword(this.Material_0, "CLOUD_RENDER_OPACITY_MRT", builtinParams.CloudOpacity != default(RenderTargetIdentifier));
		if (builtinParams.DepthBuffer == default(RenderTargetIdentifier))
		{
			if (builtinParams.CloudOpacity == default(RenderTargetIdentifier))
			{
				GClass2385.SetRenderTarget(commandBuffer, builtinParams.ColorBuffer, 0, CubemapFace.Unknown, -1);
			}
			else
			{
				RenderTargetIdentifier[] rtColor = new RenderTargetIdentifier[]
				{
					builtinParams.ColorBuffer,
					builtinParams.CloudOpacity
				};
				GClass2385.SetRenderTarget(commandBuffer, rtColor, default(RenderTargetIdentifier), 0, CubemapFace.Unknown, -1);
			}
		}
		else if (builtinParams.CloudOpacity == default(RenderTargetIdentifier))
		{
			GClass2385.SetRenderTarget(commandBuffer, builtinParams.ColorBuffer, builtinParams.DepthBuffer, 0, CubemapFace.Unknown, -1);
		}
		else
		{
			this.MRTToRenderCloudOcclusion[0] = builtinParams.ColorBuffer;
			this.MRTToRenderCloudOcclusion[1] = builtinParams.CloudOpacity;
			GClass2385.SetRenderTarget(commandBuffer, this.MRTToRenderCloudOcclusion, builtinParams.DepthBuffer, 0, CubemapFace.Unknown, -1);
		}
		GClass2385.DrawFullScreen(commandBuffer, this.Material_0, this.MaterialPropertyBlock_0, 1);
	}

	// Token: 0x04007F17 RID: 32535
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04007F18 RID: 32536
	[NonSerialized]
	public MaterialPropertyBlock MaterialPropertyBlock_0 = new MaterialPropertyBlock();

	// Token: 0x04007F19 RID: 32537
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007F1A RID: 32538
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007F1B RID: 32539
	[NonSerialized]
	public Class1821.Struct576 Struct576_0 = Class1821.Struct576.Default;

	// Token: 0x04007F1C RID: 32540
	[NonSerialized]
	public Class1821.Struct576 Struct576_1 = Class1821.Struct576.Default;

	// Token: 0x04007F1D RID: 32541
	[NonSerialized]
	public Class1821.Struct576 Struct576_2 = Class1821.Struct576.Default;

	// Token: 0x04007F1E RID: 32542
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_CloudTexture");

	// Token: 0x04007F1F RID: 32543
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_CloudShadows");

	// Token: 0x04007F20 RID: 32544
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_CloudMapA");

	// Token: 0x04007F21 RID: 32545
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_AmbientProbeBuffer");

	// Token: 0x04007F22 RID: 32546
	[NonSerialized]
	public static ComputeShader ComputeShader_0;

	// Token: 0x04007F23 RID: 32547
	[NonSerialized]
	public static ComputeShader ComputeShader_1;

	// Token: 0x04007F24 RID: 32548
	[NonSerialized]
	public static int Int_5;

	// Token: 0x04007F25 RID: 32549
	[NonSerialized]
	public static int Int_6;

	// Token: 0x04007F26 RID: 32550
	public readonly RenderTargetIdentifier[] MRTToRenderCloudOcclusion = new RenderTargetIdentifier[2];

	// Token: 0x04007F27 RID: 32551
	[NonSerialized]
	public static Class1821.Class1817 Class1817_0 = new Class1821.Class1817();

	// Token: 0x04007F28 RID: 32552
	[NonSerialized]
	public Class1821.Class1819 Class1819_0;

	// Token: 0x02002CB9 RID: 11449
	public struct Struct576
	{
		// Token: 0x060131AD RID: 78253 RVA: 0x0024793A File Offset: 0x00245B3A
		public bool NeedUpdate(int currentFrame)
		{
			if (this.Int_0 < currentFrame)
			{
				this.Int_0 = currentFrame;
				return true;
			}
			return false;
		}

		// Token: 0x060131AE RID: 78254 RVA: 0x0024794F File Offset: 0x00245B4F
		public void Reset()
		{
			this.Int_0 = -1;
		}

		// Token: 0x0400FB68 RID: 64360
		public static readonly Class1821.Struct576 Default = new Class1821.Struct576
		{
			Int_0 = -1
		};

		// Token: 0x0400FB69 RID: 64361
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x02002CBA RID: 11450
	public class Class1817
	{
		// Token: 0x060131B0 RID: 78256 RVA: 0x006B2C5C File Offset: 0x006B0E5C
		public Class1821.Class1819 Get(CloudLayer cloudLayer, int currentHash)
		{
			Class1821.Class1817.Class1818 @class;
			if (this.Dictionary_0.TryGetValue(currentHash, out @class))
			{
				@class.refCount++;
				return @class.data;
			}
			@class = this.Gclass2386_0.Get();
			@class.refCount = 1;
			@class.data.Allocate(cloudLayer);
			this.Dictionary_0.Add(currentHash, @class);
			return @class.data;
		}

		// Token: 0x060131B1 RID: 78257 RVA: 0x006B2CC0 File Offset: 0x006B0EC0
		public void Release(int hash)
		{
			Class1821.Class1817.Class1818 @class;
			if (this.Dictionary_0.TryGetValue(hash, out @class))
			{
				@class.refCount--;
				if (@class.refCount == 0)
				{
					@class.data.Release();
					this.Dictionary_0.Remove(hash);
					this.Gclass2386_0.Release(@class);
				}
			}
		}

		// Token: 0x0400FB6A RID: 64362
		[NonSerialized]
		public GClass2385.GClass2386<Class1821.Class1817.Class1818> Gclass2386_0 = new GClass2385.GClass2386<Class1821.Class1817.Class1818>(null, null, 10);

		// Token: 0x0400FB6B RID: 64363
		[NonSerialized]
		public Dictionary<int, Class1821.Class1817.Class1818> Dictionary_0 = new Dictionary<int, Class1821.Class1817.Class1818>();

		// Token: 0x02003A7B RID: 14971
		public class Class1818
		{
			// Token: 0x04012B39 RID: 76601
			public int refCount;

			// Token: 0x04012B3A RID: 76602
			public readonly Class1821.Class1819 data = new Class1821.Class1819();
		}
	}

	// Token: 0x02002CBB RID: 11451
	public class Class1819
	{
		// Token: 0x060131B3 RID: 78259 RVA: 0x006B2D18 File Offset: 0x006B0F18
		public void Allocate(CloudLayer cloudLayer)
		{
			this.Bool_0 = false;
			this.Int_0 = (int)cloudLayer.Resolution;
			this.Int_1 = this.Int_0 / 2;
			if (!Class1821.Class1819.Struct577_0.TryGet(this.Int_0, this.Int_1, ref this.cloudTextureRT))
			{
				RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(this.Int_0, this.Int_1)
				{
					enableRandomWrite = true,
					useMipMap = false,
					autoGenerateMips = false,
					sRGB = false,
					graphicsFormat = GraphicsFormat.R16G16_SFloat
				};
				RenderTextureDescriptor desc = renderTextureDescriptor;
				this.cloudTextureRT = RenderTexture.GetTemporary(desc);
				this.cloudTextureRT.wrapMode = TextureWrapMode.Repeat;
				this.cloudTextureRT.filterMode = FilterMode.Bilinear;
				this.cloudTextureRT.name = "Cloud Texture";
				this.cloudTextureRT.Create();
			}
			this.cloudShadowsRT = null;
			this.Int_2 = (int)cloudLayer.ShadowResolution;
			if (cloudLayer.Boolean_0 && !Class1821.Class1819.Struct577_1.TryGet(this.Int_2, this.Int_2, ref this.cloudShadowsRT))
			{
				RenderTextureDescriptor renderTextureDescriptor = new RenderTextureDescriptor(this.Int_2, this.Int_2)
				{
					colorFormat = RenderTextureFormat.DefaultHDR,
					dimension = TextureDimension.Tex2D,
					enableRandomWrite = true,
					useMipMap = false,
					autoGenerateMips = false,
					sRGB = false
				};
				RenderTextureDescriptor desc2 = renderTextureDescriptor;
				this.cloudShadowsRT = RenderTexture.GetTemporary(desc2);
				this.cloudShadowsRT.wrapMode = TextureWrapMode.Repeat;
				this.cloudShadowsRT.filterMode = FilterMode.Bilinear;
				this.cloudShadowsRT.name = "Cloud Shadows";
				this.cloudShadowsRT.Create();
			}
		}

		// Token: 0x060131B4 RID: 78260 RVA: 0x0024797A File Offset: 0x00245B7A
		public void Release()
		{
			Class1821.Class1819.Struct577_0.Cache(this.Int_1, this.Int_1, this.cloudTextureRT);
			Class1821.Class1819.Struct577_1.Cache(this.Int_2, this.Int_2, this.cloudShadowsRT);
		}

		// Token: 0x060131B5 RID: 78261 RVA: 0x006B2EA8 File Offset: 0x006B10A8
		public bool InitIfNeeded(CloudLayer cloudLayer, Light sunLight, CommandBuffer cmd)
		{
			Vector4 val = (sunLight == null) ? Vector3.zero : (-sunLight.transform.forward);
			val.w = cloudLayer.PlanetCenterRadius.w;
			cmd.SetComputeVectorParam(Class1821.ComputeShader_0, Class1820._Params, val);
			cmd.SetComputeTextureParam(Class1821.ComputeShader_0, Class1821.Int_5, Class1821.Int_1, this.cloudTextureRT);
			cmd.SetComputeTextureParam(Class1821.ComputeShader_0, Class1821.Int_5, Class1821.Int_3, cloudLayer.LayerA.CloudTexture);
			ValueTuple<Vector4, Vector4> valueTuple = cloudLayer.LayerA.method_1();
			cmd.SetComputeVectorParam(Class1821.ComputeShader_0, Class1820._Params1, valueTuple.Item1);
			cmd.SetComputeVectorParam(Class1821.ComputeShader_0, Class1820._Params2, valueTuple.Item2);
			cmd.SetComputeFloatParam(Class1821.ComputeShader_0, Class1820._Resolution, 1f / (float)this.Int_0);
			int threadGroupsX = (this.Int_0 + 7) / 8;
			int threadGroupsY = (this.Int_1 + 7) / 8;
			cmd.DispatchCompute(Class1821.ComputeShader_0, Class1821.Int_5, threadGroupsX, threadGroupsY, 1);
			this.Bool_0 = true;
			return true;
		}

		// Token: 0x060131B6 RID: 78262 RVA: 0x006B2FCC File Offset: 0x006B11CC
		public void BakeCloudShadows(CloudLayer cloudLayer, Light sunLight, CommandBuffer cmd)
		{
			Vector4 val = cloudLayer.ShadowTint;
			val.w = cloudLayer.ShadowMultiplier / 8f;
			cmd.SetComputeFloatParam(Class1821.ComputeShader_1, Class1820._Resolution, 1f / (float)this.Int_2);
			cmd.SetComputeVectorParam(Class1821.ComputeShader_1, Class1820._Params, val);
			cmd.SetComputeTextureParam(Class1821.ComputeShader_1, Class1821.Int_6, Class1821.Int_1, this.cloudTextureRT);
			cmd.SetComputeTextureParam(Class1821.ComputeShader_1, Class1821.Int_6, Class1821.Int_2, this.cloudShadowsRT);
			Vector4 val2 = cloudLayer.LayerA.method_0();
			val2.w = cloudLayer.Opacity;
			cmd.SetComputeVectorParam(Class1821.ComputeShader_1, Class1820._FlowmapParam, val2);
			Vector4 val3 = sunLight.transform.right;
			val3.w = cloudLayer.LayerA.Altitude;
			cmd.SetComputeVectorParam(Class1821.ComputeShader_1, Class1820._Params1, val3);
			cmd.SetComputeVectorParam(Class1821.ComputeShader_1, Class1820._Params3, sunLight.transform.up);
			cmd.SetComputeVectorParam(Class1821.ComputeShader_1, Class1820._SunDirection, -sunLight.transform.forward);
			cmd.SetComputeVectorParam(Class1821.ComputeShader_1, Class1820._PlanetCenterRadius, cloudLayer.PlanetCenterRadius);
			int threadGroupsX = (this.Int_2 + 7) / 8;
			int threadGroupsY = (this.Int_2 + 7) / 8;
			cmd.DispatchCompute(Class1821.ComputeShader_1, Class1821.Int_6, threadGroupsX, threadGroupsY, 1);
			this.cloudShadowsRT.IncrementUpdateCount();
		}

		// Token: 0x0400FB6C RID: 64364
		[NonSerialized]
		public static Class1821.Class1819.Struct577 Struct577_0;

		// Token: 0x0400FB6D RID: 64365
		[NonSerialized]
		public static Class1821.Class1819.Struct577 Struct577_1;

		// Token: 0x0400FB6E RID: 64366
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400FB6F RID: 64367
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400FB70 RID: 64368
		[NonSerialized]
		public int Int_1;

		// Token: 0x0400FB71 RID: 64369
		[NonSerialized]
		public int Int_2;

		// Token: 0x0400FB72 RID: 64370
		public RenderTexture cloudTextureRT;

		// Token: 0x0400FB73 RID: 64371
		public RenderTexture cloudShadowsRT;

		// Token: 0x02003A7C RID: 14972
		public struct Struct577
		{
			// Token: 0x060160D7 RID: 90327 RVA: 0x002691A5 File Offset: 0x002673A5
			public bool TryGet(int textureWidth, int textureHeight, ref RenderTexture texture)
			{
				if (!(this.RenderTexture_0 == null) && textureWidth == this.Int_0)
				{
					if (textureHeight == this.Int_1)
					{
						texture = this.RenderTexture_0;
						this.RenderTexture_0 = null;
						return true;
					}
				}
				return false;
			}

			// Token: 0x060160D8 RID: 90328 RVA: 0x002691DB File Offset: 0x002673DB
			public void Cache(int textureWidth, int textureHeight, RenderTexture texture)
			{
				if (texture == null)
				{
					return;
				}
				if (this.RenderTexture_0 != null)
				{
					RenderTexture.ReleaseTemporary(this.RenderTexture_0);
				}
				this.Int_0 = textureWidth;
				this.Int_1 = textureHeight;
				this.RenderTexture_0 = texture;
			}

			// Token: 0x04012B3B RID: 76603
			[NonSerialized]
			public int Int_0;

			// Token: 0x04012B3C RID: 76604
			[NonSerialized]
			public int Int_1;

			// Token: 0x04012B3D RID: 76605
			[NonSerialized]
			public RenderTexture RenderTexture_0;
		}
	}
}
