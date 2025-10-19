using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000094 RID: 148
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Desaturate")]
public class DesaturateEffect : ImageEffectBase
{
	// Token: 0x0600038F RID: 911 RVA: 0x002758C0 File Offset: 0x00273AC0
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		base.material.SetTexture(DesaturateEffect._rampTex, this.textureRamp);
		base.material.SetFloat(DesaturateEffect._desatWeather, Mathf.Clamp01(this.WeatherDesaturate));
		base.material.SetFloat(DesaturateEffect._desatHealth, Mathf.Clamp01(this.HealthDesaturate));
		base.material.SetVector(DesaturateEffect._rampOffset, new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
		base.material.SetFloat(DesaturateEffect._desatMask, Mathf.Clamp01(this.MaskDesaturate));
		base.material.SetFloat(DesaturateEffect._radius, this.Radius);
		base.material.SetFloat(DesaturateEffect._radiusFalloff, this.RadiusFalloff);
		CameraClass instance = CameraClass.Instance;
		float value = 1f;
		if (instance != null && instance.NightVision != null)
		{
			value = (float)(instance.NightVision.On ? 0 : 1);
		}
		base.material.SetFloat(DesaturateEffect._nightVisionRatio, value);
		Graphics.Blit(source, destination, base.material);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x040002C3 RID: 707
	public Texture textureRamp;

	// Token: 0x040002C4 RID: 708
	public float rampOffsetR;

	// Token: 0x040002C5 RID: 709
	public float rampOffsetG;

	// Token: 0x040002C6 RID: 710
	public float rampOffsetB;

	// Token: 0x040002C7 RID: 711
	[FormerlySerializedAs("desaturateAmount")]
	public float WeatherDesaturate;

	// Token: 0x040002C8 RID: 712
	public float HealthDesaturate;

	// Token: 0x040002C9 RID: 713
	public float MaskDesaturate;

	// Token: 0x040002CA RID: 714
	public Vector2 MinMaxRadius = new Vector2(0.325f, 1f);

	// Token: 0x040002CB RID: 715
	[Range(0f, 1f)]
	public float Radius = 1f;

	// Token: 0x040002CC RID: 716
	[Range(0f, 1f)]
	public float RadiusFalloff = 0.425f;

	// Token: 0x040002CD RID: 717
	private static readonly int _nightVisionRatio = Shader.PropertyToID("_NightVisionRatio");

	// Token: 0x040002CE RID: 718
	private static readonly int _rampTex = Shader.PropertyToID("_RampTex");

	// Token: 0x040002CF RID: 719
	private static readonly int _desatWeather = Shader.PropertyToID("_DesatWeather");

	// Token: 0x040002D0 RID: 720
	private static readonly int _desatHealth = Shader.PropertyToID("_DesatHealth");

	// Token: 0x040002D1 RID: 721
	private static readonly int _desatMask = Shader.PropertyToID("_DesatMask");

	// Token: 0x040002D2 RID: 722
	private static readonly int _rampOffset = Shader.PropertyToID("_RampOffset");

	// Token: 0x040002D3 RID: 723
	private static readonly int _radius = Shader.PropertyToID("_Radius");

	// Token: 0x040002D4 RID: 724
	private static readonly int _radiusFalloff = Shader.PropertyToID("_RadiusFalloff");
}
