using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Weather;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000910 RID: 2320
[ExecuteInEditMode]
[GAttribute8(20001)]
public class WaterForSSR : MonoBehaviour
{
	// Token: 0x140000EB RID: 235
	// (add) Token: 0x06004AFE RID: 19198 RVA: 0x003ABDCC File Offset: 0x003A9FCC
	// (remove) Token: 0x06004AFF RID: 19199 RVA: 0x003ABE00 File Offset: 0x003AA000
	public static event Action<WaterForSSR> OnAdd
	{
		[CompilerGenerated]
		add
		{
			Action<WaterForSSR> action = WaterForSSR.action_0;
			Action<WaterForSSR> action2;
			do
			{
				action2 = action;
				Action<WaterForSSR> value2 = (Action<WaterForSSR>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSR>>(ref WaterForSSR.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<WaterForSSR> action = WaterForSSR.action_0;
			Action<WaterForSSR> action2;
			do
			{
				action2 = action;
				Action<WaterForSSR> value2 = (Action<WaterForSSR>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSR>>(ref WaterForSSR.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000EC RID: 236
	// (add) Token: 0x06004B00 RID: 19200 RVA: 0x003ABE34 File Offset: 0x003AA034
	// (remove) Token: 0x06004B01 RID: 19201 RVA: 0x003ABE68 File Offset: 0x003AA068
	public static event Action<WaterForSSR> OnRemove
	{
		[CompilerGenerated]
		add
		{
			Action<WaterForSSR> action = WaterForSSR.action_1;
			Action<WaterForSSR> action2;
			do
			{
				action2 = action;
				Action<WaterForSSR> value2 = (Action<WaterForSSR>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSR>>(ref WaterForSSR.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<WaterForSSR> action = WaterForSSR.action_1;
			Action<WaterForSSR> action2;
			do
			{
				action2 = action;
				Action<WaterForSSR> value2 = (Action<WaterForSSR>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<WaterForSSR>>(ref WaterForSSR.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06004B02 RID: 19202 RVA: 0x001A9A94 File Offset: 0x001A7C94
	public void Start()
	{
		this.OnValidate();
		if (WaterForSSR.action_0 != null)
		{
			WaterForSSR.action_0(this);
		}
	}

	// Token: 0x06004B03 RID: 19203 RVA: 0x001A9AAE File Offset: 0x001A7CAE
	public void OnEnable()
	{
		this.OnValidate();
		if (WaterForSSR.action_0 != null)
		{
			WaterForSSR.action_0(this);
		}
	}

	// Token: 0x06004B04 RID: 19204 RVA: 0x003ABE9C File Offset: 0x003AA09C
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
		this.material_0.SetFloat(this.int_18, Mathf.Lerp(this.AdditionalCubemapReflectionMinWetting, this.AdditionalCubemapReflectionMaxWetting, t));
	}

	// Token: 0x06004B05 RID: 19205 RVA: 0x003ABF00 File Offset: 0x003AA100
	public void OnValidate()
	{
		if (float.IsNaN(this.NormalsA.Blend) || float.IsNaN(this.NormalsB.Blend) || float.IsNaN(this.NormalsDetails0.Blend))
		{
			WaterForSSR.TextureBlendSetting normalsA = this.NormalsA;
			WaterForSSR.TextureBlendSetting normalsB = this.NormalsB;
			WaterForSSR.TextureBlendSetting normalsDetails = this.NormalsDetails0;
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
			WaterForSSR.TextureBlendSetting foamA = this.FoamA;
			WaterForSSR.TextureBlendSetting foamB = this.FoamB;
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

	// Token: 0x06004B06 RID: 19206 RVA: 0x003AC07C File Offset: 0x003AA27C
	public void method_0()
	{
		this.int_0 = Shader.PropertyToID("_WaterForSSR_SavedG0");
		this.int_1 = Shader.PropertyToID("_BumpMap");
		this.int_2 = Shader.PropertyToID("_BumpMapDetails");
		this.int_3 = Shader.PropertyToID("_FoamTex");
		this.int_4 = Shader.PropertyToID("_DepthVals");
		this.int_5 = Shader.PropertyToID("_BorderFadeDistVals");
		this.int_6 = Shader.PropertyToID("_Bumpiness");
		this.int_7 = Shader.PropertyToID("_DepthColorDeep");
		this.int_8 = Shader.PropertyToID("_DepthColorShallow");
		this.int_9 = Shader.PropertyToID("_FoamVals");
		this.int_10 = Shader.PropertyToID("_FoamColor");
		this.int_11 = Shader.PropertyToID("_ReflectionColor");
		this.int_12 = Shader.PropertyToID("_DiffuseColor");
		this.int_13 = Shader.PropertyToID("_ValsNormA");
		this.int_14 = Shader.PropertyToID("_ValsNormB");
		this.int_15 = Shader.PropertyToID("_ValsNormD");
		this.int_16 = Shader.PropertyToID("_ValsFoamA");
		this.int_17 = Shader.PropertyToID("_ValsFoamB");
		this.int_18 = Shader.PropertyToID("_AdditionalCubemapReflection");
		this.int_19 = Shader.PropertyToID("_RippleScale");
		this.int_20 = Shader.PropertyToID("_RippleBumpness");
		this.int_21 = Shader.PropertyToID("_FresnelVals");
		this.int_22 = Shader.PropertyToID("_RippleTex");
	}

	// Token: 0x06004B07 RID: 19207 RVA: 0x001A9AC8 File Offset: 0x001A7CC8
	public void OnDisable()
	{
		if (WaterForSSR.action_1 != null)
		{
			WaterForSSR.action_1(this);
		}
	}

	// Token: 0x06004B08 RID: 19208 RVA: 0x001A9ADC File Offset: 0x001A7CDC
	public void OnDestroy()
	{
		if (WaterForSSR.action_1 != null)
		{
			WaterForSSR.action_1(this);
		}
	}

	// Token: 0x06004B09 RID: 19209 RVA: 0x001A9AF0 File Offset: 0x001A7CF0
	public void InitBuffer(CommandBuffer buffer, Camera currentCamera)
	{
		this.method_3();
		this.method_1(currentCamera);
		this.RenderBuffer(buffer, currentCamera);
	}

	// Token: 0x06004B0A RID: 19210 RVA: 0x003AC1FC File Offset: 0x003AA3FC
	public void method_1(Camera currentCamera)
	{
		if (this.renderTargetIdentifier_0 == null)
		{
			this.renderTargetIdentifier_0 = new RenderTargetIdentifier[]
			{
				BuiltinRenderTextureType.GBuffer0,
				BuiltinRenderTextureType.GBuffer1,
				BuiltinRenderTextureType.GBuffer2,
				currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3
			};
		}
		this.renderTargetIdentifier_0[3] = (currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3);
	}

	// Token: 0x06004B0B RID: 19211 RVA: 0x003AC280 File Offset: 0x003AA480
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
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x003AC3B4 File Offset: 0x003AA5B4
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

	// Token: 0x06004B0D RID: 19213 RVA: 0x003AC3FC File Offset: 0x003AA5FC
	public void method_2()
	{
		WaterForSSR.Class666 @class = new WaterForSSR.Class666();
		@class.waterForSSR_0 = this;
		if (this.WaterPlanes.Length == 0)
		{
			return;
		}
		if (this.list_0 == null)
		{
			this.list_0 = new List<WaterForSSR.GClass983>();
			for (int i = 0; i < this.WaterPlanes.Length; i++)
			{
				if (this.WaterPlanes[i] != null)
				{
					WaterForSSR.GClass983 item = new WaterForSSR.GClass983(this.WaterPlanes[i].sharedMesh, this.WaterPlanes[i].gameObject.transform.localToWorldMatrix);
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
				List<WaterForSSR.GClass983> list = this.list_0;
				Predicate<WaterForSSR.GClass983> match;
				if ((match = @class.predicate_0) == null)
				{
					match = (@class.predicate_0 = new Predicate<WaterForSSR.GClass983>(@class.method_0));
				}
				list.Find(match).Matrix = this.WaterPlanes[@class.i].gameObject.transform.localToWorldMatrix;
			}
			int i2 = @class.i;
			@class.i = i2 + 1;
		}
	}

	// Token: 0x06004B0E RID: 19214 RVA: 0x003AC51C File Offset: 0x003AA71C
	public void method_3()
	{
		if (this.material_0 == null)
		{
			this.material_0 = new Material(this.WaterShader);
		}
		this.NormalsDetails.mipMapBias = this.NormalsDetailsMipMapBias;
		this.material_0.SetTexture(this.int_1, this.Normals);
		this.material_0.SetTexture(this.int_2, this.NormalsDetails);
		this.material_0.SetTexture(this.int_3, this.Foam);
		this.material_0.SetVector(this.int_4, new Vector4(this.DepthFade, this.DepthRefractions, this.DepthColorFade, this.BorderFade));
		this.material_0.SetVector(this.int_5, new Vector4(this.BorderFadeDistStart, 1f / this.BorderFadeDistRange));
		this.material_0.SetFloat(this.int_6, this.Bumpiness);
		this.material_0.SetColor(this.int_7, this.DepthColorDeep);
		this.material_0.SetColor(this.int_8, this.DepthColorShallow);
		this.material_0.SetVector(this.int_9, new Vector4(this.FoamSize, 1f / this.FoamSize, this.FoamIntensity));
		this.material_0.SetColor(this.int_10, this.FoamColor);
		this.material_0.SetColor(this.int_11, this.ReflectionColor);
		this.material_0.SetColor(this.int_12, this.DiffuseColor);
		this.material_0.SetVector(this.int_13, this.NormalsA.GetVals());
		this.material_0.SetVector(this.int_14, this.NormalsB.GetVals());
		this.material_0.SetVector(this.int_15, this.NormalsDetails0.GetVals());
		this.material_0.SetVector(this.int_16, this.FoamA.GetVals());
		this.material_0.SetVector(this.int_17, this.FoamB.GetVals());
		this.method_4();
		this.material_0.SetFloat(this.int_19, this.RippleScale);
		this.material_0.SetFloat(this.int_20, this.RippleBumpness);
		this.material_0.SetVector(this.int_21, new Vector4(this.FresnelIntensity, this.FresnelPower));
		this.material_0.SetTexture(this.int_22, this.RippleTexture);
	}

	// Token: 0x06004B0F RID: 19215 RVA: 0x003AC7A8 File Offset: 0x003AA9A8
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
		this.material_0.SetFloat(this.int_18, Mathf.Lerp(this.AdditionalCubemapReflectionMinWetting, this.AdditionalCubemapReflectionMaxWetting, this.float_0));
	}

	// Token: 0x04004183 RID: 16771
	[CompilerGenerated]
	private static Action<WaterForSSR> action_0;

	// Token: 0x04004184 RID: 16772
	[CompilerGenerated]
	private static Action<WaterForSSR> action_1;

	// Token: 0x04004185 RID: 16773
	public Shader WaterShader;

	// Token: 0x04004186 RID: 16774
	public Texture2D RippleTexture;

	// Token: 0x04004187 RID: 16775
	[Space]
	[Header("Textures")]
	public Texture Normals;

	// Token: 0x04004188 RID: 16776
	public Texture NormalsDetails;

	// Token: 0x04004189 RID: 16777
	public float NormalsDetailsMipMapBias;

	// Token: 0x0400418A RID: 16778
	public Texture Foam;

	// Token: 0x0400418B RID: 16779
	[Space(32f)]
	[Header("Layers Settings")]
	public WaterForSSR.TextureBlendSetting NormalsA;

	// Token: 0x0400418C RID: 16780
	public WaterForSSR.TextureBlendSetting NormalsB;

	// Token: 0x0400418D RID: 16781
	public WaterForSSR.TextureBlendSetting NormalsDetails0;

	// Token: 0x0400418E RID: 16782
	[Space]
	public WaterForSSR.TextureBlendSetting FoamA;

	// Token: 0x0400418F RID: 16783
	public WaterForSSR.TextureBlendSetting FoamB;

	// Token: 0x04004190 RID: 16784
	[Space(32f)]
	[Header("Depth Settings")]
	public float BorderFade;

	// Token: 0x04004191 RID: 16785
	public float BorderFadeDistStart;

	// Token: 0x04004192 RID: 16786
	public float BorderFadeDistRange;

	// Token: 0x04004193 RID: 16787
	public float DepthFade;

	// Token: 0x04004194 RID: 16788
	public float DepthColorFade;

	// Token: 0x04004195 RID: 16789
	public float DepthRefractions;

	// Token: 0x04004196 RID: 16790
	[ColorUsage(false)]
	public Color DepthColorDeep;

	// Token: 0x04004197 RID: 16791
	[ColorUsage(false)]
	public Color DepthColorShallow;

	// Token: 0x04004198 RID: 16792
	[Space(32f)]
	[Header("Other")]
	public float Bumpiness;

	// Token: 0x04004199 RID: 16793
	[Space]
	public float RippleScale;

	// Token: 0x0400419A RID: 16794
	public float RippleBumpness;

	// Token: 0x0400419B RID: 16795
	[Space]
	public float FoamSize;

	// Token: 0x0400419C RID: 16796
	public float FoamIntensity;

	// Token: 0x0400419D RID: 16797
	[ColorUsage(false)]
	public Color FoamColor;

	// Token: 0x0400419E RID: 16798
	[Space]
	[Range(0f, 1f)]
	public float FresnelIntensity = 0.9f;

	// Token: 0x0400419F RID: 16799
	public float FresnelPower = 5f;

	// Token: 0x040041A0 RID: 16800
	[Space]
	public float AdditionalCubemapReflectionMinWetting = 0.05f;

	// Token: 0x040041A1 RID: 16801
	public float AdditionalCubemapReflectionMaxWetting = 0.35f;

	// Token: 0x040041A2 RID: 16802
	public AnimationCurve ReflectionWettingFunc = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x040041A3 RID: 16803
	public Color ReflectionColor;

	// Token: 0x040041A4 RID: 16804
	public Color DiffuseColor;

	// Token: 0x040041A5 RID: 16805
	public MeshFilter[] WaterPlanes = new MeshFilter[0];

	// Token: 0x040041A6 RID: 16806
	private List<WaterForSSR.GClass983> list_0;

	// Token: 0x040041A7 RID: 16807
	private Material material_0;

	// Token: 0x040041A8 RID: 16808
	private float float_0;

	// Token: 0x040041A9 RID: 16809
	private float float_1 = -1f;

	// Token: 0x040041AA RID: 16810
	private RenderTargetIdentifier[] renderTargetIdentifier_0;

	// Token: 0x040041AB RID: 16811
	private int int_0;

	// Token: 0x040041AC RID: 16812
	private int int_1;

	// Token: 0x040041AD RID: 16813
	private int int_2;

	// Token: 0x040041AE RID: 16814
	private int int_3;

	// Token: 0x040041AF RID: 16815
	private int int_4;

	// Token: 0x040041B0 RID: 16816
	private int int_5;

	// Token: 0x040041B1 RID: 16817
	private int int_6;

	// Token: 0x040041B2 RID: 16818
	private int int_7;

	// Token: 0x040041B3 RID: 16819
	private int int_8;

	// Token: 0x040041B4 RID: 16820
	private int int_9;

	// Token: 0x040041B5 RID: 16821
	private int int_10;

	// Token: 0x040041B6 RID: 16822
	private int int_11;

	// Token: 0x040041B7 RID: 16823
	private int int_12;

	// Token: 0x040041B8 RID: 16824
	private int int_13;

	// Token: 0x040041B9 RID: 16825
	private int int_14;

	// Token: 0x040041BA RID: 16826
	private int int_15;

	// Token: 0x040041BB RID: 16827
	private int int_16;

	// Token: 0x040041BC RID: 16828
	private int int_17;

	// Token: 0x040041BD RID: 16829
	private int int_18;

	// Token: 0x040041BE RID: 16830
	private int int_19;

	// Token: 0x040041BF RID: 16831
	private int int_20;

	// Token: 0x040041C0 RID: 16832
	private int int_21;

	// Token: 0x040041C1 RID: 16833
	private int int_22;

	// Token: 0x020025B0 RID: 9648
	public class GClass983
	{
		// Token: 0x060117A8 RID: 71592 RVA: 0x002359EC File Offset: 0x00233BEC
		public GClass983(Mesh mesh, Matrix4x4 matrix)
		{
			this.Mesh = mesh;
			this.Matrix = matrix;
		}

		// Token: 0x0400DDC6 RID: 56774
		public Mesh Mesh;

		// Token: 0x0400DDC7 RID: 56775
		public Matrix4x4 Matrix;
	}

	// Token: 0x020025B1 RID: 9649
	[Serializable]
	public class TextureBlendSetting
	{
		// Token: 0x060117A9 RID: 71593 RVA: 0x00235A02 File Offset: 0x00233C02
		public Vector4 GetVals()
		{
			return new Vector4(this.MovementDirection.x, this.MovementDirection.y, this.Scale, this.Blend);
		}

		// Token: 0x0400DDC8 RID: 56776
		public float Scale = 0.1f;

		// Token: 0x0400DDC9 RID: 56777
		public Vector2 MovementDirection = Vector2.one;

		// Token: 0x0400DDCA RID: 56778
		[Range(0f, 1f)]
		public float Blend = 0.5f;
	}

	// Token: 0x020025B2 RID: 9650
	[CompilerGenerated]
	public class Class666
	{
		// Token: 0x060117AC RID: 71596 RVA: 0x00235A5C File Offset: 0x00233C5C
		public bool method_0(WaterForSSR.GClass983 x)
		{
			return x.Mesh == this.waterForSSR_0.WaterPlanes[this.i].sharedMesh;
		}

		// Token: 0x0400DDCB RID: 56779
		public WaterForSSR waterForSSR_0;

		// Token: 0x0400DDCC RID: 56780
		public int i;

		// Token: 0x0400DDCD RID: 56781
		public Predicate<WaterForSSR.GClass983> predicate_0;
	}
}
