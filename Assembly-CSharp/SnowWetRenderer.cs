using System;
using Comfort.Common;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200092F RID: 2351
[ExecuteInEditMode]
public class SnowWetRenderer : MonoBehaviour
{
	// Token: 0x17000B2D RID: 2861
	// (get) Token: 0x06004C20 RID: 19488 RVA: 0x001AA8CD File Offset: 0x001A8ACD
	// (set) Token: 0x06004C21 RID: 19489 RVA: 0x001AA8D5 File Offset: 0x001A8AD5
	public bool WinterShow
	{
		get
		{
			return this.bool_0;
		}
		set
		{
			if (this.bool_0 == value)
			{
				return;
			}
			this.bool_0 = value;
			this.bool_1 = false;
		}
	}

	// Token: 0x06004C22 RID: 19490 RVA: 0x001AA8EF File Offset: 0x001A8AEF
	public void OnValidate()
	{
		this.method_0();
		if (base.isActiveAndEnabled)
		{
			this.method_2();
		}
	}

	// Token: 0x06004C23 RID: 19491 RVA: 0x001AA906 File Offset: 0x001A8B06
	public void Start()
	{
		this.method_0();
		this.method_1();
		this.method_2();
	}

	// Token: 0x06004C24 RID: 19492 RVA: 0x003B03BC File Offset: 0x003AE5BC
	public bool method_0()
	{
		LevelSettings instance = Singleton<LevelSettings>.Instance;
		if (instance == null)
		{
			this.levelSettings_0 = null;
			this.vector3_0 = default(Vector3);
			this.vector3_0 = default(Vector3);
			this.float_0 = 1f;
			this.vector2_0 = default(Vector2);
			this.vector2_1 = default(Vector2);
			return false;
		}
		if (this.levelSettings_0 == instance)
		{
			return true;
		}
		this.levelSettings_0 = instance;
		Bounds rainBounds = this.levelSettings_0.RainBounds;
		this.vector3_0 = rainBounds.center - rainBounds.size;
		this.vector3_1 = rainBounds.center + rainBounds.size;
		this.float_0 = (this.vector3_1.x - this.vector3_0.x + this.vector3_1.z - this.vector3_0.z) / 8f;
		Vector3 vector = rainBounds.size * 2f;
		this.vector2_0 = new Vector2(vector.x / this._textureTilingFactor.x, vector.z / this._textureTilingFactor.y);
		this.vector2_1 = new Vector2(vector.x / this._noiseTilingFactor.x, vector.z / this._noiseTilingFactor.y);
		return true;
	}

