using System;
using System.Collections;
using System.Collections.Generic;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000900 RID: 2304
[RequireComponent(typeof(Camera))]
public class VisorEffect : MonoBehaviour
{
	// Token: 0x17000AE8 RID: 2792
	// (get) Token: 0x06004A5B RID: 19035 RVA: 0x001A953B File Offset: 0x001A773B
	// (set) Token: 0x06004A5C RID: 19036 RVA: 0x001A9543 File Offset: 0x001A7743
	public bool Visible
	{
		get
		{
			return this.bool_1;
		}
		set
		{
			this.bool_1 = value;
			this.SetIntensity(this.Intensity);
		}
	}

	// Token: 0x06004A5D RID: 19037 RVA: 0x001A9558 File Offset: 0x001A7758
	public void OnEnable()
	{
		this.method_9();
	}

	// Token: 0x06004A5E RID: 19038 RVA: 0x001A9560 File Offset: 0x001A7760
	public void Start()
	{
		this.method_8();
		this._ssaaPropagator = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06004A5F RID: 19039 RVA: 0x001A9574 File Offset: 0x001A7774
	public void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x06004A60 RID: 19040 RVA: 0x001A957C File Offset: 0x001A777C
	public void Update()
	{
	}

	// Token: 0x06004A61 RID: 19041 RVA: 0x003A6040 File Offset: 0x003A4240
	public RenderTexture method_0()
	{
		if (this.renderTexture_0 != null)
		{
			return this.renderTexture_0;
		}
		this.renderTexture_0 = new RenderTexture(Screen.currentResolution.width, Screen.currentResolution.height, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Default)
		{
			name = "GlassDamageRT",
			autoGenerateMips = false,
			useMipMap = false
		};
		return this.renderTexture_0;
	}

	// Token: 0x06004A62 RID: 19042 RVA: 0x001A957E File Offset: 0x001A777E
	public void SetIntensity(float intensity)
	{
		this.Intensity = intensity;
		base.enabled = (this.bool_1 && intensity > 0f);
	}

	// Token: 0x06004A63 RID: 19043 RVA: 0x003A60AC File Offset: 0x003A42AC
	public void SetMask(VisorEffect.EMask mask)
	{
		Material material = this.method_4();
		this.method_2();
		if (!this.dictionary_0.ContainsKey(mask))
		{
			return;
		}
		if (mask == VisorEffect.EMask.Narrow)
		{
			this.method_3();
		}
		material.SetTexture("_Mask", this.dictionary_0[mask]);
	}

	// Token: 0x06004A64 RID: 19044 RVA: 0x003A60F8 File Offset: 0x003A42F8
	public void DrawScratches(byte seed, int hitCount)
	{
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.method_0());
		GL.Clear(true, true, Color.clear);
		UnityEngine.Random.InitState((int)seed);
		for (int i = 0; i < hitCount; i++)
		{
			Vector4 vector = new Vector4(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(1.6f, 2.6f));
			this.Draw(new Vector3(vector.x, vector.y), new Vector3(vector.w / CameraClass.Instance.Camera.aspect, vector.w), vector.z);
		}
		RenderTexture.active = active;
	}

