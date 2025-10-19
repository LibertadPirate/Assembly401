using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000901 RID: 2305
[RequireComponent(typeof(Light))]
[ExecuteInEditMode]
public class VolumetricLight : MonoBehaviour
{
	// Token: 0x17000AE9 RID: 2793
	// (get) Token: 0x06004A74 RID: 19060 RVA: 0x001A95D5 File Offset: 0x001A77D5
	// (set) Token: 0x06004A75 RID: 19061 RVA: 0x001A95DD File Offset: 0x001A77DD
	public bool NeedToPrerender { get; set; }

	// Token: 0x17000AEA RID: 2794
	// (get) Token: 0x06004A76 RID: 19062 RVA: 0x001A95E6 File Offset: 0x001A77E6
	public Light Light
	{
		get
		{
			return this.light_0;
		}
	}

	// Token: 0x17000AEB RID: 2795
	// (get) Token: 0x06004A77 RID: 19063 RVA: 0x001A95EE File Offset: 0x001A77EE
	public Material VolumetricMaterial
	{
		get
		{
			return this.material_0;
		}
	}

	// Token: 0x06004A78 RID: 19064 RVA: 0x003A6ED0 File Offset: 0x003A50D0
	public static void RefreshAll()
	{
		VolumetricLight[] array = UnityEngine.Object.FindObjectsByType<VolumetricLight>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnEnable();
		}
	}

	// Token: 0x06004A79 RID: 19065 RVA: 0x003A6EFC File Offset: 0x003A50FC
	public void Awake()
	{
		SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
		if (instance != null && !instance.Graphics.Settings.VolumetricLight.Value)
		{
			GClass972.SafeDestroy(this);
			return;
		}
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D12 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal || SystemInfo.graphicsDeviceType == GraphicsDeviceType.PlayStation4 || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan || SystemInfo.graphicsDeviceType == GraphicsDeviceType.XboxOne)
		{
			this.bool_1 = true;
		}
		this.light_0 = base.GetComponent<Light>();
		this.method_1();
		this.method_0();
		this.method_2();
		this.method_3();
		this.method_4();
		this.method_5();
	}

	// Token: 0x06004A7A RID: 19066 RVA: 0x001A95F6 File Offset: 0x001A77F6
	public void OnEnable()
	{
		this.CheckIntensity();
		if (this.NeedToPrerender)
		{
			VolumetricLightRenderer.AddLight(this);
		}
	}

	// Token: 0x06004A7B RID: 19067 RVA: 0x001A960C File Offset: 0x001A780C
	public void OnDisable()
	{
		if (this.commandBuffer_0 != null)
		{
			this.commandBuffer_0.Clear();
		}
		VolumetricLightRenderer.RemoveLight(this);
	}

	// Token: 0x06004A7C RID: 19068 RVA: 0x001A9627 File Offset: 0x001A7827
	public void OnDestroy()
	{
		VolumetricLightRenderer.RemoveLight(this);
		UnityEngine.Object.Destroy(this.material_0);
	}

	// Token: 0x06004A7D RID: 19069 RVA: 0x001A963A File Offset: 0x001A783A
	public void SetWeaponFlashlight()
	{
		this.bool_2 = true;
	}

	// Token: 0x06004A7E RID: 19070 RVA: 0x003A6FA4 File Offset: 0x003A51A4
	public void CheckIntensity()
	{
		if (this.light_0 != null && this.light_0.gameObject != null && base.isActiveAndEnabled)
		{
			if (this.light_0.intensity < 0.001f)
			{
				this.NeedToPrerender = false;
				return;
			}
			if (!this.NeedToPrerender)
			{
				VolumetricLightRenderer.AddLight(this);
			}
			this.NeedToPrerender = true;
		}
	}

	// Token: 0x06004A7F RID: 19071 RVA: 0x003A700C File Offset: 0x003A520C
	public void method_0()
	{
		this.commandBuffer_0 = new CommandBuffer
		{
			name = "Light Command Buffer"
		};
		this.commandBuffer_1 = new CommandBuffer
		{
			name = "Dir Light Command Buffer"
		};
		this.commandBuffer_1.SetGlobalTexture("_CascadeShadowMapTexture", new RenderTargetIdentifier(BuiltinRenderTextureType.CurrentActive));
		if (this.light_0.type == LightType.Directional)
		{
			this.light_0.AddCommandBuffer(LightEvent.BeforeScreenspaceMask, this.commandBuffer_0);
			this.light_0.AddCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_1);
			return;
		}
		this.light_0.AddCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
	}

	// Token: 0x06004A80 RID: 19072 RVA: 0x003A70A0 File Offset: 0x003A52A0
	public void method_1()
	{
		if (this.commandBuffer_0 == null)
		{
			return;
		}
		if (this.light_0.type == LightType.Directional)
		{
			this.light_0.RemoveCommandBuffer(LightEvent.BeforeScreenspaceMask, this.commandBuffer_0);
			this.light_0.RemoveCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_1);
			return;
		}
		this.light_0.RemoveCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
	}

	// Token: 0x06004A81 RID: 19073 RVA: 0x001A9643 File Offset: 0x001A7843
	public void method_2()
	{
		if (this.shader_0 == null)
		{
			this.shader_0 = GClass872.Find("Sandbox/VolumetricLight");
		}
		this.material_0 = new Material(this.shader_0);
	}

	// Token: 0x06004A82 RID: 19074 RVA: 0x003A70FC File Offset: 0x003A52FC
	public void method_3()
	{
		this.material_0.SetInt(VolumetricLight.int_0, this.SampleCount);
		this.material_0.SetVector(VolumetricLight.int_1, new Vector4(this.NoiseVelocity.x, this.NoiseVelocity.y) * this.NoiseScale);
		this.material_0.SetVector(VolumetricLight.int_2, new Vector4(this.NoiseScale, this.NoiseIntensity, this.NoiseIntensityOffset));
		this.material_0.SetVector(VolumetricLight.int_3, new Vector4(1f - this.MieG * this.MieG, 1f + this.MieG * this.MieG, 2f * this.MieG, 0.07957747f));
		this.material_0.SetVector(VolumetricLight.int_4, new Vector4(this.ScatteringCoef, this.ExtinctionCoef, this.light_0.range, 1f - this.SkyboxExtinctionCoef));
		this.material_0.SetFloat(VolumetricLight.int_5, 8f);
		if (this.HeightFog)
		{
			this.material_0.EnableKeyword("HEIGHT_FOG");
			this.material_0.SetVector(VolumetricLight.int_6, new Vector4(this.GroundLevel, this.HeightScale));
			return;
		}
		this.material_0.DisableKeyword("HEIGHT_FOG");
	}

	// Token: 0x06004A83 RID: 19075 RVA: 0x003A7260 File Offset: 0x003A5460
	public void method_4()
	{
		switch (this.light_0.type)
		{
		case LightType.Spot:
			this.method_9();
			return;
		case LightType.Directional:
			this.method_12();
			return;
		case LightType.Point:
			this.method_6();
			return;
		default:
			return;
		}
	}

	// Token: 0x06004A84 RID: 19076 RVA: 0x003A72A0 File Offset: 0x003A54A0
	public void method_5()
	{
		switch (this.light_0.type)
		{
		case LightType.Spot:
			this.method_10();
			return;
		case LightType.Directional:
			this.method_13();
			return;
		case LightType.Point:
			this.method_7();
			return;
		default:
			return;
		}
	}

	// Token: 0x06004A85 RID: 19077 RVA: 0x003A72E0 File Offset: 0x003A54E0
	public void VolumetricLightPreRender(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		if (!this.NeedToPrerender)
		{
			return;
		}
		if (this.commandBuffer_0 == null)
		{
			this.Awake();
		}
		if (this.light_0 == null || this.light_0.gameObject == null)
		{
			VolumetricLightRenderer.RemoveLight(this);
			return;
		}
		this.material_0.SetVector(VolumetricLight.int_7, Camera.current.transform.forward);
		this.material_0.SetTexture(VolumetricLight.int_8, renderer.GetVolumeLightDepthBuffer());
		switch (this.light_0.type)
		{
		case LightType.Spot:
			this.method_11(renderer, viewProj);
			return;
		case LightType.Directional:
			this.method_14(renderer, viewProj);
			return;
		case LightType.Point:
			this.method_8(renderer, viewProj);
			return;
		default:
			return;
		}
	}

	// Token: 0x06004A86 RID: 19078 RVA: 0x003A73A4 File Offset: 0x003A55A4
	public void method_6()
	{
		this.float_0 = this.light_0.range * 2f;
		if (this.Noise)
		{
			this.material_0.EnableKeyword("NOISE");
		}
		else
		{
			this.material_0.DisableKeyword("NOISE");
		}
		if (this.light_0.cookie == null)
		{
			this.material_0.EnableKeyword("POINT");
			this.material_0.DisableKeyword("POINT_COOKIE");
			return;
		}
		this.material_0.EnableKeyword("POINT_COOKIE");
		this.material_0.DisableKeyword("POINT");
		this.material_0.SetTexture(VolumetricLight.int_9, this.light_0.cookie);
	}

	// Token: 0x06004A87 RID: 19079 RVA: 0x003A7464 File Offset: 0x003A5664
	public void method_7()
	{
		this.matrix4x4_0 = Matrix4x4.TRS(base.transform.position, this.light_0.transform.rotation, new Vector3(this.float_0, this.float_0, this.float_0));
		this.material_0.SetVector(VolumetricLight.int_10, new Vector4(this.light_0.transform.position.x, this.light_0.transform.position.y, this.light_0.transform.position.z, 1f / (this.light_0.range * this.light_0.range)));
		if (this.light_0.cookie != null)
		{
			Matrix4x4 inverse = Matrix4x4.TRS(this.light_0.transform.position, this.light_0.transform.rotation, Vector3.one).inverse;
			this.material_0.SetMatrix(VolumetricLight.int_11, inverse);
		}
	}

	// Token: 0x06004A88 RID: 19080 RVA: 0x003A7578 File Offset: 0x003A5778
	public void method_8(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		this.commandBuffer_0.Clear();
		int num = 0;
		if (!this.method_15())
		{
			num = 2;
		}
		this.material_0.SetPass(num);
		if (!this.vector3_0.Equals(base.transform.position) || this.quaternion_0 != base.transform.rotation)
		{
			this.method_7();
			this.vector3_0 = base.transform.position;
			this.quaternion_0 = base.transform.rotation;
		}
		this.mesh_0 = VolumetricLightRenderer.GetPointLightMesh();
		this.material_0.SetMatrix(VolumetricLight.int_12, viewProj * this.matrix4x4_0);
		this.material_0.SetMatrix(VolumetricLight.int_13, Camera.current.worldToCameraMatrix * this.matrix4x4_0);
		this.material_0.SetColor(VolumetricLight.int_14, this.light_0.color * this.light_0.intensity);
		bool flag = (this.light_0.transform.position - Camera.current.transform.position).magnitude >= QualitySettings.shadowDistance;
		if (this.light_0.shadows != LightShadows.None && !flag)
		{
			this.material_0.EnableKeyword("SHADOWS_CUBE");
			this.commandBuffer_0.SetGlobalTexture("_ShadowMapTexture", BuiltinRenderTextureType.CurrentActive);
			this.commandBuffer_0.SetRenderTarget(renderer.GetVolumeLightBuffer());
			this.commandBuffer_0.DrawMesh(this.mesh_0, this.matrix4x4_0, this.material_0, 0, num);
			return;
		}
		this.material_0.DisableKeyword("SHADOWS_CUBE");
		renderer.GlobalCommandBuffer.DrawMesh(this.mesh_0, this.matrix4x4_0, this.material_0, 0, num);
	}

	// Token: 0x06004A89 RID: 19081 RVA: 0x003A774C File Offset: 0x003A594C
	public void method_9()
	{
		this.float_0 = this.light_0.range;
		this.float_1 = Mathf.Tan((this.light_0.spotAngle + 1f) * 0.5f * 0.017453292f) * this.light_0.range;
		this.matrix4x4_2 = Matrix4x4.TRS(new Vector3(0.5f, 0.5f, 0f), Quaternion.identity, new Vector3(-0.5f, -0.5f, 1f));
		this.matrix4x4_4 = Matrix4x4.Perspective(this.light_0.spotAngle, 1f, 0f, 1f);
		this.material_0.SetFloat(VolumetricLight.int_15, Mathf.Cos((this.light_0.spotAngle + 1f) * 0.5f * 0.017453292f));
		this.material_0.EnableKeyword("SPOT");
		if (this.Noise)
		{
			this.material_0.EnableKeyword("NOISE");
		}
		else
		{
			this.material_0.DisableKeyword("NOISE");
		}
		if (this.light_0.cookie == null)
		{
			this.material_0.SetTexture(VolumetricLight.int_9, VolumetricLightRenderer.GetDefaultSpotCookie());
		}
		else
		{
			this.material_0.SetTexture(VolumetricLight.int_9, this.light_0.cookie);
		}
		if (this.bool_1)
		{
			this.matrix4x4_5 = Matrix4x4.Perspective(this.light_0.spotAngle, 1f, this.light_0.range, this.light_0.shadowNearPlane);
		}
		else
		{
			this.matrix4x4_5 = Matrix4x4.Perspective(this.light_0.spotAngle, 1f, this.light_0.shadowNearPlane, this.light_0.range);
		}
		this.matrix4x4_3 = Matrix4x4.TRS(new Vector3(0.5f, 0.5f, 0.5f), Quaternion.identity, new Vector3(0.5f, 0.5f, 0.5f));
		this.matrix4x4_6 = this.matrix4x4_3 * this.matrix4x4_5;
		ref Matrix4x4 ptr = ref this.matrix4x4_6;
		ptr[0, 2] = ptr[0, 2] * -1f;
		ptr = ref this.matrix4x4_6;
		ptr[1, 2] = ptr[1, 2] * -1f;
		ptr = ref this.matrix4x4_6;
		ptr[2, 2] = ptr[2, 2] * -1f;
		ptr = ref this.matrix4x4_6;
		ptr[3, 2] = ptr[3, 2] * -1f;
	}

	// Token: 0x06004A8A RID: 19082 RVA: 0x003A79DC File Offset: 0x003A5BDC
	public void method_10()
	{
		this.matrix4x4_0 = Matrix4x4.TRS(base.transform.position, base.transform.rotation, new Vector3(this.float_1, this.float_1, this.float_0));
		this.matrix4x4_1 = Matrix4x4.TRS(this.light_0.transform.position, this.light_0.transform.rotation, Vector3.one).inverse;
		this.matrix4x4_7 = this.matrix4x4_6 * this.matrix4x4_1;
		this.material_0.SetMatrix(VolumetricLight.int_11, this.matrix4x4_2 * this.matrix4x4_4 * this.matrix4x4_1);
		this.material_0.SetVector(VolumetricLight.int_10, new Vector4(this.light_0.transform.position.x, this.light_0.transform.position.y, this.light_0.transform.position.z, 1f / (this.light_0.range * this.light_0.range)));
		this.vector3_1 = base.transform.position;
		this.vector3_2 = base.transform.forward;
		float value = -Vector3.Dot(this.vector3_1 + this.vector3_2 * this.light_0.range, this.vector3_2);
		this.material_0.SetFloat(VolumetricLight.int_16, value);
		this.material_0.SetVector(VolumetricLight.int_17, new Vector4(this.vector3_1.x, this.vector3_1.y, this.vector3_1.z));
		this.material_0.SetVector(VolumetricLight.int_18, new Vector4(this.vector3_2.x, this.vector3_2.y, this.vector3_2.z));
	}

	// Token: 0x06004A8B RID: 19083 RVA: 0x003A7BDC File Offset: 0x003A5DDC
	public void method_11(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		this.commandBuffer_0.Clear();
		int shaderPass = 1;
		if (!this.method_16())
		{
			shaderPass = 3;
		}
		if (Math.Abs(Vector3.SqrMagnitude(this.vector3_0 - base.transform.position)) > 0.01f || this.quaternion_0 != base.transform.rotation)
		{
			this.method_10();
			this.vector3_0 = base.transform.position;
			this.quaternion_0 = base.transform.rotation;
		}
		this.mesh_0 = VolumetricLightRenderer.GetSpotLightMesh();
		this.material_0.SetMatrix(VolumetricLight.int_12, viewProj * this.matrix4x4_0);
		this.material_0.SetVector(VolumetricLight.int_14, this.light_0.color * this.light_0.intensity);
		bool flag = !this.bool_2 && (this.light_0.transform.position - Camera.current.transform.position).magnitude >= QualitySettings.shadowDistance;
		if (this.light_0.shadows != LightShadows.None && !flag)
		{
			this.material_0.SetMatrix(VolumetricLight.int_19, this.matrix4x4_7);
			this.material_0.SetMatrix(VolumetricLight.int_13, this.matrix4x4_7);
			this.material_0.SetFloat(VolumetricLight.int_23, this.light_0.shadowStrength);
			this.material_0.EnableKeyword("SHADOWS_DEPTH");
			this.commandBuffer_0.SetGlobalTexture("_ShadowMapTexture", BuiltinRenderTextureType.CurrentActive);
			this.commandBuffer_0.SetRenderTarget(renderer.GetVolumeLightBuffer());
			this.commandBuffer_0.DrawMesh(this.mesh_0, this.matrix4x4_0, this.material_0, 0, shaderPass);
			return;
		}
		this.material_0.DisableKeyword("SHADOWS_DEPTH");
		renderer.GlobalCommandBuffer.DrawMesh(this.mesh_0, this.matrix4x4_0, this.material_0, 0, shaderPass);
	}

	// Token: 0x06004A8C RID: 19084 RVA: 0x003A7DE8 File Offset: 0x003A5FE8
	public void method_12()
	{
		if (this.Noise)
		{
			this.material_0.EnableKeyword("NOISE");
		}
		else
		{
			this.material_0.DisableKeyword("NOISE");
		}
		this.material_0.SetFloat(VolumetricLight.int_20, this.MaxRayLength);
		if (this.light_0.cookie == null)
		{
			this.material_0.EnableKeyword("DIRECTIONAL");
			this.material_0.DisableKeyword("DIRECTIONAL_COOKIE");
			return;
		}
		this.material_0.EnableKeyword("DIRECTIONAL_COOKIE");
		this.material_0.DisableKeyword("DIRECTIONAL");
		this.material_0.SetTexture(VolumetricLight.int_9, this.light_0.cookie);
	}

	// Token: 0x06004A8D RID: 19085 RVA: 0x003A7EA4 File Offset: 0x003A60A4
	public void method_13()
	{
		this.material_0.SetVector(VolumetricLight.int_21, new Vector4(this.light_0.transform.forward.x, this.light_0.transform.forward.y, this.light_0.transform.forward.z, 1f / (this.light_0.range * this.light_0.range)));
	}

	// Token: 0x06004A8E RID: 19086 RVA: 0x003A7F24 File Offset: 0x003A6124
	public void method_14(VolumetricLightRenderer renderer, Matrix4x4 viewProj)
	{
		this.commandBuffer_0.Clear();
		int pass = 4;
		this.material_0.SetPass(4);
		if (!this.vector3_0.Equals(base.transform.position) || this.quaternion_0 != base.transform.rotation)
		{
			this.method_13();
			this.vector3_0 = base.transform.position;
			this.quaternion_0 = base.transform.rotation;
		}
		this.material_0.SetVector(VolumetricLight.int_14, this.light_0.color * this.light_0.intensity);
		this.vector4_0[0] = Camera.current.ViewportToWorldPoint(new Vector3(0f, 0f, Camera.current.farClipPlane));
		this.vector4_0[2] = Camera.current.ViewportToWorldPoint(new Vector3(0f, 1f, Camera.current.farClipPlane));
		this.vector4_0[3] = Camera.current.ViewportToWorldPoint(new Vector3(1f, 1f, Camera.current.farClipPlane));
		this.vector4_0[1] = Camera.current.ViewportToWorldPoint(new Vector3(1f, 0f, Camera.current.farClipPlane));
		this.material_0.SetVectorArray(VolumetricLight.int_22, this.vector4_0);
		Texture source = null;
		if (this.light_0.shadows != LightShadows.None)
		{
			this.material_0.EnableKeyword("SHADOWS_DEPTH");
			this.commandBuffer_0.Blit(source, renderer.GetVolumeLightBuffer(), this.material_0, pass);
			return;
		}
		this.material_0.DisableKeyword("SHADOWS_DEPTH");
		renderer.GlobalCommandBuffer.Blit(source, renderer.GetVolumeLightBuffer(), this.material_0, pass);
	}

	// Token: 0x06004A8F RID: 19087 RVA: 0x003A8128 File Offset: 0x003A6328
	public bool method_15()
	{
		float sqrMagnitude = (this.light_0.transform.position - Camera.current.transform.position).sqrMagnitude;
		float num = this.light_0.range + 1f;
		return sqrMagnitude < num * num;
	}

	// Token: 0x06004A90 RID: 19088 RVA: 0x003A8178 File Offset: 0x003A6378
	public bool method_16()
	{
		float num = Vector3.Dot(this.light_0.transform.forward, Camera.current.transform.position - this.light_0.transform.position);
		float num2 = this.light_0.range + 1f;
		return num <= num2 && Mathf.Acos(Vector3.Dot(base.transform.forward, (Camera.current.transform.position - this.light_0.transform.position).normalized)) * 57.29578f <= (this.light_0.spotAngle + 3f) * 0.5f;
	}

	// Token: 0x040040E8 RID: 16616
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x040040E9 RID: 16617
	private Light light_0;

	// Token: 0x040040EA RID: 16618
	private Shader shader_0;

	// Token: 0x040040EB RID: 16619
	private Material material_0;

	// Token: 0x040040EC RID: 16620
	private CommandBuffer commandBuffer_0;

	// Token: 0x040040ED RID: 16621
	private CommandBuffer commandBuffer_1;

	// Token: 0x040040EE RID: 16622
	[Range(1f, 64f)]
	public int SampleCount = 8;

	// Token: 0x040040EF RID: 16623
	[Range(0f, 1f)]
	public float ScatteringCoef = 0.5f;

	// Token: 0x040040F0 RID: 16624
	[Range(0f, 0.1f)]
	public float ExtinctionCoef = 0.01f;

	// Token: 0x040040F1 RID: 16625
	[Range(0f, 1f)]
	public float SkyboxExtinctionCoef = 0.9f;

	// Token: 0x040040F2 RID: 16626
	[Range(0f, 0.999f)]
	public float MieG = 0.1f;

	// Token: 0x040040F3 RID: 16627
	public bool HeightFog;

	// Token: 0x040040F4 RID: 16628
	[Range(0f, 0.5f)]
	public float HeightScale = 0.1f;

	// Token: 0x040040F5 RID: 16629
	public float GroundLevel;

	// Token: 0x040040F6 RID: 16630
	public bool Noise;

	// Token: 0x040040F7 RID: 16631
	public float NoiseScale = 0.015f;

	// Token: 0x040040F8 RID: 16632
	public float NoiseIntensity = 1f;

	// Token: 0x040040F9 RID: 16633
	public float NoiseIntensityOffset = 0.3f;

	// Token: 0x040040FA RID: 16634
	public Vector2 NoiseVelocity = new Vector2(3f, 3f);

	// Token: 0x040040FB RID: 16635
	[Tooltip("")]
	public float MaxRayLength = 400f;

	// Token: 0x040040FC RID: 16636
	private Vector4[] vector4_0 = new Vector4[4];

	// Token: 0x040040FD RID: 16637
	private bool bool_1;

	// Token: 0x040040FE RID: 16638
	private bool bool_2;

	// Token: 0x040040FF RID: 16639
	private Vector3 vector3_0;

	// Token: 0x04004100 RID: 16640
	private Quaternion quaternion_0;

	// Token: 0x04004101 RID: 16641
	private float float_0;

	// Token: 0x04004102 RID: 16642
	private float float_1;

	// Token: 0x04004103 RID: 16643
	private Matrix4x4 matrix4x4_0;

	// Token: 0x04004104 RID: 16644
	private Matrix4x4 matrix4x4_1;

	// Token: 0x04004105 RID: 16645
	private Matrix4x4 matrix4x4_2;

	// Token: 0x04004106 RID: 16646
	private Matrix4x4 matrix4x4_3;

	// Token: 0x04004107 RID: 16647
	private Matrix4x4 matrix4x4_4;

	// Token: 0x04004108 RID: 16648
	private Matrix4x4 matrix4x4_5;

	// Token: 0x04004109 RID: 16649
	private Matrix4x4 matrix4x4_6;

	// Token: 0x0400410A RID: 16650
	private Matrix4x4 matrix4x4_7;

	// Token: 0x0400410B RID: 16651
	private Vector3 vector3_1;

	// Token: 0x0400410C RID: 16652
	private Vector3 vector3_2;

	// Token: 0x0400410D RID: 16653
	private Mesh mesh_0;

	// Token: 0x0400410E RID: 16654
	private static readonly int int_0 = Shader.PropertyToID("_SampleCount");

	// Token: 0x0400410F RID: 16655
	private static readonly int int_1 = Shader.PropertyToID("_NoiseVelocity");

	// Token: 0x04004110 RID: 16656
	private static readonly int int_2 = Shader.PropertyToID("_NoiseData");

	// Token: 0x04004111 RID: 16657
	private static readonly int int_3 = Shader.PropertyToID("_MieG");

	// Token: 0x04004112 RID: 16658
	private static readonly int int_4 = Shader.PropertyToID("_VolumetricLight");

	// Token: 0x04004113 RID: 16659
	private static readonly int int_5 = Shader.PropertyToID("_ZTest");

	// Token: 0x04004114 RID: 16660
	private static readonly int int_6 = Shader.PropertyToID("_HeightFog");

	// Token: 0x04004115 RID: 16661
	private static readonly int int_7 = Shader.PropertyToID("_CameraForward");

	// Token: 0x04004116 RID: 16662
	private static readonly int int_8 = Shader.PropertyToID("_CameraDepthTexture");

	// Token: 0x04004117 RID: 16663
	private static readonly int int_9 = Shader.PropertyToID("_LightTexture0");

	// Token: 0x04004118 RID: 16664
	private static readonly int int_10 = Shader.PropertyToID("_LightPos");

	// Token: 0x04004119 RID: 16665
	private static readonly int int_11 = Shader.PropertyToID("_MyLightMatrix0");

	// Token: 0x0400411A RID: 16666
	private static readonly int int_12 = Shader.PropertyToID("_WorldViewProj");

	// Token: 0x0400411B RID: 16667
	private static readonly int int_13 = Shader.PropertyToID("_WorldView");

	// Token: 0x0400411C RID: 16668
	private static readonly int int_14 = Shader.PropertyToID("_LightColor");

	// Token: 0x0400411D RID: 16669
	private static readonly int int_15 = Shader.PropertyToID("_CosAngle");

	// Token: 0x0400411E RID: 16670
	private static readonly int int_16 = Shader.PropertyToID("_PlaneD");

	// Token: 0x0400411F RID: 16671
	private static readonly int int_17 = Shader.PropertyToID("_ConeApex");

	// Token: 0x04004120 RID: 16672
	private static readonly int int_18 = Shader.PropertyToID("_ConeAxis");

	// Token: 0x04004121 RID: 16673
	private static readonly int int_19 = Shader.PropertyToID("_MyWorld2Shadow");

	// Token: 0x04004122 RID: 16674
	private static readonly int int_20 = Shader.PropertyToID("_MaxRayLength");

	// Token: 0x04004123 RID: 16675
	private static readonly int int_21 = Shader.PropertyToID("_LightDir");

	// Token: 0x04004124 RID: 16676
	private static readonly int int_22 = Shader.PropertyToID("_FrustumCorners");

	// Token: 0x04004125 RID: 16677
	private static readonly int int_23 = Shader.PropertyToID("_ShadowStrength");
}