	// Token: 0x06004C25 RID: 19493 RVA: 0x003B0518 File Offset: 0x003AE718
	public void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_3));
		this.method_0();
		CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
		if (instance != null)
		{
			instance.OnScreenChanged += SnowWetRenderer.smethod_0;
		}
		SnowWetRenderer.smethod_1();
	}

	// Token: 0x06004C26 RID: 19494 RVA: 0x003B056C File Offset: 0x003AE76C
	public void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_3));
		this.levelSettings_0 = null;
		CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
		if (instance != null)
		{
			instance.OnScreenChanged -= SnowWetRenderer.smethod_0;
		}
		SnowWetRenderer.smethod_0(EEftScreenType.None);
	}

	// Token: 0x06004C27 RID: 19495 RVA: 0x001AA91B File Offset: 0x001A8B1B
	public static void smethod_0(EEftScreenType screenType)
	{
		if (screenType == EEftScreenType.BattleUI)
		{
			Shader.EnableKeyword("SNOW_GLITTERS");
			return;
		}
		Shader.DisableKeyword("SNOW_GLITTERS");
	}

	// Token: 0x06004C28 RID: 19496 RVA: 0x003B05C4 File Offset: 0x003AE7C4
	public static void smethod_1()
	{
		CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
		SnowWetRenderer.smethod_0((instance == null || instance.CurrentScreenController == null) ? EEftScreenType.None : instance.CurrentScreenController.ScreenType);
	}

	// Token: 0x06004C29 RID: 19497 RVA: 0x001AA937 File Offset: 0x001A8B37
	public void method_1()
	{
		this._wetMesh = SnowWetRenderer.smethod_2();
		this.gclass1001_1.DestroyBuffers();
		this.gclass1001_0.DestroyBuffers();
	}

	// Token: 0x06004C2A RID: 19498 RVA: 0x003B05F8 File Offset: 0x003AE7F8
	public void method_2()
	{
		if (!this.bool_1)
		{
			this.bool_1 = true;
			if (this.bool_0)
			{
				Shader.EnableKeyword("WINTER_SNOW");
			}
			else
			{
				Shader.DisableKeyword("WINTER_SNOW");
			}
		}
		Shader.SetGlobalFloat(SnowWetRenderer.int_0, this.WetBias);
		Shader.SetGlobalFloat(SnowWetRenderer.int_1, this.Wetting);
		Shader.SetGlobalVector(SnowWetRenderer.int_2, this.SpringSnowFactor);
		Shader.SetGlobalColor(SnowWetRenderer.int_3, this.DiffuseColor);
		Shader.SetGlobalColor(SnowWetRenderer.int_4, this.SpecColor);
		Shader.SetGlobalFloat(SnowWetRenderer.int_11, this.Opaqueness);
		Shader.SetGlobalFloat(SnowWetRenderer.int_12, this.WetFactor);
		Shader.SetGlobalFloat(SnowWetRenderer.int_13, this.WetAngleMin);
		Shader.SetGlobalFloat(SnowWetRenderer.int_14, this.WetAngleMax);
		Shader.SetGlobalFloat(SnowWetRenderer.int_15, this.SnowTransition);
		Shader.SetGlobalTexture(SnowWetRenderer.int_21, this.AlbedoTex);
		Shader.SetGlobalTexture(SnowWetRenderer.int_22, this.NoiseMap);
		Shader.SetGlobalVector(SnowWetRenderer.int_17, this.vector3_0);
		Shader.SetGlobalVector(SnowWetRenderer.int_18, this.vector3_1);
		Shader.SetGlobalFloat(SnowWetRenderer.int_19, this.float_0);
		Shader.SetGlobalVector(SnowWetRenderer.int_20, this.vector2_0);
		Shader.SetGlobalVector(SnowWetRenderer.int_23, this.ScreenNoiseTiling);
		Shader.SetGlobalVector(SnowWetRenderer.int_24, this.SnowSpecularFactor);
		Shader.SetGlobalFloat(SnowWetRenderer.int_25, this.GlitterThreshold);
		Shader.SetGlobalFloat(SnowWetRenderer.int_26, this.GlitterIntensity);
		Shader.SetGlobalFloat(SnowWetRenderer.int_28, this.StormEnabled ? 1f : 0f);
		Shader.SetGlobalFloat(SnowWetRenderer.int_29, this._DampingDistance);
	}

	// Token: 0x06004C2B RID: 19499 RVA: 0x001AA95A File Offset: 0x001A8B5A
	public void Update()
	{
		Class679 class679_ = Class679.Class679_0;
		if (class679_ != null)
		{
			class679_.Update();
		}
		this.method_0();
		this.method_2();
	}

	// Token: 0x06004C2C RID: 19500 RVA: 0x003B07BC File Offset: 0x003AE9BC
	public void method_3(Camera currentCamera)
	{
		CameraClass instance = CameraClass.Instance;
		if (!(currentCamera == instance.Camera) && !(currentCamera == instance.OpticCameraManager.Camera))
		{
			return;
		}
		GInterface29 controller = Class443.Controller;
		if (controller == null)
		{
			return;
		}
		if (controller.Status == ESeasonStatus.Summer)
		{
			return;
		}
		Struct160 @struct = Class679.Class679_0.method_0(currentCamera, this);
		this.method_4(@struct);
		this.method_5(@struct);
	}

	// Token: 0x06004C2D RID: 19501 RVA: 0x003B0824 File Offset: 0x003AEA24
	public void method_4(in Struct160 data)
	{
		CommandBuffer commandBuffer;
		if (!this.gclass1001_0.UpdateOnPreCullRender(out commandBuffer))
		{
			return;
		}
		commandBuffer.Clear();
		commandBuffer.SetGlobalTexture(SnowWetRenderer.int_30, data.RenderTexture_1);
		commandBuffer.SetRandomWriteTarget(4, data.RenderTexture_1);
	}

	// Token: 0x06004C2E RID: 19502 RVA: 0x003B0870 File Offset: 0x003AEA70
	public void method_5(in Struct160 data)
	{
		CommandBuffer commandBuffer;
		if (!this.gclass1001_1.UpdateOnPreCullRender(out commandBuffer))
		{
			return;
		}
		commandBuffer.Clear();
		SnowWetRenderer.smethod_1();
		commandBuffer.GetTemporaryRT(SnowWetRenderer.int_16, -1, -1, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
		commandBuffer.SetGlobalTexture(SnowWetRenderer.int_10, BuiltinRenderTextureType.GBuffer2);
		commandBuffer.Blit(BuiltinRenderTextureType.GBuffer0, SnowWetRenderer.int_16, this._snowCopyMaterial);
		commandBuffer.ClearRandomWriteTargets();
		commandBuffer.SetGlobalTexture(SnowWetRenderer.int_6, this.SpecularMap);
		commandBuffer.SetGlobalTexture(SnowWetRenderer.int_7, this.BumpMap);
		commandBuffer.SetGlobalVector(SnowWetRenderer.int_5, this.vector2_1);
		commandBuffer.SetGlobalFloat(SnowWetRenderer.int_8, this.Glossness);
		commandBuffer.SetGlobalTexture(SnowWetRenderer.int_27, data.RenderTexture_1);
		commandBuffer.SetGlobalTexture(SnowWetRenderer.int_16, SnowWetRenderer.int_16);
		commandBuffer.GetTemporaryRT(SnowWetRenderer._wetOffMask, -1, -1, 0, FilterMode.Point, RenderTextureFormat.R8);
		commandBuffer.SetRenderTarget(SnowWetRenderer._wetOffMask);
		commandBuffer.ClearRenderTarget(false, true, Color.black);
		commandBuffer.SetRenderTarget(data.RenderTargetIdentifier_0, BuiltinRenderTextureType.CameraTarget);
		commandBuffer.DrawMesh(this._wetMesh, Matrix4x4.identity, this.method_6());
		commandBuffer.ReleaseTemporaryRT(SnowWetRenderer.int_16);
		commandBuffer.SetRenderTarget(data.RenderTexture_1);
		commandBuffer.ClearRenderTarget(false, true, Color.black);
		if (!WetRenderer.WetOffMaskUsed)
		{
			commandBuffer.ReleaseTemporaryRT(SnowWetRenderer._wetOffMask);
		}
	}

	// Token: 0x06004C2F RID: 19503 RVA: 0x001AA979 File Offset: 0x001A8B79
	public void SetDebugRain(bool debug)
	{
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		if (!debug)
		{
			this.method_2();
		}
	}

	// Token: 0x06004C30 RID: 19504 RVA: 0x001AA98D File Offset: 0x001A8B8D
	public Material method_6()
	{
		if (this._wetMaterial != null)
		{
			return this._wetMaterial;
		}
		this._wetMaterial = new Material(this.WetShader);
		return this._wetMaterial;
	}

	// Token: 0x06004C31 RID: 19505 RVA: 0x003B09F0 File Offset: 0x003AEBF0
	public static Mesh smethod_2()
	{
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, -0.1f),
			new Vector3(-1f, 1f, -0.1f),
			new Vector3(1f, 1f, -0.1f),
			new Vector3(1f, -1f, -0.1f)
		};
		int[] triangles = new int[]
		{
			0,
			2,
			1,
			0,
			3,
			2
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(3f, 0f),
			new Vector2(2f, 0f),
			new Vector2(1f, 0f)
		};
		Mesh mesh = new Mesh();
		mesh.name = "WetRenderer CreateQuad";
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 2.1474836E+09f);
		mesh.bounds = bounds;
		return mesh;
	}

	// Token: 0x06004C32 RID: 19506 RVA: 0x001AA9BB File Offset: 0x001A8BBB
	public void OnDestroy()
	{
		Class679.Class679_0.method_2(this);
		UnityEngine.Object.DestroyImmediate(this._wetMesh);
	}

	// Token: 0x06004C33 RID: 19507 RVA: 0x003B0B28 File Offset: 0x003AED28
	public static Mesh smethod_3(int count)
	{
		Vector3[] array = new Vector3[count * 4];
		Vector2[] array2 = new Vector2[count * 4];
		Vector2[] array3 = new Vector2[count * 4];
		Vector2[] array4 = new Vector2[count * 4];
		int[] array5 = new int[count * 6];
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector = new Vector2
			{
				x = UnityEngine.Random.value * 2f - 1f,
				y = UnityEngine.Random.value * 2f - 1f
			};
			Vector2 vector2 = new Vector2
			{
				x = UnityEngine.Random.value,
				y = UnityEngine.Random.value
			};
			array[num] = new Vector3(-1f, -1f, 0f);
			array2[num] = vector;
			array3[num] = new Vector2(0f, 0f);
			array4[num] = vector2;
			num++;
			array[num] = new Vector3(-1f, 1f, 0f);
			array2[num] = vector;
			array3[num] = new Vector2(0f, 1f);
			array4[num] = vector2;
			num++;
			array[num] = new Vector3(1f, 1f, 0f);
			array2[num] = vector;
			array3[num] = new Vector2(1f, 1f);
			array4[num] = vector2;
			num++;
			array[num] = new Vector3(1f, -1f, 0f);
			array2[num] = vector;
			array3[num] = new Vector2(1f, 0f);
			array4[num] = vector2;
			num++;
			int num3 = i * 4;
			array5[num2] = num3;
			array5[num2 + 1] = num3 + 2;
			array5[num2 + 2] = num3 + 1;
			array5[num2 + 3] = num3;
			array5[num2 + 4] = num3 + 3;
			array5[num2 + 5] = num3 + 2;
			num2 += 6;
		}
		Mesh mesh = new Mesh();
		mesh.name = "Sparklings mesh";
		mesh.vertices = array;
		mesh.uv = array3;
		mesh.uv2 = array2;
		mesh.uv3 = array4;
		mesh.SetIndices(array5, MeshTopology.Triangles, 0);
		return mesh;
	}

	// Token: 0x04004346 RID: 17222
	public Shader WetShader;

	// Token: 0x04004347 RID: 17223
	[Range(0f, 1f)]
	public float Wetting;

	// Token: 0x04004348 RID: 17224
	public Vector3 SpringSnowFactor = SeasonsSettingsClass.SpringSnowFactorDefault;

	// Token: 0x04004349 RID: 17225
	public Color DiffuseColor;

	// Token: 0x0400434A RID: 17226
	public Color SpecColor;

	// Token: 0x0400434B RID: 17227
	public float WetFactor = 1000f;

	// Token: 0x0400434C RID: 17228
	public float WetBias = 0.0016f;

	// Token: 0x0400434D RID: 17229
	public float Opaqueness = 1f;

	// Token: 0x0400434E RID: 17230
	public Material _wetMaterial;

	// Token: 0x0400434F RID: 17231
	public Material _snowCopyMaterial;

	// Token: 0x04004350 RID: 17232
	public Mesh _wetMesh;

	// Token: 0x04004351 RID: 17233
	public Material _snowSparkling;

	// Token: 0x04004352 RID: 17234
	public int SparklingsCount = 100;

	// Token: 0x04004353 RID: 17235
	private bool bool_0;

	// Token: 0x04004354 RID: 17236
	private bool bool_1;

	// Token: 0x04004355 RID: 17237
	private const string string_0 = "WINTER_SNOW";

	// Token: 0x04004356 RID: 17238
	private static readonly int int_0 = Shader.PropertyToID("_SurfaceSnowBias");

	// Token: 0x04004357 RID: 17239
	private static readonly int int_1 = Shader.PropertyToID("_SurfaceSnowIntensity");

	// Token: 0x04004358 RID: 17240
	private static readonly int int_2 = Shader.PropertyToID("_SpringSnowFactor");

	// Token: 0x04004359 RID: 17241
	private static readonly int int_3 = Shader.PropertyToID("_SurfaceSnowDiffuseColor");

	// Token: 0x0400435A RID: 17242
	private static readonly int int_4 = Shader.PropertyToID("_SurfaceSnowSpecColor");

	// Token: 0x0400435B RID: 17243
	private static readonly int int_5 = Shader.PropertyToID("_NoiseTiling");

	// Token: 0x0400435C RID: 17244
	private static readonly int int_6 = Shader.PropertyToID("_SpecularMap");

	// Token: 0x0400435D RID: 17245
	private static readonly int int_7 = Shader.PropertyToID("_BumpMap");

	// Token: 0x0400435E RID: 17246
	private static readonly int int_8 = Shader.PropertyToID("_Glossness");

	// Token: 0x0400435F RID: 17247
	public static readonly int _wetOffMask = Shader.PropertyToID("wetOffMask");

	// Token: 0x04004360 RID: 17248
	private const string string_1 = "SNOW_GLITTERS";

	// Token: 0x04004361 RID: 17249
	private static readonly int int_9 = Shader.PropertyToID("_SnowGlitterMask");

	// Token: 0x04004362 RID: 17250
	private static readonly int int_10 = Shader.PropertyToID("_SnowNormalMap");

	// Token: 0x04004363 RID: 17251
	private static readonly int int_11 = Shader.PropertyToID("_Opaqueness");

	// Token: 0x04004364 RID: 17252
	private static readonly int int_12 = Shader.PropertyToID("_SurfaceWetFactor");

	// Token: 0x04004365 RID: 17253
	private static readonly int int_13 = Shader.PropertyToID("_WetAngleMin");

	// Token: 0x04004366 RID: 17254
	private static readonly int int_14 = Shader.PropertyToID("_WetAngleMax");

	// Token: 0x04004367 RID: 17255
	private static readonly int int_15 = Shader.PropertyToID("_SnowTransition");

	// Token: 0x04004368 RID: 17256
	private static readonly int int_16 = Shader.PropertyToID("_ScreenSpaceNormalAndAlphaMask");

	// Token: 0x04004369 RID: 17257
	private static readonly int int_17 = Shader.PropertyToID("_MapBoundsMin");

	// Token: 0x0400436A RID: 17258
	private static readonly int int_18 = Shader.PropertyToID("_MapBoundsMax");

	// Token: 0x0400436B RID: 17259
	private static readonly int int_19 = Shader.PropertyToID("_MapDownscale");

	// Token: 0x0400436C RID: 17260
	private static readonly int int_20 = Shader.PropertyToID("_TextureTiling");

	// Token: 0x0400436D RID: 17261
	private static readonly int int_21 = Shader.PropertyToID("_AlbedoTex");

	// Token: 0x0400436E RID: 17262
	private static readonly int int_22 = Shader.PropertyToID("_NoiseMap");

	// Token: 0x0400436F RID: 17263
	private static readonly int int_23 = Shader.PropertyToID("_ScreenNoiseTiling");

	// Token: 0x04004370 RID: 17264
	private static readonly int int_24 = Shader.PropertyToID("_SnowSpecularFactor");

	// Token: 0x04004371 RID: 17265
	private static readonly int int_25 = Shader.PropertyToID("_GlitterThreshold");

	// Token: 0x04004372 RID: 17266
	private static readonly int int_26 = Shader.PropertyToID("_GlitterIntensity");

	// Token: 0x04004373 RID: 17267
	private static readonly int int_27 = Shader.PropertyToID("_DisableSnowMask");

	// Token: 0x04004374 RID: 17268
	private static readonly int int_28 = Shader.PropertyToID("_StormEnabled");

	// Token: 0x04004375 RID: 17269
	private static readonly int int_29 = Shader.PropertyToID("_DampingDistance");

	// Token: 0x04004376 RID: 17270
	private static readonly int int_30 = Shader.PropertyToID("_swampSnowIgnoreMask");

	// Token: 0x04004377 RID: 17271
	private readonly GClass1001 gclass1001_0 = new GClass1001("Swamp", CameraEvent.BeforeGBuffer);

	// Token: 0x04004378 RID: 17272
	private readonly GClass1001 gclass1001_1 = new GClass1001("Snow", CameraEvent.BeforeReflections);

	// Token: 0x04004379 RID: 17273
	public bool StormEnabled;

	// Token: 0x0400437A RID: 17274
	public float WetAngleMin;

	// Token: 0x0400437B RID: 17275
	public float WetAngleMax;

	// Token: 0x0400437C RID: 17276
	public float SnowTransition = 0.05f;

	// Token: 0x0400437D RID: 17277
	[SerializeField]
	[HideInInspector]
	private Vector2 _textureTilingFactor = new Vector2(1f, 1f);

	// Token: 0x0400437E RID: 17278
	[SerializeField]
	[HideInInspector]
	private Vector2 _noiseTilingFactor = new Vector2(1f, 1f);

	// Token: 0x0400437F RID: 17279
	private Vector2 vector2_0;

	// Token: 0x04004380 RID: 17280
	private Vector2 vector2_1;

	// Token: 0x04004381 RID: 17281
	private Vector3 vector3_0;

	// Token: 0x04004382 RID: 17282
	private Vector3 vector3_1;

	// Token: 0x04004383 RID: 17283
	private float float_0 = 1f;

	// Token: 0x04004384 RID: 17284
	private LevelSettings levelSettings_0;

	// Token: 0x04004385 RID: 17285
	public float _DampingDistance = 100f;

	// Token: 0x04004386 RID: 17286
	private const float float_1 = 4f;

	// Token: 0x04004387 RID: 17287
	public Texture2D AlbedoTex;

	// Token: 0x04004388 RID: 17288
	public Texture2D SpecularMap;

	// Token: 0x04004389 RID: 17289
	public Texture2D BumpMap;

	// Token: 0x0400438A RID: 17290
	public Texture2D NoiseMap;

	// Token: 0x0400438B RID: 17291
	public Vector2 ScreenNoiseTiling = new Vector2(1f, 1f);

	// Token: 0x0400438C RID: 17292
	public float Glossness = 0.001f;

	// Token: 0x0400438D RID: 17293
	public Vector4 SnowSpecularFactor = new Vector4(0.7f, 1f, 1.5f, 0f);

	// Token: 0x0400438E RID: 17294
	[Range(0f, 1f)]
	public float GlitterThreshold = 1f;

	// Token: 0x0400438F RID: 17295
	[Range(0f, 10f)]
	public float GlitterIntensity = 1f;
}