	// Token: 0x06004A65 RID: 19045 RVA: 0x003A61C4 File Offset: 0x003A43C4
	public void BreakCompletely(byte seed, bool isBroken)
	{
		if (!isBroken)
		{
			return;
		}
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.method_0());
		UnityEngine.Random.InitState((int)seed);
		float aspect = CameraClass.Instance.Camera.aspect;
		Vector4 vector = new Vector4(UnityEngine.Random.Range(-1f, 0f), -1.1f, UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector.x, vector.y), new Vector3(vector.w / aspect, vector.w), vector.z);
		Vector4 vector2 = new Vector4(UnityEngine.Random.Range(0f, 1f), -1.1f, UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector2.x, vector2.y), new Vector3(vector2.w / aspect, vector2.w), vector2.z);
		Vector4 vector3 = new Vector4(UnityEngine.Random.Range(-1f, 0f), 1.1f, UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector3.x, vector3.y), new Vector3(vector3.w / aspect, vector3.w), vector3.z);
		Vector4 vector4 = new Vector4(UnityEngine.Random.Range(0f, 1f), 1.1f, UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector4.x, vector4.y), new Vector3(vector4.w / aspect, vector4.w), vector4.z);
		Vector4 vector5 = new Vector4(-1.1f, UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector5.x, vector5.y), new Vector3(vector5.w / aspect, vector5.w), vector5.z);
		Vector4 vector6 = new Vector4(-1.1f, UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector6.x, vector6.y), new Vector3(vector6.w / aspect, vector6.w), vector6.z);
		Vector4 vector7 = new Vector4(1.1f, UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector7.x, vector7.y), new Vector3(vector7.w / aspect, vector7.w), vector7.z);
		Vector4 vector8 = new Vector4(1.1f, UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector8.x, vector8.y), new Vector3(vector8.w / aspect, vector8.w), vector8.z);
		Vector4 vector9 = new Vector4(UnityEngine.Random.Range(-0.5f, 0.5f), -1.1f, UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector9.x, vector9.y), new Vector3(vector9.w / aspect, vector9.w), vector9.z);
		Vector4 vector10 = new Vector4(UnityEngine.Random.Range(-0.5f, 0.5f), 1.1f, UnityEngine.Random.Range(0f, 360f), UnityEngine.Random.Range(2f, 3.2f));
		this.Draw(new Vector3(vector10.x, vector10.y), new Vector3(vector10.w / aspect, vector10.w), vector10.z);
		RenderTexture.active = active;
	}

	// Token: 0x06004A66 RID: 19046 RVA: 0x003A6640 File Offset: 0x003A4840
	public void Draw(Vector3 position, Vector3 scale, float rotation)
	{
		this._glassDamageMaterial.SetPass(0);
		this._glassDamageMaterial.SetFloat("_Rotation", rotation);
		float x = position.x - scale.x;
		float x2 = position.x + scale.x;
		float y = -position.y - scale.y;
		float y2 = -position.y + scale.y;
		GL.Begin(7);
		this._glassDamageMaterial.SetPass(0);
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(x, y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(x2, y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(x2, y2, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(x, y2, 0f);
		GL.End();
	}

	// Token: 0x06004A67 RID: 19047 RVA: 0x001A95A0 File Offset: 0x001A77A0
	public void Clear()
	{
		if (this.gameObject_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.gameObject_0);
		}
		UnityEngine.Object.DestroyImmediate(this.method_0());
	}

	// Token: 0x06004A68 RID: 19048 RVA: 0x003A6730 File Offset: 0x003A4930
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		this.method_1(source, destination);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06004A69 RID: 19049 RVA: 0x003A6788 File Offset: 0x003A4988
	public void method_1(RenderTexture source, RenderTexture destination)
	{
		if (this.Intensity < 0.01f)
		{
			if (this.gameObject_0 != null && this.gameObject_0.activeSelf)
			{
				this.gameObject_0.SetActive(false);
			}
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		if (this.gameObject_0 != null && !this.gameObject_0.activeSelf)
		{
			this.gameObject_0.SetActive(true);
		}
		Material material = this.method_4();
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		RenderTexture temporary3 = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		RenderTexture temporary4 = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		this.method_6(material);
		material.SetFloat("_ScratcesIntensity", this.ScratcesIntensity);
		material.SetFloat("_DistortIntensity", this.DistortIntensity);
		material.SetFloat("_Intensity", this.Intensity);
		material.SetFloat("_EdgeFade", this.EdgeFadeCurve.Evaluate(this.Intensity));
		material.SetFloat("_MinLightValue", this.MinLightValue);
		material.SetFloat("_IsAffectedByLight", (float)Convert.ToInt32(this.IsAffectedByLight));
		DebugGraphics.Blit(source, temporary2, material, 0);
		DebugGraphics.Blit(temporary2, temporary3, material, 1);
		DebugGraphics.Blit(temporary3, temporary4, material, 2);
		this.Modify(ref temporary4, ref temporary);
		material.SetTexture("_BlurTex", temporary);
		DebugGraphics.Blit(temporary4, destination, material, 3);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		RenderTexture.ReleaseTemporary(temporary3);
		RenderTexture.ReleaseTemporary(temporary4);
	}

	// Token: 0x06004A6A RID: 19050 RVA: 0x003A6938 File Offset: 0x003A4B38
	public void Modify(ref RenderTexture source, ref RenderTexture myTex)
	{
		Material material = this.method_5();
		float num = 1f / (1f * (float)(1 << this.downsample));
		material.SetVector("_Parameter", new Vector4(this.blurSize * num, -this.blurSize * num, 0f, 0f));
		source.filterMode = FilterMode.Bilinear;
		int width = source.width >> this.downsample;
		int height = source.height >> this.downsample;
		RenderTexture renderTexture = RenderTexture.GetTemporary(width, height, 0, source.format);
		renderTexture.filterMode = FilterMode.Bilinear;
		DebugGraphics.Blit(source, renderTexture, material, 0);
		for (int i = 0; i < this.blurIterations; i++)
		{
			float num2 = (float)i * 1f;
			material.SetVector("_Parameter", new Vector4(this.blurSize * num + num2, -this.blurSize * num - num2, 0f, 0f));
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, source.format);
			temporary.filterMode = FilterMode.Bilinear;
			DebugGraphics.Blit(renderTexture, temporary, material, 1);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
			temporary = RenderTexture.GetTemporary(width, height, 0, source.format);
			temporary.filterMode = FilterMode.Bilinear;
			DebugGraphics.Blit(renderTexture, temporary, material, 2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		Graphics.Blit(renderTexture, myTex);
		RenderTexture.ReleaseTemporary(renderTexture);
	}

	// Token: 0x06004A6B RID: 19051 RVA: 0x003A6AA8 File Offset: 0x003A4CA8
	public void method_2()
	{
		Material material = this.method_4();
		material.SetTexture("_Mask", this.Mask);
		material.SetTexture("_ScratchesTex", this.Scratches);
		material.SetTexture("_BlurMask", this.BlurMask);
		material.SetTexture("_DistortMask", this.DistortMask);
		material.SetTexture("_GlassDamageTex", this.method_0());
	}

	// Token: 0x06004A6C RID: 19052 RVA: 0x003A6B10 File Offset: 0x003A4D10
	public void method_3()
	{
		Material material = this.method_4();
		material.SetTexture("_Mask", null);
		material.SetTexture("_ScratchesTex", null);
		material.SetTexture("_BlurMask", null);
		material.SetTexture("_DistortMask", null);
		material.SetTexture("_GlassDamageTex", null);
	}

	// Token: 0x06004A6D RID: 19053 RVA: 0x003A6B60 File Offset: 0x003A4D60
	public Material method_4()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		return this.material_0 = new Material(this.VisorShader);
	}

	// Token: 0x06004A6E RID: 19054 RVA: 0x003A6B98 File Offset: 0x003A4D98
	public Material method_5()
	{
		if (this.material_2 != null)
		{
			return this.material_2;
		}
		if (this._blurShader == null)
		{
			this._blurShader = GClass872.Find("Hidden/FastBlur");
			if (this._blurShader == null)
			{
				Debug.LogError("Can't find 'Hidden/FastBlur'");
			}
		}
		return this.material_2 = new Material(this._blurShader);
	}

	// Token: 0x06004A6F RID: 19055 RVA: 0x003A6C04 File Offset: 0x003A4E04
	public void method_6(Material material)
	{
		if (this.StepFrequency < 0.01f)
		{
			return;
		}
		if (this.Velocity < 0.001f)
		{
			this.vector2_0 = Vector2.Lerp(this.vector2_0, Vector2.zero, Time.deltaTime * 10f);
			this.float_1 = Mathf.Lerp(this.float_1, 0f, Time.deltaTime * 10f);
			this.float_0 = 0f;
		}
		else
		{
			this.float_0 += Time.deltaTime * this.StepFrequency;
			this.vector2_0 = new Vector2(this.DX.Evaluate(this.float_0), this.DY.Evaluate(this.float_0));
			this.float_1 = this.WalkRotation.Evaluate(this.float_0);
		}
		this.vector2_0 += this.vector2_1;
		this.float_1 += this.vector2_1.y;
		material.SetFloat("_Rotation", this.float_1);
		material.SetVector("_SwingValue", this.vector2_0);
		material.SetFloat("_HitZoomValue", this.float_2);
	}

	// Token: 0x06004A70 RID: 19056 RVA: 0x001A95C6 File Offset: 0x001A77C6
	public IEnumerator method_7()
	{
		VisorEffect.Class655 @class = new VisorEffect.Class655(0);
		@class.visorEffect_0 = this;
		return @class;
	}

	// Token: 0x06004A71 RID: 19057 RVA: 0x003A6D40 File Offset: 0x003A4F40
	public void method_8()
	{
		if (!(this.gameObject_0 != null) && Application.isPlaying)
		{
			this.gameObject_0 = UnityEngine.Object.Instantiate<GameObject>(this.VisorEffectPrefab);
			this.gameObject_0.transform.SetParent(base.transform, false);
			this.gameObject_0.name = "Visor Point";
			this.gameObject_0.SetActive(false);
			return;
		}
	}

	// Token: 0x06004A72 RID: 19058 RVA: 0x003A6DA8 File Offset: 0x003A4FA8
	public void method_9()
	{
		this.dictionary_0 = new Dictionary<VisorEffect.EMask, Texture>();
		for (int i = 0; i < this.VisorMasks.Count; i++)
		{
			this.dictionary_0.Add(this.VisorMasks[i].EMask, this.VisorMasks[i].Texture);
		}
	}

	// Token: 0x040040B0 RID: 16560
	private const string string_0 = "_Mask";

	// Token: 0x040040B1 RID: 16561
	private const string string_1 = "_Parameter";

	// Token: 0x040040B2 RID: 16562
	private const string string_2 = "_SwingValue";

	// Token: 0x040040B3 RID: 16563
	private const string string_3 = "_HitZoomValue";

	// Token: 0x040040B4 RID: 16564
	private const string string_4 = "_ScratchesTex";

	// Token: 0x040040B5 RID: 16565
	private const string string_5 = "_ScratcesIntensity";

	// Token: 0x040040B6 RID: 16566
	private const string string_6 = "_BlurMask";

	// Token: 0x040040B7 RID: 16567
	private const string string_7 = "_DistortMask";

	// Token: 0x040040B8 RID: 16568
	private const string string_8 = "_GlassDamageTex";

	// Token: 0x040040B9 RID: 16569
	private const string string_9 = "_Rotation";

	// Token: 0x040040BA RID: 16570
	private const string string_10 = "_DistortIntensity";

	// Token: 0x040040BB RID: 16571
	private const string string_11 = "_Intensity";

	// Token: 0x040040BC RID: 16572
	private const string string_12 = "_EdgeFade";

	// Token: 0x040040BD RID: 16573
	private const string string_13 = "_BlurTex";

	// Token: 0x040040BE RID: 16574
	private const string string_14 = "_MinLightValue";

	// Token: 0x040040BF RID: 16575
	private const string string_15 = "_IsAffectedByLight";

	// Token: 0x040040C0 RID: 16576
	[Range(0f, 1f)]
	public float Intensity = 1f;

	// Token: 0x040040C1 RID: 16577
	public AnimationCurve EdgeFadeCurve = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	// Token: 0x040040C2 RID: 16578
	public Shader VisorShader;

	// Token: 0x040040C3 RID: 16579
	public List<VisorEffect.VisorMask> VisorMasks;

	// Token: 0x040040C4 RID: 16580
	public Texture Mask;

	// Token: 0x040040C5 RID: 16581
	public Texture Scratches;

	// Token: 0x040040C6 RID: 16582
	[Range(0f, 1f)]
	public float ScratcesIntensity = 1f;

	// Token: 0x040040C7 RID: 16583
	[SerializeField]
	private Material _glassDamageMaterial;

	// Token: 0x040040C8 RID: 16584
	[Range(0f, 1f)]
	public float MinLightValue = 0.15f;

	// Token: 0x040040C9 RID: 16585
	public bool IsAffectedByLight = true;

	// Token: 0x040040CA RID: 16586
	private RenderTexture renderTexture_0;

	// Token: 0x040040CB RID: 16587
	public GameObject VisorEffectPrefab;

	// Token: 0x040040CC RID: 16588
	[Header("Blur")]
	public Texture BlurMask;

	// Token: 0x040040CD RID: 16589
	[Range(0f, 2f)]
	public int downsample = 1;

	// Token: 0x040040CE RID: 16590
	[Range(0f, 10f)]
	public float blurSize = 3f;

	// Token: 0x040040CF RID: 16591
	[Range(1f, 4f)]
	public int blurIterations = 2;

	// Token: 0x040040D0 RID: 16592
	[Header("Distort")]
	public Texture DistortMask;

	// Token: 0x040040D1 RID: 16593
	public float DistortIntensity = 1f;

	// Token: 0x040040D2 RID: 16594
	[Header("Swing")]
	[Range(-1f, 1f)]
	public float SwingValue = 1f;

	// Token: 0x040040D3 RID: 16595
	public AnimationCurve DX;

	// Token: 0x040040D4 RID: 16596
	public AnimationCurve DY;

	// Token: 0x040040D5 RID: 16597
	public AnimationCurve HitSwingCurve = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	// Token: 0x040040D6 RID: 16598
	public AnimationCurve WalkRotation;

	// Token: 0x040040D7 RID: 16599
	public float HitZoomMultiply = 1.5f;

	// Token: 0x040040D8 RID: 16600
	private bool bool_0 = true;

	// Token: 0x040040D9 RID: 16601
	private float float_0;

	// Token: 0x040040DA RID: 16602
	private Vector2 vector2_0;

	// Token: 0x040040DB RID: 16603
	private float float_1;

	// Token: 0x040040DC RID: 16604
	private Vector2 vector2_1 = Vector2.zero;

	// Token: 0x040040DD RID: 16605
	private float float_2;

	// Token: 0x040040DE RID: 16606
	private bool bool_1 = true;

	// Token: 0x040040DF RID: 16607
	protected SSAAPropagator _ssaaPropagator;

	// Token: 0x040040E0 RID: 16608
	[HideInInspector]
	public float StepFrequency;

	// Token: 0x040040E1 RID: 16609
	[HideInInspector]
	public float Velocity;

	// Token: 0x040040E2 RID: 16610
	private Material material_0;

	// Token: 0x040040E3 RID: 16611
	private Material material_1;

	// Token: 0x040040E4 RID: 16612
	private Dictionary<VisorEffect.EMask, Texture> dictionary_0;

	// Token: 0x040040E5 RID: 16613
	[SerializeField]
	private Shader _blurShader;

	// Token: 0x040040E6 RID: 16614
	private Material material_2;

	// Token: 0x040040E7 RID: 16615
	private GameObject gameObject_0;

	// Token: 0x020025A2 RID: 9634
	public enum EMask
	{
		// Token: 0x0400DD92 RID: 56722
		NoMask,
		// Token: 0x0400DD93 RID: 56723
		Narrow,
		// Token: 0x0400DD94 RID: 56724
		Wide
	}

	// Token: 0x020025A3 RID: 9635
	[Serializable]
	public class VisorMask
	{
		// Token: 0x0400DD95 RID: 56725
		public VisorEffect.EMask EMask;

		// Token: 0x0400DD96 RID: 56726
		public Texture Texture;
	}
}
