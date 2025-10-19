using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000924 RID: 2340
[ExecuteInEditMode]
public class RippleController : MonoBehaviour
{
	// Token: 0x17000B26 RID: 2854
	// (get) Token: 0x06004BD9 RID: 19417 RVA: 0x001AA4C3 File Offset: 0x001A86C3
	// (set) Token: 0x06004BDA RID: 19418 RVA: 0x001AA4CB File Offset: 0x001A86CB
	public float Intensity { get; set; }

	// Token: 0x06004BDB RID: 19419 RVA: 0x001AA4D4 File Offset: 0x001A86D4
	public void Start()
	{
		if (this._forceTriplanar)
		{
			Shader.EnableKeyword("TRIPLANAR");
		}
		else
		{
			Shader.DisableKeyword("TRIPLANAR");
		}
		if (this._useFakeRippleLight)
		{
			Shader.EnableKeyword("FAKERIPPLELIGHT");
			return;
		}
		Shader.DisableKeyword("FAKERIPPLELIGHT");
	}

	// Token: 0x06004BDC RID: 19420 RVA: 0x001AA511 File Offset: 0x001A8711
	public void OnDestroy()
	{
		Shader.DisableKeyword("TRIPLANAR");
		Shader.DisableKeyword("FAKERIPPLELIGHT");
	}

	// Token: 0x06004BDD RID: 19421 RVA: 0x003AEE20 File Offset: 0x003AD020
	public void Update()
	{
		float deltaTime = Time.deltaTime;
		Vector4 waterCycle = this.WaterCucle.Update(deltaTime, this.Intensity);
		float dt = RainController.IsCameraUnderRain ? deltaTime : 0f;
		Vector4 environmentCycle = this.EnvironmentCucle.Update(dt, this.Intensity);
		this.method_0(waterCycle, environmentCycle);
	}

	// Token: 0x06004BDE RID: 19422 RVA: 0x003AEE74 File Offset: 0x003AD074
	public void method_0(Vector4 waterCycle, Vector4 environmentCycle)
	{
		Shader.SetGlobalVector(RippleController.int_0, waterCycle);
		Shader.SetGlobalVector(RippleController.int_1, new Vector4((float)this.RippleWaveCount, this.RippleWaveFreq));
		Shader.SetGlobalVector(RippleController.int_2, environmentCycle);
		Shader.SetGlobalTexture(RippleController.int_3, this.RippleTexture);
		Shader.SetGlobalFloat(RippleController.int_4, this.WetDropsSpecular);
		Shader.SetGlobalFloat(RippleController.int_5, this.WetDropsGlossness);
		Shader.SetGlobalFloat(RippleController.int_6, this.WetDropsAlbedo);
		Shader.SetGlobalFloat(RippleController.int_7, this.WetDropsNormal);
		Shader.SetGlobalFloat(RippleController.int_8, this.RippleFakeLightIntensity);
		Shader.SetGlobalFloat(RippleController.int_9, this.RainIntensityRippleScale);
		if (GClass4.IsAvailable)
		{
			Shader.SetGlobalVector(RippleController.int_10, -GClass4.Instance.SunDirection);
		}
	}

	// Token: 0x040042BD RID: 17085
	private static readonly int int_0 = Shader.PropertyToID("_WaterRippleCycle");

	// Token: 0x040042BE RID: 17086
	private static readonly int int_1 = Shader.PropertyToID("_WaterRippleConfig");

	// Token: 0x040042BF RID: 17087
	private static readonly int int_2 = Shader.PropertyToID("_EnvironmentRippleCycle");

	// Token: 0x040042C0 RID: 17088
	private static readonly int int_3 = Shader.PropertyToID("_RippleTexture");

	// Token: 0x040042C1 RID: 17089
	private static readonly int int_4 = Shader.PropertyToID("_WetDropSpecular");

	// Token: 0x040042C2 RID: 17090
	private static readonly int int_5 = Shader.PropertyToID("_WetDropGlossness");

	// Token: 0x040042C3 RID: 17091
	private static readonly int int_6 = Shader.PropertyToID("_WetDropAlbedo");

