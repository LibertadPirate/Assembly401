using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000898 RID: 2200
[RequireComponent(typeof(Camera))]
public class GrenadeFlashScreenEffect : MonoBehaviour
{
	// Token: 0x17000AC3 RID: 2755
	// (get) Token: 0x060047AE RID: 18350 RVA: 0x001A77C0 File Offset: 0x001A59C0
	// (set) Token: 0x060047AF RID: 18351 RVA: 0x001A77C8 File Offset: 0x001A59C8
	public float EffectStrength { get; set; }

	// Token: 0x060047B0 RID: 18352 RVA: 0x001A77D1 File Offset: 0x001A59D1
	public void Awake()
	{
		this.vector3_0 = this.PrismEffects.toneValues;
		Shader.SetGlobalFloat("_BlindnessCoef", 0f);
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x060047B1 RID: 18353 RVA: 0x001A77FF File Offset: 0x001A59FF
	public void OnEnable()
	{
		this.Awake();
	}

	// Token: 0x060047B2 RID: 18354 RVA: 0x001A7807 File Offset: 0x001A5A07
	public void OnDisable()
	{
		this.PrismEffects.toneValues = this.vector3_0;
	}

	// Token: 0x060047B3 RID: 18355 RVA: 0x001A781A File Offset: 0x001A5A1A
	public void Update()
	{
		this.PrismEffects.toneValues = this.vector3_0 * (1f - this.EffectStrength);
		Shader.SetGlobalFloat("_BlindnessCoef", this.EffectStrength);
	}

	// Token: 0x060047B4 RID: 18356 RVA: 0x00392F30 File Offset: 0x00391130
	public void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out src, out dest);
		}
		float num = (Time.time - this.float_1) / this.float_3;
		num = ((num > 1f) ? 0f : Mathf.Clamp01(num));
		num = this.WhiteBlack.Evaluate(num);
		this.FlashMaterial.SetFloat(GrenadeFlashScreenEffect.int_0, num * this.float_2);
		Graphics.Blit(src, dest, this.FlashMaterial);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(src, dest);
		}
	}

	// Token: 0x060047B5 RID: 18357 RVA: 0x001A784E File Offset: 0x001A5A4E
	public void Explode(float flashStrength)
	{
		this.float_1 = Time.time;
		this.float_2 = flashStrength;
		this.PrismEffects.toneValues = this.vector3_0;
	}

	// Token: 0x060047B6 RID: 18358 RVA: 0x001A7873 File Offset: 0x001A5A73
	public void OnDestroy()
	{
		Shader.SetGlobalFloat("_BlindnessCoef", 0f);
	}

	// Token: 0x04003CE4 RID: 15588
	private const string string_0 = "_BlindnessCoef";

	// Token: 0x04003CE5 RID: 15589
	public PrismEffects PrismEffects;

	// Token: 0x04003CE6 RID: 15590
	public AnimationCurve WhiteBlack;

	// Token: 0x04003CE7 RID: 15591
	public Material FlashMaterial;

	// Token: 0x04003CE8 RID: 15592
	[CompilerGenerated]
	private float float_0;

	// Token: 0x04003CE9 RID: 15593
	private Vector3 vector3_0 = new Vector3(7f, 0.3f, 0.3f);

	// Token: 0x04003CEA RID: 15594
	private float float_1;

	// Token: 0x04003CEB RID: 15595
	private float float_2 = 1f;

	// Token: 0x04003CEC RID: 15596
	private float float_3 = 1f;

	// Token: 0x04003CED RID: 15597
	private static readonly int int_0 = Shader.PropertyToID("_Coef");

	// Token: 0x04003CEE RID: 15598
	private SSAAPropagator ssaapropagator_0;
}
