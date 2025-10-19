using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Weather;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000911 RID: 2321
[ExecuteInEditMode]
[GAttribute8(20001)]
public class WaterForSSRv2 : MonoBehaviour
{
	// Token: 0x140000ED RID: 237
	// (add) Token: 0x06004B11 RID: 19217 RVA: 0x003AC8A0 File Offset: 0x003AAAA0
	// (remove) Token: 0x06004B12 RID: 19218 RVA: 0x003AC8D4 File Offset: 0x003AAAD4
	public static event Action<WaterForSSRv2> OnAdd
	{
		[CompilerGenerated]
		add
		{
			Action<WaterForSSRv2> action = WaterForSSRv2.action_0;
			Action<WaterForSSRv2> action2;
			do
			{
				action2 = action;
				Action<WaterForSSRv2> value2 = (Action<WaterForSSRv2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSRv2>>(ref WaterForSSRv2.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<WaterForSSRv2> action = WaterForSSRv2.action_0;
			Action<WaterForSSRv2> action2;
			do
			{
				action2 = action;
				Action<WaterForSSRv2> value2 = (Action<WaterForSSRv2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSRv2>>(ref WaterForSSRv2.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000EE RID: 238
	// (add) Token: 0x06004B13 RID: 19219 RVA: 0x003AC908 File Offset: 0x003AAB08
	// (remove) Token: 0x06004B14 RID: 19220 RVA: 0x003AC93C File Offset: 0x003AAB3C
	public static event Action<WaterForSSRv2> OnRemove
	{
		[CompilerGenerated]
		add
		{
			Action<WaterForSSRv2> action = WaterForSSRv2.action_1;
			Action<WaterForSSRv2> action2;
			do
			{
				action2 = action;
				Action<WaterForSSRv2> value2 = (Action<WaterForSSRv2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSRv2>>(ref WaterForSSRv2.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<WaterForSSRv2> action = WaterForSSRv2.action_1;
			Action<WaterForSSRv2> action2;
			do
			{
				action2 = action;
				Action<WaterForSSRv2> value2 = (Action<WaterForSSRv2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSRv2>>(ref WaterForSSRv2.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06004B15 RID: 19221 RVA: 0x001A9B07 File Offset: 0x001A7D07
	public void Start()
	{
		this.OnValidate();
		if (WaterForSSRv2.action_0 != null)
		{
			WaterForSSRv2.action_0(this);
		}
	}

	// Token: 0x06004B16 RID: 19222 RVA: 0x001A9B21 File Offset: 0x001A7D21
	public void OnEnable()
	{
		this.OnValidate();
		if (WaterForSSRv2.action_0 != null)
		{
			WaterForSSRv2.action_0(this);
		}
	}

	// Token: 0x06004B17 RID: 19223 RVA: 0x003AC970 File Offset: 0x003AAB70
	public void Update()
	{
		if (this.material_0 == null)
		{
			return;
		}
		float t = 0f;
		if (WeatherController.Instance != null)
		{
			t = this.ReflectionWettingFunc.Evaluate(RainController.Intensity);
		}
		this.material_0.SetFloat(this.int_19, Mathf.Lerp(this.AdditionalCubemapReflectionMinWetting, this.AdditionalCubemapReflectionMaxWetting, t));
	}

	// Token: 0x06004B18 RID: 19224 RVA: 0x003AC9D4 File Offset: 0x003AABD4
	public void OnValidate()
	{
		if (float.IsNaN(this.NormalsA.Blend) || float.IsNaN(this.NormalsB.Blend) || float.IsNaN(this.NormalsDetails0.Blend))
		{
			WaterForSSRv2.TextureBlendSetting normalsA = this.NormalsA;
			WaterForSSRv2.TextureBlendSetting normalsB = this.NormalsB;
			WaterForSSRv2.TextureBlendSetting normalsDetails = this.NormalsDetails0;
			float blend = 0.5f;
			float num = 0.5f;
			normalsDetails.Blend = blend;
			float blend2 = num;
			num = 0.5f;
			normalsB.Blend = blend2;
			normalsA.Blend = num;
		}
		float num2 = this.NormalsA.Blend + this.NormalsB.Blend + this.NormalsDetails0.Blend;
		num2 = 1f / num2;
		this.NormalsA.Blend *= num2;
		this.NormalsB.Blend *= num2;
		this.NormalsDetails0.Blend *= num2;
		if (float.IsNaN(this.FoamA.Blend) || float.IsNaN(this.FoamB.Blend))
		{
			WaterForSSRv2.TextureBlendSetting foamA = this.FoamA;
			WaterForSSRv2.TextureBlendSetting foamB = this.FoamB;
			float blend3 = 0.5f;
			float num = 0.5f;
			foamB.Blend = blend3;
			foamA.Blend = num;
		}
		num2 = this.FoamA.Blend + this.FoamB.Blend;
		num2 = 1f / num2;
		this.FoamA.Blend *= num2;
		this.FoamB.Blend *= num2;
		this.method_0();
		this.method_2();
		this.method_3();
	}

	// Token: 0x06004B19 RID: 19225 RVA: 0x003ACB50 File Offset: 0x003AAD50
	public void method_0()
	{
		this.int_0 = Shader.PropertyToID("_WaterForSSR_SavedG0");
		this.int_1 = Shader.PropertyToID("_WaterForSSR_SavedG2");
		this.int_2 = Shader.PropertyToID("_BumpMap");
		this.int_3 = Shader.PropertyToID("_BumpMapDetails");
		this.int_4 = Shader.PropertyToID("_FoamTex");
		this.int_5 = Shader.PropertyToID("_DepthVals");
		this.int_6 = Shader.PropertyToID("_BorderFadeDistVals");
		this.int_7 = Shader.PropertyToID("_Bumpiness");
		this.int_8 = Shader.PropertyToID("_DepthColorDeep");
		this.int_9 = Shader.PropertyToID("_DepthColorShallow");
		this.int_10 = Shader.PropertyToID("_FoamVals");
		this.int_11 = Shader.PropertyToID("_FoamColor");
		this.int_12 = Shader.PropertyToID("_ReflectionColor");
		this.int_13 = Shader.PropertyToID("_DiffuseColor");
		this.int_14 = Shader.PropertyToID("_ValsNormA");
		this.int_15 = Shader.PropertyToID("_ValsNormB");
		this.int_16 = Shader.PropertyToID("_ValsNormD");
		this.int_17 = Shader.PropertyToID("_ValsFoamA");
		this.int_18 = Shader.PropertyToID("_ValsFoamB");
		this.int_19 = Shader.PropertyToID("_AdditionalCubemapReflection");
		this.int_20 = Shader.PropertyToID("_RippleScale");
		this.int_21 = Shader.PropertyToID("_RippleBumpness");
		this.int_22 = Shader.PropertyToID("_FresnelVals");
		this.int_23 = Shader.PropertyToID("_RippleTex");
	}

	// Token: 0x06004B1A RID: 19226 RVA: 0x001A9B3B File Offset: 0x001A7D3B
	public void OnDisable()
	{
		if (WaterForSSRv2.action_1 != null)
		{
			WaterForSSRv2.action_1(this);
		}
	}

	// Token: 0x06004B1B RID: 19227 RVA: 0x001A9B4F File Offset: 0x001A7D4F
	public void OnDestroy()
	{
		if (WaterForSSRv2.action_1 != null)
		{
			WaterForSSRv2.action_1(this);
		}
		Class679.Class679_0.method_2(this);
	}

	// Token: 0x06004B1C RID: 19228 RVA: 0x001A9B6E File Offset: 0x001A7D6E
	public void InitBuffer(CommandBuffer buffer, Camera currentCamera)
	{
		this.method_3();
		this.method_1(currentCamera);
		this.RenderBuffer(buffer, currentCamera);
	}

	// Token: 0x06004B1D RID: 19229 RVA: 0x003ACCE0 File Offset: 0x003AAEE0
	public void method_1(Camera currentCamera)
	{
		if (this.renderTargetIdentifier_0 == null)
		{
			this.renderTargetIdentifier_0 = new RenderTargetIdentifier[]
			{
				BuiltinRenderTextureType.GBuffer0,
				BuiltinRenderTextureType.GBuffer1,
				BuiltinRenderTextureType.GBuffer2,
				currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3,
				Class679.Class679_0.method_1(currentCamera, this)
			};
			return;
		}
		this.renderTargetIdentifier_0[3] = (currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3);
		this.renderTargetIdentifier_0[4] = Class679.Class679_0.method_1(currentCamera, this);
	}

	// Token: 0x06004B1E RID: 19230 RVA: 0x003ACD98 File Offset: 0x003AAF98
	public void RenderBuffer(CommandBuffer buffer, Camera currentCamera)
	{
		if (this.material_0 == null)
		{
			this.method_3();
		}
		this.method_4();
		if (this.renderTargetIdentifier_0 == null)
		{
			this.method_1(currentCamera);
		}
		buffer.GetTemporaryRT(this.int_0, -1, -1, 16, FilterMode.Point, RenderTextureFormat.ARGB32);
		buffer.Blit(BuiltinRenderTextureType.GBuffer0, this.int_0);
		buffer.SetGlobalTexture(this.int_0, this.int_0);
		buffer.GetTemporaryRT(this.int_1, -1, -1, 16, FilterMode.Point, RenderTextureFormat.ARGB32);
		buffer.Blit(BuiltinRenderTextureType.GBuffer2, this.int_1);
		buffer.SetGlobalTexture(this.int_1, this.int_1);
		buffer.SetRenderTarget(this.renderTargetIdentifier_0, BuiltinRenderTextureType.CameraTarget);
		for (int i = 0; i < this.list_0.Count; i++)
		{
			buffer.DrawMesh(this.list_0[i].Mesh, this.list_0[i].Matrix, this.material_0, 0, 0);
		}
		buffer.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.ResolvedDepth);
		for (int j = 0; j < this.list_0.Count; j++)
		{
			buffer.DrawMesh(this.list_0[j].Mesh, this.list_0[j].Matrix, this.material_0, 0, 1);
		}
		buffer.ReleaseTemporaryRT(this.int_0);
		buffer.ReleaseTemporaryRT(this.int_1);
	}

	// Token: 0x06004B1F RID: 19231 RVA: 0x003ACF18 File Offset: 0x003AB118
	public bool IsCorrectLayer(int cullingMask)
	{
		if (this.WaterPlanes.Length == 0)
		{
			return false;
		}
		MeshFilter meshFilter = this.WaterPlanes[0];
		if (meshFilter == null)
		{
			return false;
		}
		int layer = meshFilter.gameObject.layer;
		return cullingMask == (cullingMask | 1 << layer);
	}

	// Token: 0x06004B20 RID: 19232 RVA: 0x003ACF60 File Offset: 0x003AB160
	public void method_2()
	{
		WaterForSSRv2.Class667 @class = new WaterForSSRv2.Class667();
		@class.waterForSSRv2_0 = this;
		if (this.WaterPlanes.Length == 0)
		{
			return;
		}
		if (this.list_0 == null)
		{
			this.list_0 = new List<WaterForSSRv2.GClass984>();
			for (int i = 0; i < this.WaterPlanes.Length; i++)
			{
				if (this.WaterPlanes[i] != null)
				{
					WaterForSSRv2.GClass984 item = new WaterForSSRv2.GClass984(this.WaterPlanes[i].sharedMesh, this.WaterPlanes[i].gameObject.transform.localToWorldMatrix);
					this.list_0.Add(item);
				}
			}
			return;
		}
		@class.i = 0;
		while (@class.i < this.WaterPlanes.Length)
		{
			if (this.WaterPlanes[@class.i] != null)
			{
				List<WaterForSSRv2.GClass984> list = this.list_0;
				Predicate<WaterForSSRv2.GClass984> match;
				if ((match = @class.predicate_0) == null)
				{
					match = (@class.predicate_0 = new Predicate<WaterForSSRv2.GClass984>(@class.method_0));
				}
				list.Find(match).Matrix = this.WaterPlanes[@class.i].gameObject.transform.localToWorldMatrix;
			}
			int i2 = @class.i;
			@class.i = i2 + 1;
		}
	}

	// Token: 0x06004B21 RID: 19233 RVA: 0x003AD080 File Offset: 0x003AB280
	public void method_3()
	{
		if (this.material_0 == null)
		{
			this.material_0 = new Material(this.WaterShader);
		}
		this.NormalsDetails.mipMapBias = this.NormalsDetailsMipMapBias;
		this.material_0.SetTexture(this.int_2, this.Normals);
		this.material_0.SetTexture(this.int_3, this.NormalsDetails);
		this.material_0.SetTexture(this.int_4, this.Foam);
		this.material_0.SetVector(this.int_5, new Vector4(this.DepthFade, this.DepthRefractions, this.DepthColorFade, this.BorderFade));
		this.material_0.SetVector(this.int_6, new Vector4(this.BorderFadeDistStart, 1f / this.BorderFadeDistRange));
		this.material_0.SetFloat(this.int_7, this.Bumpiness);
		this.material_0.SetColor(this.int_8, this.DepthColorDeep);
		this.material_0.SetColor(this.int_9, this.DepthColorShallow);
		this.material_0.SetVector(this.int_10, new Vector4(this.FoamSize, 1f / this.FoamSize, this.FoamIntensity));
		this.material_0.SetColor(this.int_11, this.FoamColor);
		this.material_0.SetColor(this.int_12, this.ReflectionColor);
		this.material_0.SetColor(this.int_13, this.DiffuseColor);
		this.material_0.SetVector(this.int_14, this.NormalsA.GetVals());
		this.material_0.SetVector(this.int_15, this.NormalsB.GetVals());
		this.material_0.SetVector(this.int_16, this.NormalsDetails0.GetVals());
		this.material_0.SetVector(this.int_17, this.FoamA.GetVals());
		this.material_0.SetVector(this.int_18, this.FoamB.GetVals());
		this.method_4();
		this.material_0.SetFloat(this.int_20, this.RippleScale);
		this.material_0.SetFloat(this.int_21, this.RippleBumpness);
		this.material_0.SetVector(this.int_22, new Vector4(this.FresnelIntensity, this.FresnelPower));
		this.material_0.SetTexture(this.int_23, this.RippleTexture);
	}

	// Token: 0x06004B22 RID: 19234 RVA: 0x003AD30C File Offset: 0x003AB50C
	public void method_4()
	{
		if (WeatherController.Instance != null)
		{
			this.float_0 = this.ReflectionWettingFunc.Evaluate(RainController.Intensity);
		}
		if (Math.Abs(this.float_0 - this.float_1) < 0.01f)
		{
			return;
		}
		this.float_1 = this.float_0;
		this.material_0.SetFloat(this.int_19, Mathf.Lerp(this.AdditionalCubemapReflectionMinWetting, this.AdditionalCubemapReflectionMaxWetting, this.float_0));
	}

	// Token: 0x040041C2 RID: 16834
	[CompilerGenerated]
	private static Action<WaterForSSRv2> action_0;

	// Token: 0x040041C3 RID: 16835
	[CompilerGenerated]
	private static Action<WaterForSSRv2> action_1;

	// Token: 0x040041C4 RID: 16836
	public Shader WaterShader;

	// Token: 0x040041C5 RID: 16837
	public Texture2D RippleTexture;

	// Token: 0x040041C6 RID: 16838
	[Space]
	[Header("Textures")]
	public Texture Normals;

	// Token: 0x040041C7 RID: 16839
	public Texture NormalsDetails;

	// Token: 0x040041C8 RID: 16840
	public float NormalsDetailsMipMapBias;

	// Token: 0x040041C9 RID: 16841
	public Texture Foam;

	// Token: 0x040041CA RID: 16842
	[Space(32f)]
	[Header("Layers Settings")]
	public WaterForSSRv2.TextureBlendSetting NormalsA;

	// Token: 0x040041CB RID: 16843
	public WaterForSSRv2.TextureBlendSetting NormalsB;

	// Token: 0x040041CC RID: 16844
	public WaterForSSRv2.TextureBlendSetting NormalsDetails0;

	// Token: 0x040041CD RID: 16845
	[Space]
	public WaterForSSRv2.TextureBlendSetting FoamA;

	// Token: 0x040041CE RID: 16846
	public WaterForSSRv2.TextureBlendSetting FoamB;

	// Token: 0x040041CF RID: 16847
	[Space(32f)]
	[Header("Depth Settings")]
	public float BorderFade;

	// Token: 0x040041D0 RID: 16848
	public float BorderFadeDistStart;

	// Token: 0x040041D1 RID: 16849
	public float BorderFadeDistRange;

	// Token: 0x040041D2 RID: 16850
	public float DepthFade;

	// Token: 0x040041D3 RID: 16851
	public float DepthColorFade;

	// Token: 0x040041D4 RID: 16852
	public float DepthRefractions;

	// Token: 0x040041D5 RID: 16853
	[ColorUsage(false)]
	public Color DepthColorDeep;

	// Token: 0x040041D6 RID: 16854
	[ColorUsage(false)]
	public Color DepthColorShallow;

	// Token: 0x040041D7 RID: 16855
	[Space(32f)]
	[Header("Other")]
	public float Bumpiness;

	// Token: 0x040041D8 RID: 16856
	[Space]
	public float RippleScale;

	// Token: 0x040041D9 RID: 16857
	public float RippleBumpness;

	// Token: 0x040041DA RID: 16858
	[Space]
	public float FoamSize;

	// Token: 0x040041DB RID: 16859
	public float FoamIntensity;

	// Token: 0x040041DC RID: 16860
	[ColorUsage(false)]
	public Color FoamColor;

	// Token: 0x040041DD RID: 16861
	[Space]
	[Range(0f, 1f)]
	public float FresnelIntensity = 0.9f;

	// Token: 0x040041DE RID: 16862
	public float FresnelPower = 5f;

	// Token: 0x040041DF RID: 16863
	[Space]
	public float AdditionalCubemapReflectionMinWetting = 0.05f;

	// Token: 0x040041E0 RID: 16864
	public float AdditionalCubemapReflectionMaxWetting = 0.35f;

	// Token: 0x040041E1 RID: 16865
	public AnimationCurve ReflectionWettingFunc = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040041E2 RID: 16866
	public Color ReflectionColor;

	// Token: 0x040041E3 RID: 16867
	public Color DiffuseColor;

	// Token: 0x040041E4 RID: 16868
	public MeshFilter[] WaterPlanes = new MeshFilter[0];

	// Token: 0x040041E5 RID: 16869
	private List<WaterForSSRv2.GClass984> list_0;

	// Token: 0x040041E6 RID: 16870
	private Material material_0;

	// Token: 0x040041E7 RID: 16871
	private float float_0;

	// Token: 0x040041E8 RID: 16872
	private float float_1 = -1f;

	// Token: 0x040041E9 RID: 16873
	private RenderTargetIdentifier[] renderTargetIdentifier_0;

	// Token: 0x040041EA RID: 16874
	private int int_0;

	// Token: 0x040041EB RID: 16875
	private int int_1;

	// Token: 0x040041EC RID: 16876
	private int int_2;

	// Token: 0x040041ED RID: 16877
	private int int_3;

	// Token: 0x040041EE RID: 16878
	private int int_4;

	// Token: 0x040041EF RID: 16879
	private int int_5;

	// Token: 0x040041F0 RID: 16880
	private int int_6;

	// Token: 0x040041F1 RID: 16881
	private int int_7;

	// Token: 0x040041F2 RID: 16882
	private int int_8;

	// Token: 0x040041F3 RID: 16883
	private int int_9;

	// Token: 0x040041F4 RID: 16884
	private int int_10;

	// Token: 0x040041F5 RID: 16885
	private int int_11;

	// Token: 0x040041F6 RID: 16886
	private int int_12;

	// Token: 0x040041F7 RID: 16887
	private int int_13;

	// Token: 0x040041F8 RID: 16888
	private int int_14;

	// Token: 0x040041F9 RID: 16889
	private int int_15;

	// Token: 0x040041FA RID: 16890
	private int int_16;

	// Token: 0x040041FB RID: 16891
	private int int_17;

	// Token: 0x040041FC RID: 16892
	private int int_18;

	// Token: 0x040041FD RID: 16893
	private int int_19;

	// Token: 0x040041FE RID: 16894
	private int int_20;

	// Token: 0x040041FF RID: 16895
	private int int_21;

	// Token: 0x04004200 RID: 16896
	private int int_22;

	// Token: 0x04004201 RID: 16897
	private int int_23;

	// Token: 0x020025B3 RID: 9651
	public class GClass984
	{
		// Token: 0x060117AD RID: 71597 RVA: 0x00235A80 File Offset: 0x00233C80
		public GClass984(Mesh mesh, Matrix4x4 matrix)
		{
			this.Mesh = mesh;
			this.Matrix = matrix;
		}

		// Token: 0x0400DDCE RID: 56782
		public Mesh Mesh;

		// Token: 0x0400DDCF RID: 56783
		public Matrix4x4 Matrix;
	}

	// Token: 0x020025B4 RID: 9652
	[Serializable]
	public class TextureBlendSetting
	{
		// Token: 0x060117AE RID: 71598 RVA: 0x00235A96 File Offset: 0x00233C96
		public Vector4 GetVals()
		{
			return new Vector4(this.MovementDirection.x, this.MovementDirection.y, this.Scale, this.Blend);
		}

		// Token: 0x0400DDD0 RID: 56784
		public float Scale = 0.1f;

		// Token: 0x0400DDD1 RID: 56785
		public Vector2 MovementDirection = Vector2.one;

		// Token: 0x0400DDD2 RID: 56786
		[Range(0f, 1f)]
		public float Blend = 0.5f;
	}

	// Token: 0x020025B5 RID: 9653
	[CompilerGenerated]
	public class Class667
	{
		// Token: 0x060117B1 RID: 71601 RVA: 0x00235AF0 File Offset: 0x00233CF0
		public bool method_0(WaterForSSRv2.GClass984 x)
		{
			return x.Mesh == this.waterForSSRv2_0.WaterPlanes[this.i].sharedMesh;
		}

		// Token: 0x0400DDD3 RID: 56787
		public WaterForSSRv2 waterForSSRv2_0;

		// Token: 0x0400DDD4 RID: 56788
		public int i;

		// Token: 0x0400DDD5 RID: 56789
		public Predicate<WaterForSSRv2.GClass984> predicate_0;
	}
}