	// Token: 0x040042C4 RID: 17092
	private static readonly int int_7 = Shader.PropertyToID("_WetDropNormal");

	// Token: 0x040042C5 RID: 17093
	private static readonly int int_8 = Shader.PropertyToID("_RippleFakeLightIntensity");

	// Token: 0x040042C6 RID: 17094
	private static readonly int int_9 = Shader.PropertyToID("_RainIntensityRippleScale");

	// Token: 0x040042C7 RID: 17095
	private static readonly int int_10 = Shader.PropertyToID("_SunDirection");

	// Token: 0x040042C8 RID: 17096
	[CompilerGenerated]
	private float float_0;

	// Token: 0x040042C9 RID: 17097
	public Texture2D RippleTexture;

	// Token: 0x040042CA RID: 17098
	[Header("Water Ripples")]
	public RippleController.Cycle WaterCucle;

	// Token: 0x040042CB RID: 17099
	public int RippleWaveCount = 3;

	// Token: 0x040042CC RID: 17100
	public float RippleWaveFreq = 3f;

	// Token: 0x040042CD RID: 17101
	[Header("Environment Ripples")]
	public RippleController.Cycle EnvironmentCucle;

	// Token: 0x040042CE RID: 17102
	[Range(0f, 1f)]
	public float WetDropsSpecular = 0.576f;

	// Token: 0x040042CF RID: 17103
	[Range(0f, 1f)]
	public float WetDropsGlossness = 0.553f;

	// Token: 0x040042D0 RID: 17104
	[Range(0f, 1f)]
	public float WetDropsAlbedo = 0.248f;

	// Token: 0x040042D1 RID: 17105
	[Range(0f, 1f)]
	public float WetDropsNormal = 1f;

	// Token: 0x040042D2 RID: 17106
	[Range(0f, 3f)]
	public float RippleFakeLightIntensity = 0.4f;

	// Token: 0x040042D3 RID: 17107
	[Range(0f, 5f)]
	public float RainIntensityRippleScale = 2f;

	// Token: 0x040042D4 RID: 17108
	[SerializeField]
	private bool _forceTriplanar = true;

	// Token: 0x040042D5 RID: 17109
	[SerializeField]
	private bool _useFakeRippleLight = true;

	// Token: 0x020025C5 RID: 9669
	[Serializable]
	public class Cycle
	{
		// Token: 0x060117E8 RID: 71656 RVA: 0x00664314 File Offset: 0x00662514
		public Vector4 Update(float dt, float intensity)
		{
			this.Time += dt * this.CucleSpeed;
			float num = 1f / Mathf.Lerp(this.CucleLengthRelationMinMax.x, this.CucleLengthRelationMinMax.y, intensity);
			this.Time = RippleController.Cycle.smethod_0(this.Time, this.LastCucleLengthRelation, num);
			this.LastCucleLengthRelation = num;
			return new Vector4(this.Time, this.LastCucleLengthRelation, Mathf.InverseLerp(this.IntensityMinMax.x, this.IntensityMinMax.y, intensity));
		}

		// Token: 0x060117E9 RID: 71657 RVA: 0x00236095 File Offset: 0x00234295
		public static float smethod_0(float currentTime, float lastCucleLengthRelation, float newCucleLengthRelation)
		{
			return currentTime * (newCucleLengthRelation / lastCucleLengthRelation);
		}

		// Token: 0x0400DDEB RID: 56811
		public float CucleSpeed = 0.4f;

		// Token: 0x0400DDEC RID: 56812
		[GAttribute6(0.0001f, 1f, -1f)]
		public Vector2 CucleLengthRelationMinMax = new Vector2(0.01f, 1f);

		// Token: 0x0400DDED RID: 56813
		[GAttribute6(0f, 1f, -1f)]
		public Vector2 IntensityMinMax = new Vector2(0f, 0.1f);

		// Token: 0x0400DDEE RID: 56814
		[NonSerialized]
		public float Time;

		// Token: 0x0400DDEF RID: 56815
		[NonSerialized]
		public float LastCucleLengthRelation = 1f;
	}
}
