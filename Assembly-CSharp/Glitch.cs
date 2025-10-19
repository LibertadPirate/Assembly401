using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000891 RID: 2193
[RequireComponent(typeof(Camera))]
public class Glitch : MonoBehaviour
{
	// Token: 0x06004749 RID: 18249 RVA: 0x0038ED74 File Offset: 0x0038CF74
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.material_0 == null)
		{
			this.material_0 = new Material(this._shader);
			this.material_0.hideFlags = HideFlags.DontSave;
		}
		this.method_0();
		this.method_1();
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height);
		DebugGraphics.Blit(source, temporary, this.material_0, 0);
		DebugGraphics.Blit(temporary, destination, this.material_0, 1);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x0600474A RID: 18250 RVA: 0x0038EDF0 File Offset: 0x0038CFF0
	public void method_0()
	{
		Vector2 v = new Vector2(this._verticalJumpCoef * this.method_2(this._verticalJumpFrequency), this._verticalJumpTimeScale);
		this.material_0.SetVector(Glitch.int_0, v);
		float num = this._scanLineJitterCoef * this.method_2(this._scanLineJitterFrequency);
		float y = Mathf.Clamp01(1f - num * 1.2f);
		float x = 0.002f + Mathf.Pow(num, 3f) * 0.05f;
		this.material_0.SetVector(Glitch.int_1, new Vector2(x, y));
		this.material_0.SetFloat(Glitch.int_2, this._horizontalShake * this.method_2(this._horizontalShakeFrequency));
		float value = this._colorDriftCoef * this._maxColorDrift * this.method_2(this._colorDriftFrequency);
		this.material_0.SetFloat(Glitch.int_3, value);
		this.material_0.SetFloat(Glitch.int_4, this._digitalMistakeIntensity * this.method_2(this._digitalMistakeFrequency));
		this.float_0 = this._colorSwitchIntensity * this.method_2(this._colorSwitchFrequency);
		this.material_0.SetFloat(Glitch.int_5, this.float_0);
		this.material_0.SetTexture(Glitch.int_6, this._displacementMap);
	}

	// Token: 0x0600474B RID: 18251 RVA: 0x0038EF48 File Offset: 0x0038D148
	public void method_1()
	{
		this.float_3 += Time.deltaTime * this.float_0;
		if (this.float_3 > this.float_6)
		{
			this.material_0.SetFloat(Glitch.int_7, UnityEngine.Random.Range(-3f, 3f) * this.float_0);
			this.material_0.SetVector(Glitch.int_8, Quaternion.AngleAxis((float)UnityEngine.Random.Range(0, 360) * this.float_0, Vector3.forward) * Vector4.one);
			this.float_3 = 0f;
			this.float_6 = UnityEngine.Random.value;
		}
		if (this.float_0 == 0f)
		{
			this.material_0.SetFloat(Glitch.int_7, 0f);
		}
		float num = this._verticalFlipIntensity * this.method_2(this._verticalFlipFrequency);
		this.float_1 += Time.deltaTime * num;
		if (this.float_1 > this.float_4)
		{
			if (UnityEngine.Random.value < 0.1f * num)
			{
				this.material_0.SetFloat(Glitch.int_9, UnityEngine.Random.Range(0f, 1f) * num);
			}
			else
			{
				this.material_0.SetFloat(Glitch.int_9, 0f);
			}
			this.float_1 = 0f;
			this.float_4 = UnityEngine.Random.value / 10f;
		}
		if (num == 0f)
		{
			this.material_0.SetFloat(Glitch.int_9, 0f);
		}
		this.float_2 += Time.deltaTime * num;
		if (this.float_2 > this.float_5)
		{
			if (UnityEngine.Random.value < 0.1f * num)
			{
				this.material_0.SetFloat(Glitch.int_10, 1f - UnityEngine.Random.Range(0f, 1f) * num);
			}
			else
			{
				this.material_0.SetFloat(Glitch.int_10, 1f);
			}
			this.float_2 = 0f;
			this.float_5 = UnityEngine.Random.value / 10f;
		}
		if (num == 0f)
		{
			this.material_0.SetFloat(Glitch.int_10, 1f);
		}
		if ((double)UnityEngine.Random.value < 0.05 * (double)this._digitalMistakeIntensity)
		{
			this.material_0.SetFloat(Glitch.int_11, UnityEngine.Random.value * this._digitalMistakeIntensity);
			this.material_0.SetFloat(Glitch.int_12, 1f - UnityEngine.Random.value * this._digitalMistakeIntensity);
			return;
		}
		this.material_0.SetFloat(Glitch.int_11, 0f);
	}

	// Token: 0x0600474C RID: 18252 RVA: 0x001A721C File Offset: 0x001A541C
	public float method_2(float frequency)
	{
		return (float)((UnityEngine.Random.Range(0f, 1f) < frequency) ? 1 : 0);
	}

	// Token: 0x04003BD5 RID: 15317
	[SerializeField]
	private Shader _shader;

	// Token: 0x04003BD6 RID: 15318
	[SerializeField]
	private Texture2D _displacementMap;

	// Token: 0x04003BD7 RID: 15319
	[Header("Digital Mistake")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _digitalMistakeIntensity;

	// Token: 0x04003BD8 RID: 15320
	[SerializeField]
	[Range(0f, 1f)]
	private float _digitalMistakeFrequency = 1f;

	// Token: 0x04003BD9 RID: 15321
	[Header("Vertical Flip")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _verticalFlipIntensity;

	// Token: 0x04003BDA RID: 15322
	[SerializeField]
	[Range(0f, 1f)]
	private float _verticalFlipFrequency = 1f;

	// Token: 0x04003BDB RID: 15323
	[Header("Color Switch")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _colorSwitchIntensity;

	// Token: 0x04003BDC RID: 15324
	[SerializeField]
	[Range(0f, 1f)]
	private float _colorSwitchFrequency = 1f;

	// Token: 0x04003BDD RID: 15325
	private float float_0;

	// Token: 0x04003BDE RID: 15326
	[Header("Vertical Jump")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _verticalJumpCoef;

	// Token: 0x04003BDF RID: 15327
	[SerializeField]
	[Range(0f, 1f)]
	private float _verticalJumpFrequency = 1f;

	// Token: 0x04003BE0 RID: 15328
	[SerializeField]
	private float _verticalJumpTimeScale = 11.3f;

	// Token: 0x04003BE1 RID: 15329
	[Header("Scan Line Jitter")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _scanLineJitterCoef;

	// Token: 0x04003BE2 RID: 15330
	[SerializeField]
	[Range(0f, 1f)]
	private float _scanLineJitterFrequency = 1f;

	// Token: 0x04003BE3 RID: 15331
	[Header("Horizontal Shake")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _horizontalShake;

	// Token: 0x04003BE4 RID: 15332
	[SerializeField]
	[Range(0f, 1f)]
	private float _horizontalShakeFrequency = 1f;

	// Token: 0x04003BE5 RID: 15333
	[Header("Color Drift")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _colorDriftCoef;

	// Token: 0x04003BE6 RID: 15334
	[SerializeField]
	[Range(0f, 1f)]
	private float _colorDriftFrequency = 1f;

	// Token: 0x04003BE7 RID: 15335
	[SerializeField]
	private float _maxColorDrift = 0.06f;

	// Token: 0x04003BE8 RID: 15336
	private Material material_0;

	// Token: 0x04003BE9 RID: 15337
	private float float_1 = 0.05f;

	// Token: 0x04003BEA RID: 15338
	private float float_2 = 0.05f;

	// Token: 0x04003BEB RID: 15339
	private float float_3 = 0.05f;

	// Token: 0x04003BEC RID: 15340
	private float float_4 = 0.05f;

	// Token: 0x04003BED RID: 15341
	private float float_5 = 0.05f;

	// Token: 0x04003BEE RID: 15342
	private float float_6 = 0.5f;

	// Token: 0x04003BEF RID: 15343
	private static readonly int int_0 = Shader.PropertyToID("_VerticalJump");

	// Token: 0x04003BF0 RID: 15344
	private static readonly int int_1 = Shader.PropertyToID("_ScanLineJitter");

	// Token: 0x04003BF1 RID: 15345
	private static readonly int int_2 = Shader.PropertyToID("_HorizontalShake");

	// Token: 0x04003BF2 RID: 15346
	private static readonly int int_3 = Shader.PropertyToID("_ColorDrift");

	// Token: 0x04003BF3 RID: 15347
	private static readonly int int_4 = Shader.PropertyToID("_DigitalMistakeIntensity");

	// Token: 0x04003BF4 RID: 15348
	private static readonly int int_5 = Shader.PropertyToID("_ColorSwitchIntensity");

	// Token: 0x04003BF5 RID: 15349
	private static readonly int int_6 = Shader.PropertyToID("_DispTex");

	// Token: 0x04003BF6 RID: 15350
	private static readonly int int_7 = Shader.PropertyToID("_FilterRadius");

	// Token: 0x04003BF7 RID: 15351
	private static readonly int int_8 = Shader.PropertyToID("_Direction");

	// Token: 0x04003BF8 RID: 15352
	private static readonly int int_9 = Shader.PropertyToID("_Flip_up");

	// Token: 0x04003BF9 RID: 15353
	private static readonly int int_10 = Shader.PropertyToID("_Flip_down");

	// Token: 0x04003BFA RID: 15354
	private static readonly int int_11 = Shader.PropertyToID("_Displace");

	// Token: 0x04003BFB RID: 15355
	private static readonly int int_12 = Shader.PropertyToID("_Scale");
}
