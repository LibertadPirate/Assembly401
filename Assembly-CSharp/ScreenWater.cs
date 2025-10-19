using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000923 RID: 2339
[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/ScreenWater")]
public class ScreenWater : MonoBehaviour
{
	// Token: 0x17000B24 RID: 2852
	// (get) Token: 0x06004BCE RID: 19406 RVA: 0x001AA40D File Offset: 0x001A860D
	// (set) Token: 0x06004BCF RID: 19407 RVA: 0x001AA415 File Offset: 0x001A8615
	public float Intensity { get; set; }

	// Token: 0x06004BD0 RID: 19408 RVA: 0x001AA41E File Offset: 0x001A861E
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06004BD1 RID: 19409 RVA: 0x003AEC20 File Offset: 0x003ACE20
	public void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shaderRGB == null)
		{
			Debug.Log("Sat shaders are not set up! Disabling saturation effect.");
			base.enabled = false;
			return;
		}
		if (!this.shaderRGB.isSupported)
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000B25 RID: 2853
	// (get) Token: 0x06004BD2 RID: 19410 RVA: 0x001AA42C File Offset: 0x001A862C
	public Material material
	{
		get
		{
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this.shaderRGB);
				this.material_0.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.material_0;
		}
	}

	// Token: 0x06004BD3 RID: 19411 RVA: 0x001AA460 File Offset: 0x001A8660
	public void OnDestroy()
	{
		if (this.material_0)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
	}

	// Token: 0x06004BD4 RID: 19412 RVA: 0x003AEC70 File Offset: 0x003ACE70
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		if (this.Intensity >= Mathf.Epsilon && this.bool_0)
		{
			if (RainController.IsCameraUnderRain)
			{
				this.float_1 += Time.deltaTime / this._distortionCooldownTime;
			}
			else
			{
				this.float_1 -= Time.deltaTime / this._distortionCooldownTime;
			}
			this.float_1 = Mathf.Clamp01(this.float_1);
			Material material = this.material;
			material.SetTexture(ScreenWater.int_0, this.WaterFlows);
			material.SetTexture(ScreenWater.int_1, this.WaterMask);
			material.SetTexture(ScreenWater.int_2, this.WetScreen);
			material.SetFloat(ScreenWater.int_3, this.Speed);
			material.SetFloat(ScreenWater.int_4, this.InitialIntensity * this.Intensity * this.float_1);
			Graphics.Blit(source, destination, material);
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
			}
			return;
		}
		GClass860.BlitOrCopy(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06004BD5 RID: 19413 RVA: 0x001AA47A File Offset: 0x001A867A
	public void SetIntensity(float intensity)
	{
		this.Intensity = intensity;
		base.enabled = (intensity > 0f);
	}

	// Token: 0x06004BD6 RID: 19414 RVA: 0x001AA491 File Offset: 0x001A8691
	public void ChangeGlassesState(bool hasGlases)
	{
		this.bool_0 = hasGlases;
	}

	// Token: 0x040042AC RID: 17068
	[CompilerGenerated]
	private float float_0;

	// Token: 0x040042AD RID: 17069
	public Shader shaderRGB;

	// Token: 0x040042AE RID: 17070
	public float _distortionCooldownTime = 2f;

	// Token: 0x040042AF RID: 17071
	public Texture2D WaterFlows;

	// Token: 0x040042B0 RID: 17072
	public Texture2D WaterMask;

	// Token: 0x040042B1 RID: 17073
	public Texture2D WetScreen;

	// Token: 0x040042B2 RID: 17074
	public float Speed = 0.5f;

	// Token: 0x040042B3 RID: 17075
	public float InitialIntensity = 0.1f;

	// Token: 0x040042B4 RID: 17076
	private Material material_0;

	// Token: 0x040042B5 RID: 17077
	private float float_1;

	// Token: 0x040042B6 RID: 17078
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x040042B7 RID: 17079
	private bool bool_0;

	// Token: 0x040042B8 RID: 17080
	private static readonly int int_0 = Shader.PropertyToID("_Splat");

	// Token: 0x040042B9 RID: 17081
	private static readonly int int_1 = Shader.PropertyToID("_Flow");

	// Token: 0x040042BA RID: 17082
	private static readonly int int_2 = Shader.PropertyToID("_Water");

	// Token: 0x040042BB RID: 17083
	private static readonly int int_3 = Shader.PropertyToID("_Speed");

	// Token: 0x040042BC RID: 17084
	private static readonly int int_4 = Shader.PropertyToID("_Intens");
}
