using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000084 RID: 132
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Sharpen")]
public class CC_Sharpen : CC_Base
{
	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000360 RID: 864 RVA: 0x00177B49 File Offset: 0x00175D49
	// (set) Token: 0x06000361 RID: 865 RVA: 0x00177B51 File Offset: 0x00175D51
	public DesaturateEffect DesaturateEffectSettingsProvider { get; set; }

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000362 RID: 866 RVA: 0x00177B5A File Offset: 0x00175D5A
	// (set) Token: 0x06000363 RID: 867 RVA: 0x00177B62 File Offset: 0x00175D62
	public bool FailedToGetDesaturate { get; set; }

	// Token: 0x06000364 RID: 868 RVA: 0x00274FBC File Offset: 0x002731BC
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		if (this.strength == 0f && !this.DoDesaturate)
		{
			GClass860.BlitOrCopy(source, destination);
			if (this._ssaaPropagator != null)
			{
				this._ssaaPropagator.ReleaseSourceDestination(source, destination);
			}
			return;
		}
		if (!this.FailedToGetDesaturate && this.DesaturateEffectSettingsProvider == null)
		{
			this.DesaturateEffectSettingsProvider = base.GetComponent<DesaturateEffect>();
			if (this.DesaturateEffectSettingsProvider == null)
			{
				this.FailedToGetDesaturate = true;
			}
		}
		if (!this.FailedToGetDesaturate)
		{
			if (this.DoDesaturate)
			{
				this.DesaturateEffectSettingsProvider.enabled = false;
			}
			else
			{
				this.DesaturateEffectSettingsProvider.enabled = true;
			}
		}
		if (this.DoDesaturate)
		{
			if (!this.FailedToGetDesaturate)
			{
				base.material.SetTexture(CC_Sharpen.int_5, this.DesaturateEffectSettingsProvider.textureRamp);
				base.material.SetFloat(CC_Sharpen.int_6, Mathf.Clamp01(this.DesaturateEffectSettingsProvider.WeatherDesaturate));
				base.material.SetFloat(CC_Sharpen.int_7, Mathf.Clamp01(this.DesaturateEffectSettingsProvider.HealthDesaturate));
				base.material.SetVector(CC_Sharpen.int_9, new Vector4(this.DesaturateEffectSettingsProvider.rampOffsetR, this.DesaturateEffectSettingsProvider.rampOffsetG, this.DesaturateEffectSettingsProvider.rampOffsetB, 0f));
				base.material.SetFloat(CC_Sharpen.int_8, Mathf.Clamp01(this.MaskDesaturate));
				base.material.SetFloat(CC_Sharpen.int_10, this.DesaturateEffectSettingsProvider.Radius);
				base.material.SetFloat(CC_Sharpen.int_11, this.DesaturateEffectSettingsProvider.RadiusFalloff);
			}
			else
			{
				base.material.SetTexture(CC_Sharpen.int_5, this.textureRamp);
				base.material.SetFloat(CC_Sharpen.int_6, Mathf.Clamp01(this.WeatherDesaturate));
				base.material.SetFloat(CC_Sharpen.int_7, Mathf.Clamp01(this.HealthDesaturate));
				base.material.SetVector(CC_Sharpen.int_9, new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
				base.material.SetFloat(CC_Sharpen.int_8, Mathf.Clamp01(this.MaskDesaturate));
				base.material.SetFloat(CC_Sharpen.int_10, this.Radius);
				base.material.SetFloat(CC_Sharpen.int_11, this.RadiusFalloff);
			}
			CameraClass instance = CameraClass.Instance;
			float value = 1f;
			if (instance != null && instance.NightVision != null)
			{
				value = (float)(instance.NightVision.On ? 0 : 1);
			}
			base.material.SetFloat(CC_Sharpen.int_4, value);
			Shader.EnableKeyword(this.string_0);
		}
		base.material.SetFloat(CC_Sharpen.int_0, 1f / (float)Screen.width);
		base.material.SetFloat(CC_Sharpen.int_1, 1f / (float)Screen.height);
		base.material.SetFloat(CC_Sharpen.int_2, this.strength);
		base.material.SetFloat(CC_Sharpen.int_3, this.clamp);
		Graphics.Blit(source, destination, base.material);
		if (this.DoDesaturate)
		{
			Shader.DisableKeyword(this.string_0);
		}
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04000259 RID: 601
	[Range(0f, 5f)]
	public float strength = 0.6f;

	// Token: 0x0400025A RID: 602
	[Range(0f, 1f)]
	public float clamp = 0.05f;

	// Token: 0x0400025B RID: 603
	public bool DoDesaturate;

	// Token: 0x0400025C RID: 604
	private static readonly int int_0 = Shader.PropertyToID("_PX");

	// Token: 0x0400025D RID: 605
	private static readonly int int_1 = Shader.PropertyToID("_PY");

	// Token: 0x0400025E RID: 606
	private static readonly int int_2 = Shader.PropertyToID("_Strength");

	// Token: 0x0400025F RID: 607
	private static readonly int int_3 = Shader.PropertyToID("_Clamp");

	// Token: 0x04000260 RID: 608
	[CompilerGenerated]
	private DesaturateEffect desaturateEffect_0;

	// Token: 0x04000261 RID: 609
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x04000262 RID: 610
	public Texture textureRamp;

	// Token: 0x04000263 RID: 611
	public float rampOffsetR;

	// Token: 0x04000264 RID: 612
	public float rampOffsetG;

	// Token: 0x04000265 RID: 613
	public float rampOffsetB;

	// Token: 0x04000266 RID: 614
	public float WeatherDesaturate;

	// Token: 0x04000267 RID: 615
	public float HealthDesaturate;

	// Token: 0x04000268 RID: 616
	public float MaskDesaturate;

	// Token: 0x04000269 RID: 617
	public Vector2 MinMaxRadius = new Vector2(0.325f, 1f);

	// Token: 0x0400026A RID: 618
	[Range(0f, 1f)]
	public float Radius = 1f;

	// Token: 0x0400026B RID: 619
	[Range(0f, 1f)]
	public float RadiusFalloff = 0.425f;

	// Token: 0x0400026C RID: 620
	private static readonly int int_4 = Shader.PropertyToID("_NightVisionRatio");

	// Token: 0x0400026D RID: 621
	private static readonly int int_5 = Shader.PropertyToID("_RampTex");

	// Token: 0x0400026E RID: 622
	private static readonly int int_6 = Shader.PropertyToID("_DesatWeather");

	// Token: 0x0400026F RID: 623
	private static readonly int int_7 = Shader.PropertyToID("_DesatHealth");

	// Token: 0x04000270 RID: 624
	private static readonly int int_8 = Shader.PropertyToID("_DesatMask");

	// Token: 0x04000271 RID: 625
	private static readonly int int_9 = Shader.PropertyToID("_RampOffset");

	// Token: 0x04000272 RID: 626
	private static readonly int int_10 = Shader.PropertyToID("_Radius");

	// Token: 0x04000273 RID: 627
	private static readonly int int_11 = Shader.PropertyToID("_RadiusFalloff");

	// Token: 0x04000274 RID: 628
	private readonly string string_0 = "CC_SHARPEN_DESATURATE";
}
