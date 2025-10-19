using System;
using UnityEngine;

// Token: 0x02000925 RID: 2341
[DisallowMultipleComponent]
public class RainScreenDrops : MonoBehaviour
{
	// Token: 0x17000B27 RID: 2855
	// (get) Token: 0x06004BE1 RID: 19425 RVA: 0x001AA527 File Offset: 0x001A8727
	// (set) Token: 0x06004BE2 RID: 19426 RVA: 0x001AA52F File Offset: 0x001A872F
	public float Intensity
	{
		get
		{
			return this._intensity;
		}
		set
		{
			this._intensity = Mathf.Clamp01(value);
			if (this.gclass986_0 == null)
			{
				return;
			}
			this.gclass986_0.Intensity = this._intensity;
		}
	}

	// Token: 0x06004BE3 RID: 19427 RVA: 0x001AA557 File Offset: 0x001A8757
	public void ChangeGlassesState(bool hasGlasses)
	{
		this.bool_0 = hasGlasses;
		GClass986 gclass = this.gclass986_0;
		if (gclass == null)
		{
			return;
		}
		gclass.ChangeGlassState(hasGlasses);
	}

	// Token: 0x06004BE4 RID: 19428 RVA: 0x001AA571 File Offset: 0x001A8771
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06004BE5 RID: 19429 RVA: 0x003AF074 File Offset: 0x003AD274
	public void Init()
	{
		GClass987.IsDropsShouldMove = this._isDropsShouldMove;
		this.gclass986_0 = new GClass986(this._dropScaleCurve, this.DuDvMap, this._dropsAmount, this._rainDropsDelay, this._dropScale, this._dropLifetime, this._dropLifetimeWithoutGlass, this._maxDropsAtOnce, base.GetComponent<Camera>(), this._dropMaterial, this._scaleMultiplierWithoutGlass);
		this.gclass986_0.ChangeGlassState(this.bool_0);
		this.material_0 = new Material(this._blitShader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.material_0.SetTexture(RainScreenDrops.int_6, this.DuDvMap);
		this.float_1 = this.float_0 + 3f;
	}

	// Token: 0x06004BE6 RID: 19430 RVA: 0x003AF12C File Offset: 0x003AD32C
	public void OnValidate()
	{
		if (this.gclass986_0 != null)
		{
			this.gclass986_0.UpdateValues(this._dropScaleCurve, this.DuDvMap, this._dropsAmount, this._rainDropsDelay, this._dropScale, this._dropLifetime, this._dropLifetimeWithoutGlass, this._maxDropsAtOnce, base.GetComponent<Camera>(), this._dropMaterial, this._scaleMultiplierWithoutGlass);
			this.gclass986_0.ChangeGlassState(this.bool_0);
		}
	}

	// Token: 0x06004BE7 RID: 19431 RVA: 0x003AF1A0 File Offset: 0x003AD3A0
	public void Update()
	{
		if (this.gclass986_0 == null)
		{
			return;
		}
		if (Mathf.Abs(this._intensity) < 0.1f)
		{
			this.float_1 += Time.deltaTime;
		}
		else
		{
			this.float_1 = 0f;
		}
		this.gclass986_0.Update(Time.deltaTime);
	}

	// Token: 0x06004BE8 RID: 19432 RVA: 0x003AF1F8 File Offset: 0x003AD3F8
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		this.method_0(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06004BE9 RID: 19433 RVA: 0x003AF250 File Offset: 0x003AD450
	public void method_0(RenderTexture source, RenderTexture destanation)
	{
		if (!(this.DuDvMap == null) && this.float_1 <= this.float_0 && this.gclass986_0 != null && this.DuDvMap.IsCreated())
		{
			this.material_0.SetFloat(RainScreenDrops.int_7, this.bool_0 ? this._refraction : this._refractionWithoutGlass);
			this.material_0.SetFloat(RainScreenDrops.int_8, this._intensity);
			if (this.Mode == 0)
			{
				this.material_0.SetVector(RainScreenDrops.int_0, new Vector4(this.InputMinL / 255f, this.InputMinL / 255f, this.InputMinL / 255f, 1f));
				this.material_0.SetVector(RainScreenDrops.int_1, new Vector4(this.InputMaxL / 255f, this.InputMaxL / 255f, this.InputMaxL / 255f, 1f));
				this.material_0.SetVector(RainScreenDrops.int_2, new Vector4(this.InputGammaL, this.InputGammaL, this.InputGammaL, 1f));
				this.material_0.SetVector(RainScreenDrops.int_3, new Vector4(this.OutputMinL / 255f, this.OutputMinL / 255f, this.OutputMinL / 255f, 1f));
				this.material_0.SetVector(RainScreenDrops.int_4, new Vector4(this.OutputMaxL / 255f, this.OutputMaxL / 255f, this.OutputMaxL / 255f, 1f));
			}
			else
			{
				this.material_0.SetVector(RainScreenDrops.int_0, new Vector4(this.InputMinR / 255f, this.InputMinG / 255f, this.InputMinB / 255f, 1f));
				this.material_0.SetVector(RainScreenDrops.int_1, new Vector4(this.InputMaxR / 255f, this.InputMaxG / 255f, this.InputMaxB / 255f, 1f));
				this.material_0.SetVector(RainScreenDrops.int_2, new Vector4(this.InputGammaR, this.InputGammaG, this.InputGammaB, 1f));
				this.material_0.SetVector(RainScreenDrops.int_3, new Vector4(this.OutputMinR / 255f, this.OutputMinG / 255f, this.OutputMinB / 255f, 1f));
				this.material_0.SetVector(RainScreenDrops.int_4, new Vector4(this.OutputMaxR / 255f, this.OutputMaxG / 255f, this.OutputMaxB / 255f, 1f));
			}
			RenderTexture temporary = RenderTexture.GetTemporary(512, 512, 0);
			RenderTexture temporary2 = RenderTexture.GetTemporary(256, 256, 0);
			Graphics.Blit(source, temporary);
			for (int i = 0; i < this._downsamplingCount; i++)
			{
				Graphics.Blit(temporary, temporary2);
				Graphics.Blit(temporary2, temporary);
			}
			this.material_0.SetTexture(RainScreenDrops.int_5, temporary);
			Graphics.Blit(source, destanation, this.material_0);
			RenderTexture.ReleaseTemporary(temporary);
			RenderTexture.ReleaseTemporary(temporary2);
			return;
		}
		GClass860.BlitOrCopy(source, destanation);
	}

	// Token: 0x06004BEA RID: 19434 RVA: 0x001AA57F File Offset: 0x001A877F
	public void OnDestroy()
	{
		if (this.gclass986_0 != null)
		{
			this.gclass986_0.Clear();
		}
	}

	// Token: 0x06004BEB RID: 19435 RVA: 0x001AA594 File Offset: 0x001A8794
	public void SetIntensity(float intensity)
	{
		this.Intensity = intensity;
		base.enabled = (intensity > 0f);
	}

	// Token: 0x040042D6 RID: 17110
	[Header("Appearance settings")]
	[SerializeField]
	private Shader _blitShader;

	// Token: 0x040042D7 RID: 17111
	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity = 1f;

	// Token: 0x040042D8 RID: 17112
	[SerializeField]
	private float _refraction = 0.1f;

	// Token: 0x040042D9 RID: 17113
	[SerializeField]
	private float _refractionWithoutGlass = 0.1f;

	// Token: 0x040042DA RID: 17114
	[SerializeField]
	private int _downsamplingCount = 7;

	// Token: 0x040042DB RID: 17115
	[Header("Drops settings")]
	[SerializeField]
	private AnimationCurve _dropScaleCurve;

	// Token: 0x040042DC RID: 17116
	[SerializeField]
	private int _dropsAmount = 32;

	// Token: 0x040042DD RID: 17117
	[SerializeField]
	private float _rainDropsDelay = 0.1f;

	// Token: 0x040042DE RID: 17118
	[SerializeField]
	private Vector2 _dropScale = new Vector2(0.025f, 0.6f);

	// Token: 0x040042DF RID: 17119
	[SerializeField]
	private float _dropLifetime = 25f;

	// Token: 0x040042E0 RID: 17120
	[SerializeField]
	private float _dropLifetimeWithoutGlass = 10f;

	// Token: 0x040042E1 RID: 17121
	[SerializeField]
	private bool _isDropsShouldMove;

	// Token: 0x040042E2 RID: 17122
	[SerializeField]
	private int _maxDropsAtOnce = 4;

	// Token: 0x040042E3 RID: 17123
	[SerializeField]
	private Material _dropMaterial;

	// Token: 0x040042E4 RID: 17124
	[SerializeField]
	private float _scaleMultiplierWithoutGlass = 3f;

	// Token: 0x040042E5 RID: 17125
	private Material material_0;

	// Token: 0x040042E6 RID: 17126
	public RenderTexture DuDvMap;

	// Token: 0x040042E7 RID: 17127
	[Space(10f)]
	private RenderTexture renderTexture_0;

	// Token: 0x040042E8 RID: 17128
	private GameObject gameObject_0;

	// Token: 0x040042E9 RID: 17129
	private GClass986 gclass986_0;

	// Token: 0x040042EA RID: 17130
	private float float_0 = 25f;

	// Token: 0x040042EB RID: 17131
	private float float_1;

	// Token: 0x040042EC RID: 17132
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x040042ED RID: 17133
	private bool bool_0;

	// Token: 0x040042EE RID: 17134
	[HideInInspector]
	public int Mode;

	// Token: 0x040042EF RID: 17135
	[HideInInspector]
	[SerializeField]
	public float InputMinL;

	// Token: 0x040042F0 RID: 17136
	[HideInInspector]
	[SerializeField]
	public float InputMaxL = 255f;

	// Token: 0x040042F1 RID: 17137
	[HideInInspector]
	[SerializeField]
	public float InputGammaL = 1f;

	// Token: 0x040042F2 RID: 17138
	[HideInInspector]
	[SerializeField]
	public float InputMinR;

	// Token: 0x040042F3 RID: 17139
	[HideInInspector]
	[SerializeField]
	public float InputMaxR = 255f;

	// Token: 0x040042F4 RID: 17140
	[HideInInspector]
	[SerializeField]
	public float InputGammaR = 1f;

	// Token: 0x040042F5 RID: 17141
	[HideInInspector]
	[SerializeField]
	public float InputMinG;

	// Token: 0x040042F6 RID: 17142
	[HideInInspector]
	[SerializeField]
	public float InputMaxG = 255f;

	// Token: 0x040042F7 RID: 17143
	[HideInInspector]
	[SerializeField]
	public float InputGammaG = 1f;

	// Token: 0x040042F8 RID: 17144
	[HideInInspector]
	[SerializeField]
	public float InputMinB;

	// Token: 0x040042F9 RID: 17145
	[HideInInspector]
	[SerializeField]
	public float InputMaxB = 255f;

	// Token: 0x040042FA RID: 17146
	[HideInInspector]
	[SerializeField]
	public float InputGammaB = 1f;

	// Token: 0x040042FB RID: 17147
	[HideInInspector]
	[SerializeField]
	public float OutputMinL;

	// Token: 0x040042FC RID: 17148
	[HideInInspector]
	[SerializeField]
	public float OutputMaxL = 255f;

	// Token: 0x040042FD RID: 17149
	[HideInInspector]
	[SerializeField]
	public float OutputMinR;

	// Token: 0x040042FE RID: 17150
	[HideInInspector]
	[SerializeField]
	public float OutputMaxR = 255f;

	// Token: 0x040042FF RID: 17151
	[HideInInspector]
	[SerializeField]
	public float OutputMinG;

	// Token: 0x04004300 RID: 17152
	[HideInInspector]
	[SerializeField]
	public float OutputMaxG = 255f;

	// Token: 0x04004301 RID: 17153
	[HideInInspector]
	[SerializeField]
	public float OutputMinB;

	// Token: 0x04004302 RID: 17154
	[HideInInspector]
	[SerializeField]
	public float OutputMaxB = 255f;

	// Token: 0x04004303 RID: 17155
	private static readonly int int_0 = Shader.PropertyToID("_inputMin");

	// Token: 0x04004304 RID: 17156
	private static readonly int int_1 = Shader.PropertyToID("_inputMax");

	// Token: 0x04004305 RID: 17157
	private static readonly int int_2 = Shader.PropertyToID("_inputGamma");

	// Token: 0x04004306 RID: 17158
	private static readonly int int_3 = Shader.PropertyToID("_outputMin");

	// Token: 0x04004307 RID: 17159
	private static readonly int int_4 = Shader.PropertyToID("_outputMax");

	// Token: 0x04004308 RID: 17160
	private static readonly int int_5 = Shader.PropertyToID("_Blured");

	// Token: 0x04004309 RID: 17161
	private static readonly int int_6 = Shader.PropertyToID("_DudvMap");

	// Token: 0x0400430A RID: 17162
	private static readonly int int_7 = Shader.PropertyToID("_Refraction");

	// Token: 0x0400430B RID: 17163
	private static readonly int int_8 = Shader.PropertyToID("_Intensity");
}
