using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Serialization;

// Token: 0x02000861 RID: 2145
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class VolumetricFog : MonoBehaviour
{
	// Token: 0x17000A87 RID: 2695
	// (get) Token: 0x0600454D RID: 17741 RVA: 0x001A5BDE File Offset: 0x001A3DDE
	public Camera Camera_0
	{
		get
		{
			if (this.camera_0 == null)
			{
				this.camera_0 = base.GetComponent<Camera>();
			}
			return this.camera_0;
		}
	}

	// Token: 0x17000A88 RID: 2696
	// (get) Token: 0x0600454E RID: 17742 RVA: 0x001A5C00 File Offset: 0x001A3E00
	public float Single_0
	{
		get
		{
			return Mathf.Max(0f, this.m_NearClip);
		}
	}

	// Token: 0x17000A89 RID: 2697
	// (get) Token: 0x0600454F RID: 17743 RVA: 0x001A5C12 File Offset: 0x001A3E12
	public float Single_1
	{
		get
		{
			return Mathf.Min(this.Camera_0.farClipPlane, this.m_FarClipMax);
		}
	}

	// Token: 0x06004550 RID: 17744 RVA: 0x001A5C2A File Offset: 0x001A3E2A
	public void method_0(ref ComputeBuffer buffer)
	{
		if (buffer != null)
		{
			buffer.Release();
		}
		buffer = null;
	}

	// Token: 0x06004551 RID: 17745 RVA: 0x001A5C3A File Offset: 0x001A3E3A
	public void OnDestroy()
	{
		this.method_1();
	}

	// Token: 0x06004552 RID: 17746 RVA: 0x001A5C42 File Offset: 0x001A3E42
	public void OnDisable()
	{
		this.method_1();
	}

	// Token: 0x06004553 RID: 17747 RVA: 0x003823F0 File Offset: 0x003805F0
	public void method_1()
	{
		UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		UnityEngine.Object.DestroyImmediate(this.renderTexture_1);
		this.method_0(ref this.computeBuffer_0);
		this.method_0(ref this.computeBuffer_1);
		this.method_0(ref this.computeBuffer_2);
		this.method_0(ref this.computeBuffer_3);
		this.method_0(ref this.computeBuffer_4);
		this.renderTexture_0 = null;
		this.renderTexture_1 = null;
	}

	// Token: 0x06004554 RID: 17748 RVA: 0x00382460 File Offset: 0x00380660
	public void method_2()
	{
		this.m_GlobalDensityMult = Mathf.Max(this.m_GlobalDensityMult, 0f);
		this.m_ConstantFog = Mathf.Max(this.m_ConstantFog, 0f);
		this.m_HeightFogAmount = Mathf.Max(this.m_HeightFogAmount, 0f);
	}

	// Token: 0x06004555 RID: 17749 RVA: 0x003824B0 File Offset: 0x003806B0
	public void method_3(int kernel)
	{
		int num = (this.computeBuffer_0 == null) ? 0 : this.computeBuffer_0.count;
		this.m_InjectLightingAndDensity.SetFloat("_PointLightsCount", (float)num);
		if (num == 0)
		{
			this.m_InjectLightingAndDensity.SetBuffer(kernel, "_PointLights", this.computeBuffer_4);
			return;
		}
		if (this.struct155_0 == null || this.struct155_0.Length != num)
		{
			this.struct155_0 = new VolumetricFog.Struct155[num];
		}
		HashSet<FogLight> hashSet = LightManager<FogLight>.Get();
		int num2 = 0;
		foreach (FogLight fogLight in hashSet)
		{
			if (!(fogLight == null) && fogLight.type == LightOverride.Type.Point && fogLight.isOn)
			{
				Light light = fogLight.light;
				this.struct155_0[num2].pos = light.transform.position;
				float num3 = light.range * fogLight.m_RangeMult;
				this.struct155_0[num2].range = 1f / (num3 * num3);
				this.struct155_0[num2].color = new Vector3(light.color.r, light.color.g, light.color.b) * light.intensity * fogLight.m_IntensityMult;
				num2++;
			}
		}
		this.computeBuffer_0.SetData(this.struct155_0);
		this.m_InjectLightingAndDensity.SetBuffer(kernel, "_PointLights", this.computeBuffer_0);
	}

	// Token: 0x06004556 RID: 17750 RVA: 0x00382638 File Offset: 0x00380838
	public void method_4(int kernel)
	{
		int num = (this.computeBuffer_1 == null) ? 0 : this.computeBuffer_1.count;
		this.m_InjectLightingAndDensity.SetFloat("_TubeLightsCount", (float)num);
		if (num == 0)
		{
			this.m_InjectLightingAndDensity.SetBuffer(kernel, "_TubeLights", this.computeBuffer_4);
			return;
		}
		if (this.struct156_0 == null || this.struct156_0.Length != num)
		{
			this.struct156_0 = new VolumetricFog.Struct156[num];
		}
		HashSet<FogLight> hashSet = LightManager<FogLight>.Get();
		int num2 = 0;
		foreach (FogLight fogLight in hashSet)
		{
			if (!(fogLight == null) && fogLight.type == LightOverride.Type.Tube && fogLight.isOn)
			{
				TubeLight tubeLight = fogLight.tubeLight;
				Transform transform = tubeLight.transform;
				Vector3 position = transform.position;
				Vector3 b = 0.5f * transform.up * tubeLight.m_Length;
				this.struct156_0[num2].start = position + b;
				this.struct156_0[num2].end = position - b;
				float num3 = tubeLight.m_Range * fogLight.m_RangeMult;
				this.struct156_0[num2].range = 1f / (num3 * num3);
				this.struct156_0[num2].color = new Vector3(tubeLight.m_Color.r, tubeLight.m_Color.g, tubeLight.m_Color.b) * tubeLight.m_Intensity * fogLight.m_IntensityMult;
				this.struct156_0[num2].radius = tubeLight.m_Radius;
				num2++;
			}
		}
		this.computeBuffer_1.SetData(this.struct156_0);
		this.m_InjectLightingAndDensity.SetBuffer(kernel, "_TubeLights", this.computeBuffer_1);
	}

	// Token: 0x06004557 RID: 17751 RVA: 0x00382820 File Offset: 0x00380A20
	public void method_5(int kernel)
	{
		int num = (this.computeBuffer_2 == null) ? 0 : this.computeBuffer_2.count;
		this.m_InjectLightingAndDensity.SetFloat("_AreaLightsCount", (float)num);
		if (num == 0)
		{
			this.m_InjectLightingAndDensity.SetBuffer(kernel, "_AreaLights", this.computeBuffer_4);
			this.m_InjectLightingAndDensity.SetTexture(kernel, "_AreaLightShadowmap", Texture2D.whiteTexture);
			return;
		}
		if (this.struct157_0 == null || this.struct157_0.Length != num)
		{
			this.struct157_0 = new VolumetricFog.Struct157[num];
		}
		HashSet<FogLight> hashSet = LightManager<FogLight>.Get();
		int num2 = -1;
		int num3 = 0;
		foreach (FogLight fogLight in hashSet)
		{
			if (!(fogLight == null) && fogLight.type == LightOverride.Type.Area && fogLight.isOn)
			{
				AreaLight areaLight = fogLight.areaLight;
				this.struct157_0[num3].mat = areaLight.GetProjectionMatrix(true);
				this.struct157_0[num3].pos = areaLight.GetPosition();
				this.struct157_0[num3].color = new Vector3(areaLight.m_Color.r, areaLight.m_Color.g, areaLight.m_Color.b) * areaLight.m_Intensity * fogLight.m_IntensityMult;
				this.struct157_0[num3].bounded = (float)(fogLight.m_Bounded ? 1 : 0);
				if (fogLight.m_Shadows)
				{
					RenderTexture blurredShadowmap = areaLight.GetBlurredShadowmap();
					if (blurredShadowmap != null)
					{
						this.m_InjectLightingAndDensity.SetTexture(kernel, "_AreaLightShadowmap", blurredShadowmap);
						this.m_InjectLightingAndDensity.SetFloat("_ESMExponentAreaLight", fogLight.m_ESMExponent);
						num2 = num3;
					}
				}
				num3++;
			}
		}
		this.computeBuffer_2.SetData(this.struct157_0);
		this.m_InjectLightingAndDensity.SetBuffer(kernel, "_AreaLights", this.computeBuffer_2);
		this.m_InjectLightingAndDensity.SetFloat("_ShadowedAreaLightIndex", (float)((num2 < 0) ? hashSet.Count : num2));
		if (num2 < 0)
		{
			this.m_InjectLightingAndDensity.SetTexture(kernel, "_AreaLightShadowmap", Texture2D.whiteTexture);
		}
	}

	// Token: 0x06004558 RID: 17752 RVA: 0x00382A50 File Offset: 0x00380C50
	public void method_6(int kernel)
	{
		int num = 0;
		HashSet<FogEllipsoid> hashSet = LightManager<FogEllipsoid>.Get();
		foreach (FogEllipsoid fogEllipsoid in hashSet)
		{
			if (fogEllipsoid != null && fogEllipsoid.enabled && fogEllipsoid.gameObject.activeSelf)
			{
				num++;
			}
		}
		this.m_InjectLightingAndDensity.SetFloat("_FogEllipsoidsCount", (float)num);
		if (num == 0)
		{
			this.m_InjectLightingAndDensity.SetBuffer(kernel, "_FogEllipsoids", this.computeBuffer_4);
			return;
		}
		if (this.struct158_0 == null || this.struct158_0.Length != num)
		{
			this.struct158_0 = new VolumetricFog.Struct158[num];
		}
		int num2 = 0;
		foreach (FogEllipsoid fogEllipsoid2 in hashSet)
		{
			if (!(fogEllipsoid2 == null) && fogEllipsoid2.enabled && fogEllipsoid2.gameObject.activeSelf)
			{
				Transform transform = fogEllipsoid2.transform;
				this.struct158_0[num2].pos = transform.position;
				this.struct158_0[num2].radius = fogEllipsoid2.m_Radius * fogEllipsoid2.m_Radius;
				this.struct158_0[num2].axis = -transform.up;
				this.struct158_0[num2].stretch = 1f / fogEllipsoid2.m_Stretch - 1f;
				this.struct158_0[num2].density = fogEllipsoid2.m_Density;
				this.struct158_0[num2].noiseAmount = fogEllipsoid2.m_NoiseAmount;
				this.struct158_0[num2].noiseSpeed = fogEllipsoid2.m_NoiseSpeed;
				this.struct158_0[num2].noiseScale = fogEllipsoid2.m_NoiseScale;
				this.struct158_0[num2].feather = 1f - fogEllipsoid2.m_Feather;
				this.struct158_0[num2].blend = (float)((fogEllipsoid2.m_Blend == FogEllipsoid.Blend.Additive) ? 0 : 1);
				num2++;
			}
		}
		this.computeBuffer_3.SetData(this.struct158_0);
		this.m_InjectLightingAndDensity.SetBuffer(kernel, "_FogEllipsoids", this.computeBuffer_3);
	}

	// Token: 0x06004559 RID: 17753 RVA: 0x00382C8C File Offset: 0x00380E8C
	public FogLight method_7()
	{
		HashSet<FogLight> hashSet = LightManager<FogLight>.Get();
		FogLight result = null;
		foreach (FogLight fogLight in hashSet)
		{
			if (!(fogLight == null) && fogLight.type == LightOverride.Type.Directional && fogLight.isOn)
			{
				result = fogLight;
				return result;
			}
		}
		return result;
	}

	// Token: 0x0600455A RID: 17754 RVA: 0x001A5C4A File Offset: 0x001A3E4A
	public void OnPreRender()
	{
		this.fogLight_0 = this.method_7();
		if (this.fogLight_0 != null)
		{
			this.fogLight_0.UpdateDirectionalShadowmap();
		}
	}

	// Token: 0x0600455B RID: 17755 RVA: 0x00382CD8 File Offset: 0x00380ED8
	public void method_8(int kernel)
	{
		if (this.float_0 == null || this.float_0.Length != 3)
		{
			this.float_0 = new float[3];
		}
		if (this.float_1 == null || this.float_1.Length != 3)
		{
			this.float_1 = new float[3];
		}
		if (this.fogLight_0 == null)
		{
			this.float_0[0] = 0f;
			this.float_0[1] = 0f;
			this.float_0[2] = 0f;
			this.m_InjectLightingAndDensity.SetFloats("_DirLightColor", this.float_0);
			return;
		}
		this.fogLight_0.SetUpDirectionalShadowmapForSampling(this.fogLight_0.m_Shadows, this.m_InjectLightingAndDensity, kernel);
		Light light = this.fogLight_0.light;
		Vector4 vector = light.color;
		vector *= light.intensity * this.fogLight_0.m_IntensityMult;
		this.float_0[0] = vector.x;
		this.float_0[1] = vector.y;
		this.float_0[2] = vector.z;
		this.m_InjectLightingAndDensity.SetFloats("_DirLightColor", this.float_0);
		Vector3 forward = light.GetComponent<Transform>().forward;
		this.float_1[0] = forward.x;
		this.float_1[1] = forward.y;
		this.float_1[2] = forward.z;
		this.m_InjectLightingAndDensity.SetFloats("_DirLightDir", this.float_1);
	}

	// Token: 0x0600455C RID: 17756 RVA: 0x00382E4C File Offset: 0x0038104C
	public void method_9(int kernel)
	{
		this.method_2();
		this.method_18();
		this.method_15();
		float num = (this.Single_1 - this.Single_0) * 0.01f;
		this.m_InjectLightingAndDensity.SetFloat("_Density", this.m_GlobalDensityMult * 0.128f * num);
		this.m_InjectLightingAndDensity.SetFloat("_Intensity", this.m_GlobalIntensityMult);
		this.m_InjectLightingAndDensity.SetFloat("_Anisotropy", this.m_Anisotropy);
		this.m_InjectLightingAndDensity.SetTexture(kernel, "_VolumeInject", this.renderTexture_0);
		this.m_InjectLightingAndDensity.SetTexture(kernel, "_Noise", this.m_Noise);
		if (this.float_2 == null || this.float_2.Length != 4)
		{
			this.float_2 = new float[4];
		}
		if (this.float_3 == null || this.float_3.Length != 3)
		{
			this.float_3 = new float[3];
		}
		if (this.float_4 == null || this.float_4.Length != 3)
		{
			this.float_4 = new float[3];
		}
		this.float_2[0] = this.m_ConstantFog;
		this.float_2[1] = this.m_HeightFogExponent;
		this.float_2[2] = this.m_HeightFogOffset;
		this.float_2[3] = this.m_HeightFogAmount;
		this.m_InjectLightingAndDensity.SetFloats("_FogParams", this.float_2);
		this.m_InjectLightingAndDensity.SetFloat("_NoiseFogAmount", this.m_NoiseFogAmount);
		this.m_InjectLightingAndDensity.SetFloat("_NoiseFogScale", this.m_NoiseFogScale);
		this.m_InjectLightingAndDensity.SetFloat("_WindSpeed", (this.m_Wind == null) ? 0f : this.m_Wind.m_Speed);
		Vector3 vector = (this.m_Wind == null) ? Vector3.forward : this.m_Wind.transform.forward;
		this.float_3[0] = vector.x;
		this.float_3[1] = vector.y;
		this.float_3[2] = vector.z;
		this.m_InjectLightingAndDensity.SetFloats("_WindDir", this.float_3);
		this.m_InjectLightingAndDensity.SetFloat("_Time", Time.time);
		this.m_InjectLightingAndDensity.SetFloat("_NearOverFarClip", this.Single_0 / this.Single_1);
		Color color = this.m_AmbientLightColor * this.m_AmbientLightIntensity * 0.1f;
		this.float_4[0] = color.r;
		this.float_4[1] = color.g;
		this.float_4[2] = color.b;
		this.m_InjectLightingAndDensity.SetFloats("_AmbientLight", this.float_4);
		this.method_3(kernel);
		this.method_4(kernel);
		this.method_5(kernel);
		this.method_8(kernel);
	}

	// Token: 0x0600455D RID: 17757 RVA: 0x00383110 File Offset: 0x00381310
	public void method_10()
	{
		this.method_9(0);
		this.m_InjectLightingAndDensity.Dispatch(0, this.struct154_2.x / this.struct154_0.x, this.struct154_2.y / this.struct154_0.y, this.struct154_2.z / this.struct154_0.z);
		this.m_Scatter.SetTexture(0, "_VolumeInject", this.renderTexture_0);
		this.m_Scatter.SetTexture(0, "_VolumeScatter", this.renderTexture_1);
		this.m_Scatter.Dispatch(0, this.struct154_2.x / this.struct154_1.x, this.struct154_2.y / this.struct154_1.y, 1);
	}

	// Token: 0x0600455E RID: 17758 RVA: 0x003831E0 File Offset: 0x003813E0
	public void method_11(RenderTexture src, RenderTexture dest)
	{
		this.method_20(ref this.material_0, this.m_DebugShader);
		this.material_0.SetTexture(VolumetricFog.int_0, this.renderTexture_0);
		this.material_0.SetTexture(VolumetricFog.int_1, this.renderTexture_1);
		this.material_0.SetFloat(VolumetricFog.int_2, this.m_Z);
		this.material_0.SetTexture(VolumetricFog.int_3, src);
		Graphics.Blit(src, dest, this.material_0);
	}

	// Token: 0x0600455F RID: 17759 RVA: 0x00383260 File Offset: 0x00381460
	public void method_12(int width, int height)
	{
		Shader.SetGlobalTexture(VolumetricFog.int_1, this.renderTexture_1);
		Shader.SetGlobalVector(VolumetricFog.int_4, new Vector4(1f / (float)width, 1f / (float)height, (float)width, (float)height));
		Shader.SetGlobalVector(VolumetricFog.int_5, new Vector4(1f / (float)this.struct154_2.x, 1f / (float)this.struct154_2.y, 1f / (float)this.struct154_2.z, 0f));
		Shader.SetGlobalFloat(VolumetricFog.int_6, this.Camera_0.farClipPlane / this.Single_1);
		Shader.SetGlobalFloat(VolumetricFog.int_7, this.Single_0 / this.Single_1);
	}

	// Token: 0x06004560 RID: 17760 RVA: 0x00383320 File Offset: 0x00381520
	public void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		if (!VolumetricFog.CheckSupport())
		{
			Debug.LogError(VolumetricFog.GetUnsupportedErrorMessage());
			GClass860.BlitOrCopy(src, dest);
			base.enabled = false;
			return;
		}
		if (this.m_Debug)
		{
			this.method_11(src, dest);
			return;
		}
		this.method_10();
		this.method_20(ref this.material_1, this.m_ApplyToOpaqueShader);
		this.material_1.SetTexture(VolumetricFog.int_3, src);
		this.method_12(src.width, src.height);
		Graphics.Blit(src, dest, this.material_1);
		this.method_13(true);
	}

	// Token: 0x06004561 RID: 17761 RVA: 0x001A5C71 File Offset: 0x001A3E71
	public void OnPostRender()
	{
		this.method_13(false);
	}

	// Token: 0x06004562 RID: 17762 RVA: 0x001A5C7A File Offset: 0x001A3E7A
	public void method_13(bool enable)
	{
		if (enable)
		{
			Shader.EnableKeyword("VOLUMETRIC_FOG");
			return;
		}
		Shader.DisableKeyword("VOLUMETRIC_FOG");
	}

	// Token: 0x06004563 RID: 17763 RVA: 0x001A5C94 File Offset: 0x001A3E94
	public Vector3 method_14(Camera c, Transform t, Vector3 p)
	{
		return t.InverseTransformPoint(c.ViewportToWorldPoint(p));
	}

	// Token: 0x06004564 RID: 17764 RVA: 0x003833B0 File Offset: 0x003815B0
	public void method_15()
	{
		float single_ = this.Single_1;
		Vector3 position = this.Camera_0.transform.position;
		Vector2[] array = VolumetricFog.vector2_0;
		for (int i = 0; i < 4; i++)
		{
			Vector3 vector = this.Camera_0.ViewportToWorldPoint(new Vector3(array[i].x, array[i].y, single_)) - position;
			VolumetricFog.float_5[i * 4] = vector.x;
			VolumetricFog.float_5[i * 4 + 1] = vector.y;
			VolumetricFog.float_5[i * 4 + 2] = vector.z;
			VolumetricFog.float_5[i * 4 + 3] = 0f;
		}
		this.m_InjectLightingAndDensity.SetVector("_CameraPos", position);
		this.m_InjectLightingAndDensity.SetFloats("_FrustumRays", VolumetricFog.float_5);
	}

	// Token: 0x06004565 RID: 17765 RVA: 0x00383488 File Offset: 0x00381688
	public void method_16(ref RenderTexture volume)
	{
		if (volume)
		{
			return;
		}
		volume = new RenderTexture(this.struct154_2.x, this.struct154_2.y, 0, RuntimeUtilities.defaultHDRRenderTextureFormat);
		volume.volumeDepth = this.struct154_2.z;
		volume.dimension = TextureDimension.Tex3D;
		volume.enableRandomWrite = true;
		volume.Create();
	}

	// Token: 0x06004566 RID: 17766 RVA: 0x001A5CA3 File Offset: 0x001A3EA3
	public void method_17(ref ComputeBuffer buffer, int count, int stride)
	{
		if (buffer != null && buffer.count == count)
		{
			return;
		}
		if (buffer != null)
		{
			buffer.Release();
			buffer = null;
		}
		if (count <= 0)
		{
			return;
		}
		buffer = new ComputeBuffer(count, stride);
	}

	// Token: 0x06004567 RID: 17767 RVA: 0x003834EC File Offset: 0x003816EC
	public void method_18()
	{
		this.method_16(ref this.renderTexture_0);
		this.method_16(ref this.renderTexture_1);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (FogLight fogLight in LightManager<FogLight>.Get())
		{
			if (!(fogLight == null))
			{
				bool isOn = fogLight.isOn;
				switch (fogLight.type)
				{
				case LightOverride.Type.Point:
					if (isOn)
					{
						num++;
					}
					break;
				case LightOverride.Type.Tube:
					if (isOn)
					{
						num2++;
					}
					break;
				case LightOverride.Type.Area:
					if (isOn)
					{
						num3++;
					}
					break;
				}
			}
		}
		this.method_17(ref this.computeBuffer_0, num, Marshal.SizeOf(typeof(VolumetricFog.Struct155)));
		this.method_17(ref this.computeBuffer_1, num2, Marshal.SizeOf(typeof(VolumetricFog.Struct156)));
		this.method_17(ref this.computeBuffer_2, num3, Marshal.SizeOf(typeof(VolumetricFog.Struct157)));
		this.method_17(ref this.computeBuffer_4, 1, 4);
	}

	// Token: 0x06004568 RID: 17768 RVA: 0x001A5CD0 File Offset: 0x001A3ED0
	public void method_19(ref RenderTexture rt)
	{
		if (rt == null)
		{
			return;
		}
		RenderTexture.ReleaseTemporary(rt);
		rt = null;
	}

	// Token: 0x06004569 RID: 17769 RVA: 0x001A5CE7 File Offset: 0x001A3EE7
	public void method_20(ref Material material, Shader shader)
	{
		if (material)
		{
			return;
		}
		if (!shader)
		{
			Debug.LogError("Missing shader");
			return;
		}
		material = new Material(shader);
		material.hideFlags = HideFlags.HideAndDontSave;
	}

	// Token: 0x0600456A RID: 17770 RVA: 0x003835E8 File Offset: 0x003817E8
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.DrawFrustum(Vector3.zero, this.Camera_0.fieldOfView, this.Single_1, this.Single_0, this.Camera_0.aspect);
	}

	// Token: 0x0600456B RID: 17771 RVA: 0x001A5D17 File Offset: 0x001A3F17
	public static bool CheckSupport()
	{
		return SystemInfo.supportsComputeShaders;
	}

	// Token: 0x0600456C RID: 17772 RVA: 0x0038363C File Offset: 0x0038183C
	public static string GetUnsupportedErrorMessage()
	{
		return "Volumetric Fog requires compute shaders and this platform doesn't support them. Disabling. \nDetected device type: " + SystemInfo.graphicsDeviceType.ToString() + ", version: " + SystemInfo.graphicsDeviceVersion;
	}

	// Token: 0x04003940 RID: 14656
	private Material material_0;

	// Token: 0x04003941 RID: 14657
	[HideInInspector]
	public Shader m_DebugShader;

	// Token: 0x04003942 RID: 14658
	[HideInInspector]
	public Shader m_ShadowmapShader;

	// Token: 0x04003943 RID: 14659
	[HideInInspector]
	public ComputeShader m_InjectLightingAndDensity;

	// Token: 0x04003944 RID: 14660
	[HideInInspector]
	public ComputeShader m_Scatter;

	// Token: 0x04003945 RID: 14661
	private Material material_1;

	// Token: 0x04003946 RID: 14662
	[HideInInspector]
	public Shader m_ApplyToOpaqueShader;

	// Token: 0x04003947 RID: 14663
	private Material material_2;

	// Token: 0x04003948 RID: 14664
	[HideInInspector]
	public Shader m_BlurShadowmapShader;

	// Token: 0x04003949 RID: 14665
	[HideInInspector]
	public Texture2D m_Noise;

	// Token: 0x0400394A RID: 14666
	[HideInInspector]
	public bool m_Debug;

	// Token: 0x0400394B RID: 14667
	[HideInInspector]
	[Range(0f, 1f)]
	public float m_Z = 1f;

	// Token: 0x0400394C RID: 14668
	[Header("Size")]
	[GAttribute13(0.1f)]
	public float m_NearClip = 0.1f;

	// Token: 0x0400394D RID: 14669
	[GAttribute13(0.1f)]
	public float m_FarClipMax = 100f;

	// Token: 0x0400394E RID: 14670
	[Header("Fog Density")]
	[FormerlySerializedAs("m_Density")]
	public float m_GlobalDensityMult = 1f;

	// Token: 0x0400394F RID: 14671
	private VolumetricFog.Struct154 struct154_0 = new VolumetricFog.Struct154(16, 2, 16);

	// Token: 0x04003950 RID: 14672
	private VolumetricFog.Struct154 struct154_1 = new VolumetricFog.Struct154(32, 2, 1);

	// Token: 0x04003951 RID: 14673
	private RenderTexture renderTexture_0;

	// Token: 0x04003952 RID: 14674
	private RenderTexture renderTexture_1;

	// Token: 0x04003953 RID: 14675
	private VolumetricFog.Struct154 struct154_2 = new VolumetricFog.Struct154(160, 90, 128);

	// Token: 0x04003954 RID: 14676
	private Camera camera_0;

	// Token: 0x04003955 RID: 14677
	public float m_ConstantFog;

	// Token: 0x04003956 RID: 14678
	public float m_HeightFogAmount;

	// Token: 0x04003957 RID: 14679
	public float m_HeightFogExponent;

	// Token: 0x04003958 RID: 14680
	public float m_HeightFogOffset;

	// Token: 0x04003959 RID: 14681
	[Tooltip("Noise multiplies with constant fog and height fog, but not with fog ellipsoids.")]
	[Range(0f, 1f)]
	public float m_NoiseFogAmount;

	// Token: 0x0400395A RID: 14682
	public float m_NoiseFogScale = 1f;

	// Token: 0x0400395B RID: 14683
	public Wind m_Wind;

	// Token: 0x0400395C RID: 14684
	[Range(0f, 0.999f)]
	public float m_Anisotropy;

	// Token: 0x0400395D RID: 14685
	[Header("Lights")]
	[FormerlySerializedAs("m_Intensity")]
	public float m_GlobalIntensityMult = 1f;

	// Token: 0x0400395E RID: 14686
	[GAttribute13(0f)]
	public float m_AmbientLightIntensity;

	// Token: 0x0400395F RID: 14687
	public Color m_AmbientLightColor = Color.white;

	// Token: 0x04003960 RID: 14688
	private VolumetricFog.Struct155[] struct155_0;

	// Token: 0x04003961 RID: 14689
	private ComputeBuffer computeBuffer_0;

	// Token: 0x04003962 RID: 14690
	private VolumetricFog.Struct156[] struct156_0;

	// Token: 0x04003963 RID: 14691
	private ComputeBuffer computeBuffer_1;

	// Token: 0x04003964 RID: 14692
	private VolumetricFog.Struct157[] struct157_0;

	// Token: 0x04003965 RID: 14693
	private ComputeBuffer computeBuffer_2;

	// Token: 0x04003966 RID: 14694
	private VolumetricFog.Struct158[] struct158_0;

	// Token: 0x04003967 RID: 14695
	private ComputeBuffer computeBuffer_3;

	// Token: 0x04003968 RID: 14696
	private ComputeBuffer computeBuffer_4;

	// Token: 0x04003969 RID: 14697
	private FogLight fogLight_0;

	// Token: 0x0400396A RID: 14698
	private float[] float_0;

	// Token: 0x0400396B RID: 14699
	private float[] float_1;

	// Token: 0x0400396C RID: 14700
	private float[] float_2;

	// Token: 0x0400396D RID: 14701
	private float[] float_3;

	// Token: 0x0400396E RID: 14702
	private float[] float_4;

	// Token: 0x0400396F RID: 14703
	private static readonly Vector2[] vector2_0 = new Vector2[]
	{
		new Vector2(0f, 0f),
		new Vector2(1f, 0f),
		new Vector2(1f, 1f),
		new Vector2(0f, 1f)
	};

	// Token: 0x04003970 RID: 14704
	private static float[] float_5 = new float[16];

	// Token: 0x04003971 RID: 14705
	private static readonly int int_0 = Shader.PropertyToID("_VolumeInject");

	// Token: 0x04003972 RID: 14706
	private static readonly int int_1 = Shader.PropertyToID("_VolumeScatter");

	// Token: 0x04003973 RID: 14707
	private static readonly int int_2 = Shader.PropertyToID("_Z");

	// Token: 0x04003974 RID: 14708
	private static readonly int int_3 = Shader.PropertyToID("_MainTex");

	// Token: 0x04003975 RID: 14709
	private static readonly int int_4 = Shader.PropertyToID("_Screen_TexelSize");

	// Token: 0x04003976 RID: 14710
	private static readonly int int_5 = Shader.PropertyToID("_VolumeScatter_TexelSize");

	// Token: 0x04003977 RID: 14711
	private static readonly int int_6 = Shader.PropertyToID("_CameraFarOverMaxFar");

	// Token: 0x04003978 RID: 14712
	private static readonly int int_7 = Shader.PropertyToID("_NearOverFarClip");

	// Token: 0x02002537 RID: 9527
	public struct Struct154
	{
		// Token: 0x06011681 RID: 71297 RVA: 0x00234DEB File Offset: 0x00232FEB
		public Struct154(int x, int y, int z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x0400DB7F RID: 56191
		public int x;

		// Token: 0x0400DB80 RID: 56192
		public int y;

		// Token: 0x0400DB81 RID: 56193
		public int z;
	}

	// Token: 0x02002538 RID: 9528
	public struct Struct155
	{
		// Token: 0x0400DB82 RID: 56194
		public Vector3 pos;

		// Token: 0x0400DB83 RID: 56195
		public float range;

		// Token: 0x0400DB84 RID: 56196
		public Vector3 color;

		// Token: 0x0400DB85 RID: 56197
		[NonSerialized]
		public float Float_0;
	}

	// Token: 0x02002539 RID: 9529
	public struct Struct156
	{
		// Token: 0x0400DB86 RID: 56198
		public Vector3 start;

		// Token: 0x0400DB87 RID: 56199
		public float range;

		// Token: 0x0400DB88 RID: 56200
		public Vector3 end;

		// Token: 0x0400DB89 RID: 56201
		public float radius;

		// Token: 0x0400DB8A RID: 56202
		public Vector3 color;

		// Token: 0x0400DB8B RID: 56203
		[NonSerialized]
		public float Float_0;
	}

	// Token: 0x0200253A RID: 9530
	public struct Struct157
	{
		// Token: 0x0400DB8C RID: 56204
		public Matrix4x4 mat;

		// Token: 0x0400DB8D RID: 56205
		public Vector4 pos;

		// Token: 0x0400DB8E RID: 56206
		public Vector3 color;

		// Token: 0x0400DB8F RID: 56207
		public float bounded;
	}

	// Token: 0x0200253B RID: 9531
	public struct Struct158
	{
		// Token: 0x0400DB90 RID: 56208
		public Vector3 pos;

		// Token: 0x0400DB91 RID: 56209
		public float radius;

		// Token: 0x0400DB92 RID: 56210
		public Vector3 axis;

		// Token: 0x0400DB93 RID: 56211
		public float stretch;

		// Token: 0x0400DB94 RID: 56212
		public float density;

		// Token: 0x0400DB95 RID: 56213
		public float noiseAmount;

		// Token: 0x0400DB96 RID: 56214
		public float noiseSpeed;

		// Token: 0x0400DB97 RID: 56215
		public float noiseScale;

		// Token: 0x0400DB98 RID: 56216
		public float feather;

		// Token: 0x0400DB99 RID: 56217
		public float blend;

		// Token: 0x0400DB9A RID: 56218
		public float padding1;

		// Token: 0x0400DB9B RID: 56219
		public float padding2;
	}
}
