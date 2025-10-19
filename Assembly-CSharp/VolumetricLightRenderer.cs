using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000902 RID: 2306
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class VolumetricLightRenderer : MonoBehaviour
{
	// Token: 0x17000AEC RID: 2796
	// (get) Token: 0x06004A93 RID: 19091 RVA: 0x001A9674 File Offset: 0x001A7874
	public CommandBuffer GlobalCommandBuffer
	{
		get
		{
			return this.commandBuffer_0;
		}
	}

	// Token: 0x17000AED RID: 2797
	// (get) Token: 0x06004A94 RID: 19092 RVA: 0x001A967C File Offset: 0x001A787C
	public List<VolumetricLight> Lights
	{
		get
		{
			return VolumetricLightRenderer.list_0;
		}
	}

	// Token: 0x06004A95 RID: 19093 RVA: 0x001A9683 File Offset: 0x001A7883
	public static void AddLight(VolumetricLight light)
	{
		if (!VolumetricLightRenderer.list_0.Contains(light))
		{
			VolumetricLightRenderer.list_0.Add(light);
		}
	}

	// Token: 0x06004A96 RID: 19094 RVA: 0x001A969D File Offset: 0x001A789D
	public static void RemoveLight(VolumetricLight light)
	{
		VolumetricLightRenderer.list_0.Remove(light);
	}

	// Token: 0x06004A97 RID: 19095 RVA: 0x001A96AB File Offset: 0x001A78AB
	public static Material GetLightMaterial()
	{
		return VolumetricLightRenderer.material_0;
	}

	// Token: 0x06004A98 RID: 19096 RVA: 0x001A96B2 File Offset: 0x001A78B2
	public static Mesh GetPointLightMesh()
	{
		return VolumetricLightRenderer.mesh_0;
	}

	// Token: 0x06004A99 RID: 19097 RVA: 0x001A96B9 File Offset: 0x001A78B9
	public static Mesh GetSpotLightMesh()
	{
		return VolumetricLightRenderer.mesh_1;
	}

	// Token: 0x06004A9A RID: 19098 RVA: 0x003A8450 File Offset: 0x003A6650
	public RenderTexture GetVolumeLightBuffer()
	{
		VolumetricLightRenderer.VolumtericResolution resolution = this.Resolution;
		if (resolution == VolumetricLightRenderer.VolumtericResolution.Half)
		{
			return this.renderTexture_1;
		}
		if (resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
		{
			return this.renderTexture_2;
		}
		return this.renderTexture_0;
	}

	// Token: 0x06004A9B RID: 19099 RVA: 0x003A8480 File Offset: 0x003A6680
	public RenderTexture GetVolumeLightDepthBuffer()
	{
		VolumetricLightRenderer.VolumtericResolution resolution = this.Resolution;
		if (resolution == VolumetricLightRenderer.VolumtericResolution.Half)
		{
			return this.renderTexture_3;
		}
		if (resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
		{
			return this.renderTexture_4;
		}
		return null;
	}

	// Token: 0x06004A9C RID: 19100 RVA: 0x001A96C0 File Offset: 0x001A78C0
	public static Texture GetDefaultSpotCookie()
	{
		return VolumetricLightRenderer.texture_0;
	}

	// Token: 0x06004A9D RID: 19101 RVA: 0x003A84AC File Offset: 0x003A66AC
	public void Awake()
	{
		SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
		if (instance != null && !instance.Graphics.Settings.VolumetricLight.Value && Application.isPlaying)
		{
			GClass972.SafeDestroy(this);
			return;
		}
		if (this.camera_0 == null)
		{
			this.camera_0 = base.GetComponent<Camera>();
		}
		this.ssaa_0 = base.GetComponent<SSAA>();
		if (this.camera_0.actualRenderingPath == RenderingPath.Forward)
		{
			this.camera_0.depthTextureMode = DepthTextureMode.Depth;
		}
		this.volumtericResolution_0 = this.Resolution;
		Shader shader = GClass872.Find("Hidden/BlitAdd");
		this.material_1 = new Material(shader);
		shader = GClass872.Find("Hidden/BilateralBlur");
		this.material_2 = new Material(shader);
		this.commandBuffer_0 = new CommandBuffer
		{
			name = "PreLight"
		};
		this.commandBuffer_1 = new CommandBuffer
		{
			name = "PostRender Volumetric Lights"
		};
		if (VolumetricLightRenderer.mesh_0 == null)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			VolumetricLightRenderer.mesh_0 = gameObject.GetComponent<MeshFilter>().sharedMesh;
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		if (VolumetricLightRenderer.mesh_1 == null)
		{
			VolumetricLightRenderer.mesh_1 = this.method_9();
		}
		if (VolumetricLightRenderer.material_0 == null)
		{
			shader = GClass872.Find("Sandbox/VolumetricLight");
			VolumetricLightRenderer.material_0 = new Material(shader);
		}
		if (VolumetricLightRenderer.texture_0 == null)
		{
			VolumetricLightRenderer.texture_0 = this.DefaultSpotCookie;
		}
		VolumetricLightRenderer.list_0.Clear();
		int opticRenderResolution = CameraClass.Instance.OpticCameraManager.OpticRenderResolution;
		this.method_0(opticRenderResolution);
		this.method_7();
		this.method_8();
		if (this.IsOptic)
		{
			this.method_1();
		}
		else
		{
			this.method_2();
		}
		this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_0);
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_0);
		this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, this.commandBuffer_1);
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeImageEffects, this.commandBuffer_1);
	}

	// Token: 0x06004A9E RID: 19102 RVA: 0x003A869C File Offset: 0x003A689C
	public void method_0(int opticResolution)
	{
		if (VolumetricLightRenderer.bool_0)
		{
			return;
		}
		VolumetricLightRenderer.int_0 = opticResolution;
		RenderTextureFormat format = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat) ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32;
		if (VolumetricLightRenderer.renderTexture_5 != null)
		{
			VolumetricLightRenderer.renderTexture_5.Release();
			GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_5);
			VolumetricLightRenderer.renderTexture_5 = null;
		}
		VolumetricLightRenderer.renderTexture_5 = new RenderTexture(opticResolution, opticResolution, 0, format)
		{
			name = "OpticVolumeLightBuffer",
			filterMode = FilterMode.Bilinear
		};
		if (this.Resolution == VolumetricLightRenderer.VolumtericResolution.Half || this.Resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
		{
			RenderTextureFormat format2 = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat) ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32;
			if (VolumetricLightRenderer.renderTexture_6 != null)
			{
				VolumetricLightRenderer.renderTexture_6.Release();
				GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_6);
				VolumetricLightRenderer.renderTexture_6 = null;
			}
			VolumetricLightRenderer.renderTexture_6 = new RenderTexture(opticResolution / 2, opticResolution / 2, 0, format2)
			{
				name = "OpticVolumeLightBufferHalf",
				filterMode = FilterMode.Bilinear
			};
			RenderTextureFormat format3 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf) ? RenderTextureFormat.RHalf : RenderTextureFormat.ARGB32;
			if (VolumetricLightRenderer.renderTexture_7 != null)
			{
				VolumetricLightRenderer.renderTexture_7.Release();
				GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_7);
				VolumetricLightRenderer.renderTexture_7 = null;
			}
			VolumetricLightRenderer.renderTexture_7 = new RenderTexture(opticResolution / 2, opticResolution / 2, 0, format3)
			{
				name = "OpticVolumeLightHalfDepth",
				filterMode = FilterMode.Point
			};
			VolumetricLightRenderer.renderTexture_7.Create();
			RenderTextureFormat format4 = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat) ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32;
			if (VolumetricLightRenderer.renderTexture_8 != null)
			{
				VolumetricLightRenderer.renderTexture_8.Release();
				GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_8);
				VolumetricLightRenderer.renderTexture_8 = null;
			}
			VolumetricLightRenderer.renderTexture_8 = new RenderTexture(opticResolution / 4, opticResolution / 4, 0, format4)
			{
				name = "OpticVolumeLightBufferQuarter",
				filterMode = FilterMode.Bilinear
			};
			RenderTextureFormat format5 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf) ? RenderTextureFormat.RHalf : RenderTextureFormat.ARGB32;
			if (VolumetricLightRenderer.renderTexture_9 != null)
			{
				VolumetricLightRenderer.renderTexture_9.Release();
				GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_9);
				VolumetricLightRenderer.renderTexture_9 = null;
			}
			VolumetricLightRenderer.renderTexture_9 = new RenderTexture(opticResolution / 4, opticResolution / 4, 0, format5)
			{
				name = "OpticVolumeLightQuarterDepth",
				filterMode = FilterMode.Point
			};
			VolumetricLightRenderer.renderTexture_9.Create();
		}
		VolumetricLightRenderer.bool_0 = true;
	}

	// Token: 0x06004A9F RID: 19103 RVA: 0x001A96C7 File Offset: 0x001A78C7
	public void method_1()
	{
		this.renderTexture_0 = VolumetricLightRenderer.renderTexture_5;
		this.renderTexture_1 = VolumetricLightRenderer.renderTexture_6;
		this.renderTexture_3 = VolumetricLightRenderer.renderTexture_7;
		this.renderTexture_2 = VolumetricLightRenderer.renderTexture_8;
		this.renderTexture_4 = VolumetricLightRenderer.renderTexture_9;
	}

	// Token: 0x06004AA0 RID: 19104 RVA: 0x003A88BC File Offset: 0x003A6ABC
	public void method_2()
	{
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : this.camera_0.pixelWidth;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : this.camera_0.pixelHeight;
		num = ((num > 0) ? num : this.camera_0.pixelWidth);
		num2 = ((num2 > 0) ? num2 : this.camera_0.pixelHeight);
		if (this.renderTexture_0 != null)
		{
			this.renderTexture_0.Release();
			GClass972.SafeDestroy(this.renderTexture_0);
			this.renderTexture_0 = null;
		}
		RenderTextureFormat format = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat) ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32;
		this.renderTexture_0 = new RenderTexture(num, num2, 0, format)
		{
			name = "VolumeLightBuffer",
			filterMode = FilterMode.Bilinear
		};
		if (this.renderTexture_3 != null)
		{
			this.renderTexture_3.Release();
			GClass972.SafeDestroy(this.renderTexture_3);
			this.renderTexture_3 = null;
		}
		if (this.renderTexture_1 != null)
		{
			this.renderTexture_1.Release();
			GClass972.SafeDestroy(this.renderTexture_1);
			this.renderTexture_1 = null;
		}
		if (this.Resolution == VolumetricLightRenderer.VolumtericResolution.Half || this.Resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
		{
			RenderTextureFormat format2 = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat) ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32;
			this.renderTexture_1 = new RenderTexture(num / 2, num2 / 2, 0, format2)
			{
				name = "VolumeLightBufferHalf",
				filterMode = FilterMode.Bilinear
			};
			RenderTextureFormat format3 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf) ? RenderTextureFormat.RHalf : RenderTextureFormat.ARGB32;
			this.renderTexture_3 = new RenderTexture(num / 2, num2 / 2, 0, format3)
			{
				name = "VolumeLightHalfDepth",
				filterMode = FilterMode.Point
			};
			this.renderTexture_3.Create();
		}
		if (this.renderTexture_2 != null)
		{
			this.renderTexture_2.Release();
			GClass972.SafeDestroy(this.renderTexture_2);
			this.renderTexture_2 = null;
		}
		if (this.renderTexture_4 != null)
		{
			this.renderTexture_4.Release();
			GClass972.SafeDestroy(this.renderTexture_4);
			this.renderTexture_4 = null;
		}
		if (this.Resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
		{
			RenderTextureFormat format4 = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat) ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32;
			this.renderTexture_2 = new RenderTexture(num / 4, num2 / 4, 0, format4)
			{
				name = "VolumeLightBufferQuarter",
				filterMode = FilterMode.Bilinear
			};
			RenderTextureFormat format5 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RHalf) ? RenderTextureFormat.RHalf : RenderTextureFormat.ARGB32;
			this.renderTexture_4 = new RenderTexture(num / 4, num2 / 4, 0, format5)
			{
				name = "VolumeLightQuarterDepth",
				filterMode = FilterMode.Point
			};
			this.renderTexture_4.Create();
		}
	}

	// Token: 0x06004AA1 RID: 19105 RVA: 0x003A8B60 File Offset: 0x003A6D60
	public void OnPreRender()
	{
		if (this.camera_0 == null)
		{
			return;
		}
		this.method_3();
		this.matrix4x4_1 = Matrix4x4.Perspective(this.camera_0.fieldOfView, this.camera_0.aspect, 0.01f, this.camera_0.farClipPlane);
		this.matrix4x4_1 = GL.GetGPUProjectionMatrix(this.matrix4x4_1, true);
		this.matrix4x4_0 = this.matrix4x4_1 * this.camera_0.worldToCameraMatrix;
		this.method_4();
		this.method_6();
		foreach (VolumetricLight volumetricLight in VolumetricLightRenderer.list_0)
		{
			volumetricLight.VolumetricLightPreRender(this, this.matrix4x4_0);
		}
		this.commandBuffer_0.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
		this.method_5();
	}

	// Token: 0x06004AA2 RID: 19106 RVA: 0x003A8C54 File Offset: 0x003A6E54
	public void method_3()
	{
		if (this.IsOptic)
		{
			int opticRenderResolution = CameraClass.Instance.OpticCameraManager.OpticRenderResolution;
			if (VolumetricLightRenderer.int_0 != opticRenderResolution || this.bool_2)
			{
				VolumetricLightRenderer.bool_0 = false;
				this.bool_2 = false;
				this.method_0(opticRenderResolution);
				this.method_1();
			}
			return;
		}
		if (this.volumtericResolution_0 != this.Resolution || this.bool_1)
		{
			this.volumtericResolution_0 = this.Resolution;
			this.bool_1 = false;
			this.method_2();
		}
	}

	// Token: 0x06004AA3 RID: 19107 RVA: 0x003A8CD4 File Offset: 0x003A6ED4
	public void method_4()
	{
		bool flag = SystemInfo.graphicsShaderLevel > 40;
		if (this.commandBuffer_0 == null)
		{
			this.Awake();
		}
		this.commandBuffer_0.Clear();
		VolumetricLightRenderer.VolumtericResolution resolution = this.Resolution;
		if (resolution != VolumetricLightRenderer.VolumtericResolution.Half)
		{
			if (resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
			{
				Texture source = null;
				this.commandBuffer_0.Blit(source, this.renderTexture_3, this.material_2, flag ? 4 : 10);
				this.commandBuffer_0.Blit(source, this.renderTexture_4, this.material_2, flag ? 6 : 11);
				this.commandBuffer_0.SetRenderTarget(this.renderTexture_2);
			}
			else
			{
				this.commandBuffer_0.SetRenderTarget(this.renderTexture_0);
			}
		}
		else
		{
			Texture source2 = null;
			this.commandBuffer_0.Blit(source2, this.renderTexture_3, this.material_2, flag ? 4 : 10);
			this.commandBuffer_0.SetRenderTarget(this.renderTexture_1);
		}
		this.commandBuffer_0.ClearRenderTarget(false, true, new Color(0f, 0f, 0f, 1f));
	}

	// Token: 0x06004AA4 RID: 19108 RVA: 0x003A8DF8 File Offset: 0x003A6FF8
	public void method_5()
	{
		this.commandBuffer_1.Clear();
		if (!this.IsOn)
		{
			return;
		}
		string name = "Volumetric light Post Render";
		this.commandBuffer_1.BeginSample(name);
		VolumetricLightRenderer.VolumtericResolution resolution = this.Resolution;
		if (resolution != VolumetricLightRenderer.VolumtericResolution.Half)
		{
			if (resolution == VolumetricLightRenderer.VolumtericResolution.Quarter)
			{
				string name2 = "Volumetric light Quarter";
				this.commandBuffer_1.BeginSample(name2);
				this.commandBuffer_1.GetTemporaryRT(VolumetricLightRenderer.int_7, this.renderTexture_4.width, this.renderTexture_4.height, 0, FilterMode.Bilinear, RuntimeUtilities.defaultHDRRenderTextureFormat);
				this.commandBuffer_1.Blit(this.renderTexture_2, VolumetricLightRenderer.int_7, this.material_2, 8);
				this.commandBuffer_1.Blit(VolumetricLightRenderer.int_7, this.renderTexture_2, this.material_2, 9);
				this.commandBuffer_1.Blit(this.renderTexture_2, this.renderTexture_0, this.material_2, 7);
				this.commandBuffer_1.EndSample(name2);
			}
			else
			{
				string name3 = "Volumetric light Default";
				this.commandBuffer_1.BeginSample(name3);
				this.commandBuffer_1.GetTemporaryRT(VolumetricLightRenderer.int_7, this.renderTexture_0.width, this.renderTexture_0.height, 0, FilterMode.Bilinear, RuntimeUtilities.defaultHDRRenderTextureFormat);
				this.commandBuffer_1.Blit(this.renderTexture_0, VolumetricLightRenderer.int_7, this.material_2, 0);
				this.commandBuffer_1.Blit(VolumetricLightRenderer.int_7, this.renderTexture_0, this.material_2, 1);
				this.commandBuffer_1.EndSample(name3);
			}
		}
		else
		{
			string name4 = "Volumetric light Half";
			this.commandBuffer_1.BeginSample(name4);
			this.commandBuffer_1.GetTemporaryRT(VolumetricLightRenderer.int_7, this.renderTexture_1.width, this.renderTexture_1.height, 0, FilterMode.Bilinear, RuntimeUtilities.defaultHDRRenderTextureFormat);
			this.commandBuffer_1.Blit(this.renderTexture_1, VolumetricLightRenderer.int_7, this.material_2, 2);
			this.commandBuffer_1.Blit(VolumetricLightRenderer.int_7, this.renderTexture_1, this.material_2, 3);
			this.commandBuffer_1.Blit(this.renderTexture_1, this.renderTexture_0, this.material_2, 5);
			this.commandBuffer_1.EndSample(name4);
		}
		this.commandBuffer_1.BeginSample("VolumetricBlit");
		if (this.ssaa_0)
		{
			this.commandBuffer_1.Blit(this.renderTexture_0, this.ssaa_0.GetRTIdentifier(), this.material_1);
		}
		else
		{
			this.commandBuffer_1.Blit(this.renderTexture_0, BuiltinRenderTextureType.CameraTarget, this.material_1);
		}
		this.commandBuffer_1.EndSample("VolumetricBlit");
		this.commandBuffer_1.ReleaseTemporaryRT(VolumetricLightRenderer.int_7);
		this.commandBuffer_1.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
		this.commandBuffer_1.EndSample(name);
	}

	// Token: 0x06004AA5 RID: 19109 RVA: 0x003A90F4 File Offset: 0x003A72F4
	public void method_6()
	{
		this.material_2.SetTexture(VolumetricLightRenderer.int_1, this.renderTexture_3);
		this.material_2.SetTexture(VolumetricLightRenderer.int_2, this.renderTexture_1);
		this.material_2.SetTexture(VolumetricLightRenderer.int_3, this.renderTexture_4);
		this.material_2.SetTexture(VolumetricLightRenderer.int_4, this.renderTexture_2);
		Shader.SetGlobalTexture(VolumetricLightRenderer.int_5, VolumetricLightRenderer.texture2D_0);
		Shader.SetGlobalTexture(VolumetricLightRenderer.int_6, VolumetricLightRenderer.texture3D_0);
	}

	// Token: 0x06004AA6 RID: 19110 RVA: 0x003A9178 File Offset: 0x003A7378
	public void Update()
	{
		this.method_3();
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : this.camera_0.pixelWidth;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : this.camera_0.pixelHeight;
		if (this.renderTexture_0 != null && (this.renderTexture_0.width != num || this.renderTexture_0.height != num2))
		{
			this.method_2();
		}
	}

	// Token: 0x06004AA7 RID: 19111 RVA: 0x003A9208 File Offset: 0x003A7408
	public void method_7()
	{
		if (VolumetricLightRenderer.texture3D_0 != null)
		{
			return;
		}
		TextAsset textAsset = GClass861.Load("NoiseVolume") as TextAsset;
		byte[] bytes = textAsset.bytes;
		uint num = BitConverter.ToUInt32(textAsset.bytes, 12);
		uint num2 = BitConverter.ToUInt32(textAsset.bytes, 16);
		uint num3 = BitConverter.ToUInt32(textAsset.bytes, 20);
		uint num4 = BitConverter.ToUInt32(textAsset.bytes, 24);
		uint num5 = BitConverter.ToUInt32(textAsset.bytes, 80);
		uint num6 = BitConverter.ToUInt32(textAsset.bytes, 88);
		if (num6 == 0U)
		{
			num6 = num3 / num2 * 8U;
		}
		VolumetricLightRenderer.texture3D_0 = new Texture3D((int)num2, (int)num, (int)num4, TextureFormat.RGBA32, false);
		VolumetricLightRenderer.texture3D_0.name = "3D Noise";
		Color[] array = new Color[num2 * num * num4];
		uint num7 = 128U;
		if (textAsset.bytes[84] == 68 && textAsset.bytes[85] == 88 && textAsset.bytes[86] == 49 && textAsset.bytes[87] == 48 && (num5 & 4U) != 0U)
		{
			uint num8 = BitConverter.ToUInt32(textAsset.bytes, (int)num7);
			if (num8 >= 60U && num8 <= 65U)
			{
				num6 = 8U;
			}
			else if (num8 >= 48U && num8 <= 52U)
			{
				num6 = 16U;
			}
			else if (num8 >= 27U && num8 <= 32U)
			{
				num6 = 32U;
			}
			num7 += 20U;
		}
		uint num9 = num6 / 8U;
		num3 = (num2 * num6 + 7U) / 8U;
		int num10 = 0;
		while ((long)num10 < (long)((ulong)num4))
		{
			int num11 = 0;
			while ((long)num11 < (long)((ulong)num))
			{
				int num12 = 0;
				while ((long)num12 < (long)((ulong)num2))
				{
					checked
					{
						float num13 = (float)bytes[(int)((IntPtr)(unchecked((ulong)num7 + (ulong)((long)num12 * (long)((ulong)num9)))))] / 255f;
						array[(int)((IntPtr)(unchecked((long)num12 + (long)num11 * (long)((ulong)num2) + (long)num10 * (long)((ulong)num2) * (long)((ulong)num))))] = new Color(num13, num13, num13, num13);
					}
					num12++;
				}
				num7 += num3;
				num11++;
			}
			num10++;
		}
		VolumetricLightRenderer.texture3D_0.SetPixels(array);
		VolumetricLightRenderer.texture3D_0.Apply();
	}

	// Token: 0x06004AA8 RID: 19112 RVA: 0x003A93F8 File Offset: 0x003A75F8
	public void method_8()
	{
		if (VolumetricLightRenderer.texture2D_0 != null)
		{
			return;
		}
		VolumetricLightRenderer.texture2D_0 = new Texture2D(8, 8, TextureFormat.Alpha8, false, true);
		VolumetricLightRenderer.texture2D_0.name = "VLRDitheringTex";
		VolumetricLightRenderer.texture2D_0.filterMode = FilterMode.Point;
		Color32[] pixels = new Color32[]
		{
			new Color32(3, 3, 3, 3),
			new Color32(192, 192, 192, 192),
			new Color32(51, 51, 51, 51),
			new Color32(239, 239, 239, 239),
			new Color32(15, 15, 15, 15),
			new Color32(204, 204, 204, 204),
			new Color32(62, 62, 62, 62),
			new Color32(251, 251, 251, 251),
			new Color32(129, 129, 129, 129),
			new Color32(66, 66, 66, 66),
			new Color32(176, 176, 176, 176),
			new Color32(113, 113, 113, 113),
			new Color32(141, 141, 141, 141),
			new Color32(78, 78, 78, 78),
			new Color32(188, 188, 188, 188),
			new Color32(125, 125, 125, 125),
			new Color32(35, 35, 35, 35),
			new Color32(223, 223, 223, 223),
			new Color32(19, 19, 19, 19),
			new Color32(207, 207, 207, 207),
			new Color32(47, 47, 47, 47),
			new Color32(235, 235, 235, 235),
			new Color32(31, 31, 31, 31),
			new Color32(219, 219, 219, 219),
			new Color32(160, 160, 160, 160),
			new Color32(98, 98, 98, 98),
			new Color32(145, 145, 145, 145),
			new Color32(82, 82, 82, 82),
			new Color32(172, 172, 172, 172),
			new Color32(109, 109, 109, 109),
			new Color32(156, 156, 156, 156),
			new Color32(94, 94, 94, 94),
			new Color32(11, 11, 11, 11),
			new Color32(200, 200, 200, 200),
			new Color32(58, 58, 58, 58),
			new Color32(247, 247, 247, 247),
			new Color32(7, 7, 7, 7),
			new Color32(196, 196, 196, 196),
			new Color32(54, 54, 54, 54),
			new Color32(243, 243, 243, 243),
			new Color32(137, 137, 137, 137),
			new Color32(74, 74, 74, 74),
			new Color32(184, 184, 184, 184),
			new Color32(121, 121, 121, 121),
			new Color32(133, 133, 133, 133),
			new Color32(70, 70, 70, 70),
			new Color32(180, 180, 180, 180),
			new Color32(117, 117, 117, 117),
			new Color32(43, 43, 43, 43),
			new Color32(231, 231, 231, 231),
			new Color32(27, 27, 27, 27),
			new Color32(215, 215, 215, 215),
			new Color32(39, 39, 39, 39),
			new Color32(227, 227, 227, 227),
			new Color32(23, 23, 23, 23),
			new Color32(211, 211, 211, 211),
			new Color32(168, 168, 168, 168),
			new Color32(105, 105, 105, 105),
			new Color32(153, 153, 153, 153),
			new Color32(90, 90, 90, 90),
			new Color32(164, 164, 164, 164),
			new Color32(102, 102, 102, 102),
			new Color32(149, 149, 149, 149),
			new Color32(86, 86, 86, 86)
		};
		VolumetricLightRenderer.texture2D_0.SetPixels32(pixels);
		VolumetricLightRenderer.texture2D_0.Apply();
	}

	// Token: 0x06004AA9 RID: 19113 RVA: 0x003A9B08 File Offset: 0x003A7D08
	public Mesh method_9()
	{
		Mesh mesh = new Mesh();
		Vector3[] array = new Vector3[50];
		Color32[] array2 = new Color32[50];
		array[0] = new Vector3(0f, 0f, 0f);
		array[1] = new Vector3(0f, 0f, 1f);
		float num = 0f;
		float num2 = 0.3926991f;
		float num3 = 0.9f;
		for (int i = 0; i < 16; i++)
		{
			array[i + 2] = new Vector3(-Mathf.Cos(num) * num3, Mathf.Sin(num) * num3, num3);
			array2[i + 2] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			array[i + 2 + 16] = new Vector3(-Mathf.Cos(num), Mathf.Sin(num), 1f);
			array2[i + 2 + 16] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			array[i + 2 + 32] = new Vector3(-Mathf.Cos(num) * num3, Mathf.Sin(num) * num3, 1f);
			array2[i + 2 + 32] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			num += num2;
		}
		mesh.vertices = array;
		mesh.colors32 = array2;
		int[] array3 = new int[288];
		int num4 = 0;
		for (int j = 2; j < 17; j++)
		{
			array3[num4++] = 0;
			array3[num4++] = j;
			array3[num4++] = j + 1;
		}
		array3[num4++] = 0;
		array3[num4++] = 17;
		array3[num4++] = 2;
		for (int k = 2; k < 17; k++)
		{
			array3[num4++] = k;
			array3[num4++] = k + 16;
			array3[num4++] = k + 1;
			array3[num4++] = k + 1;
			array3[num4++] = k + 16;
			array3[num4++] = k + 16 + 1;
		}
		array3[num4++] = 2;
		array3[num4++] = 17;
		array3[num4++] = 18;
		array3[num4++] = 18;
		array3[num4++] = 17;
		array3[num4++] = 33;
		for (int l = 18; l < 33; l++)
		{
			array3[num4++] = l;
			array3[num4++] = l + 16;
			array3[num4++] = l + 1;
			array3[num4++] = l + 1;
			array3[num4++] = l + 16;
			array3[num4++] = l + 16 + 1;
		}
		array3[num4++] = 18;
		array3[num4++] = 33;
		array3[num4++] = 34;
		array3[num4++] = 34;
		array3[num4++] = 33;
		array3[num4++] = 49;
		for (int m = 34; m < 49; m++)
		{
			array3[num4++] = 1;
			array3[num4++] = m + 1;
			array3[num4++] = m;
		}
		array3[num4++] = 1;
		array3[num4++] = 34;
		array3[num4++] = 49;
		mesh.triangles = array3;
		mesh.RecalculateBounds();
		return mesh;
	}

	// Token: 0x06004AAA RID: 19114 RVA: 0x001A9700 File Offset: 0x001A7900
	public void OnDestroy()
	{
		this.method_10();
		this.method_11();
	}

	// Token: 0x06004AAB RID: 19115 RVA: 0x003A9EAC File Offset: 0x003A80AC
	public void method_10()
	{
		this.bool_1 = true;
		if (this.renderTexture_0 != null)
		{
			this.renderTexture_0.Release();
			GClass972.SafeDestroy(this.renderTexture_0);
			this.renderTexture_0 = null;
		}
		if (this.renderTexture_3 != null)
		{
			this.renderTexture_3.Release();
			GClass972.SafeDestroy(this.renderTexture_3);
			this.renderTexture_3 = null;
		}
		if (this.renderTexture_1 != null)
		{
			this.renderTexture_1.Release();
			GClass972.SafeDestroy(this.renderTexture_1);
			this.renderTexture_1 = null;
		}
		if (this.renderTexture_2 != null)
		{
			this.renderTexture_2.Release();
			GClass972.SafeDestroy(this.renderTexture_2);
			this.renderTexture_2 = null;
		}
		if (this.renderTexture_4 != null)
		{
			this.renderTexture_4.Release();
			GClass972.SafeDestroy(this.renderTexture_4);
			this.renderTexture_4 = null;
		}
	}

	// Token: 0x06004AAC RID: 19116 RVA: 0x003A9F98 File Offset: 0x003A8198
	public void method_11()
	{
		this.bool_2 = true;
		if (VolumetricLightRenderer.renderTexture_5 != null)
		{
			VolumetricLightRenderer.renderTexture_5.Release();
			GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_5);
			VolumetricLightRenderer.renderTexture_5 = null;
		}
		if (VolumetricLightRenderer.renderTexture_6 != null)
		{
			VolumetricLightRenderer.renderTexture_6.Release();
			GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_6);
			VolumetricLightRenderer.renderTexture_6 = null;
		}
		if (VolumetricLightRenderer.renderTexture_7 != null)
		{
			VolumetricLightRenderer.renderTexture_7.Release();
			GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_7);
			VolumetricLightRenderer.renderTexture_7 = null;
		}
		if (VolumetricLightRenderer.renderTexture_8 != null)
		{
			VolumetricLightRenderer.renderTexture_8.Release();
			GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_8);
			VolumetricLightRenderer.renderTexture_8 = null;
		}
		if (VolumetricLightRenderer.renderTexture_9 != null)
		{
			VolumetricLightRenderer.renderTexture_9.Release();
			GClass972.SafeDestroy(VolumetricLightRenderer.renderTexture_9);
			VolumetricLightRenderer.renderTexture_9 = null;
		}
	}

	// Token: 0x04004126 RID: 16678
	private static List<VolumetricLight> list_0 = new List<VolumetricLight>();

	// Token: 0x04004127 RID: 16679
	private static Mesh mesh_0;

	// Token: 0x04004128 RID: 16680
	private static Mesh mesh_1;

	// Token: 0x04004129 RID: 16681
	private static Material material_0;

	// Token: 0x0400412A RID: 16682
	public bool IsOn = true;

	// Token: 0x0400412B RID: 16683
	public bool IsOptic;

	// Token: 0x0400412C RID: 16684
	private Camera camera_0;

	// Token: 0x0400412D RID: 16685
	private SSAA ssaa_0;

	// Token: 0x0400412E RID: 16686
	private CommandBuffer commandBuffer_0;

	// Token: 0x0400412F RID: 16687
	private CommandBuffer commandBuffer_1;

	// Token: 0x04004130 RID: 16688
	private Matrix4x4 matrix4x4_0;

	// Token: 0x04004131 RID: 16689
	private Material material_1;

	// Token: 0x04004132 RID: 16690
	private Material material_2;

	// Token: 0x04004133 RID: 16691
	private RenderTexture renderTexture_0;

	// Token: 0x04004134 RID: 16692
	private RenderTexture renderTexture_1;

	// Token: 0x04004135 RID: 16693
	private RenderTexture renderTexture_2;

	// Token: 0x04004136 RID: 16694
	private static Texture texture_0;

	// Token: 0x04004137 RID: 16695
	private RenderTexture renderTexture_3;

	// Token: 0x04004138 RID: 16696
	private RenderTexture renderTexture_4;

	// Token: 0x04004139 RID: 16697
	private VolumetricLightRenderer.VolumtericResolution volumtericResolution_0 = VolumetricLightRenderer.VolumtericResolution.Half;

	// Token: 0x0400413A RID: 16698
	private static Texture2D texture2D_0;

	// Token: 0x0400413B RID: 16699
	private static Texture3D texture3D_0;

	// Token: 0x0400413C RID: 16700
	private static bool bool_0;

	// Token: 0x0400413D RID: 16701
	private static int int_0 = -1;

	// Token: 0x0400413E RID: 16702
	private static RenderTexture renderTexture_5;

	// Token: 0x0400413F RID: 16703
	private static RenderTexture renderTexture_6;

	// Token: 0x04004140 RID: 16704
	private static RenderTexture renderTexture_7;

	// Token: 0x04004141 RID: 16705
	private static RenderTexture renderTexture_8;

	// Token: 0x04004142 RID: 16706
	private static RenderTexture renderTexture_9;

	// Token: 0x04004143 RID: 16707
	public VolumetricLightRenderer.VolumtericResolution Resolution = VolumetricLightRenderer.VolumtericResolution.Half;

	// Token: 0x04004144 RID: 16708
	public Texture DefaultSpotCookie;

	// Token: 0x04004145 RID: 16709
	private Matrix4x4 matrix4x4_1;

	// Token: 0x04004146 RID: 16710
	private static readonly int int_1 = Shader.PropertyToID("_HalfResDepthBuffer");

	// Token: 0x04004147 RID: 16711
	private static readonly int int_2 = Shader.PropertyToID("_HalfResColor");

	// Token: 0x04004148 RID: 16712
	private static readonly int int_3 = Shader.PropertyToID("_QuarterResDepthBuffer");

	// Token: 0x04004149 RID: 16713
	private static readonly int int_4 = Shader.PropertyToID("_QuarterResColor");

	// Token: 0x0400414A RID: 16714
	private static readonly int int_5 = Shader.PropertyToID("_DitherTexture");

	// Token: 0x0400414B RID: 16715
	private static readonly int int_6 = Shader.PropertyToID("_NoiseTexture");

	// Token: 0x0400414C RID: 16716
	private static readonly int int_7 = Shader.PropertyToID("VolumetricLightRenderer Temp");

	// Token: 0x0400414D RID: 16717
	private bool bool_1 = true;

	// Token: 0x0400414E RID: 16718
	private bool bool_2 = true;

	// Token: 0x020025A5 RID: 9637
	public enum VolumtericResolution
	{
		// Token: 0x0400DD9E RID: 56734
		Full,
		// Token: 0x0400DD9F RID: 56735
		Half,
		// Token: 0x0400DDA0 RID: 56736
		Quarter
	}
}
