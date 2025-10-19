using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008EB RID: 2283
public class GClass977
{
	// Token: 0x060049F0 RID: 18928 RVA: 0x003A32A4 File Offset: 0x003A14A4
	public GClass977(ThermalVision thermalVision)
	{
		this.ThermalVision_0 = thermalVision;
	}

	// Token: 0x060049F1 RID: 18929 RVA: 0x003A3300 File Offset: 0x003A1500
	public void UpdateTexture(CommandBuffer commandBuffer)
	{
		if (this.ThermalVision_0 == null)
		{
			return;
		}
		if (this.Material_0 == null)
		{
			this.Material_0 = new Material(this.ThermalVision_0.GlitchUtilities.Shader);
			this.Material_0.hideFlags = HideFlags.DontSave;
		}
		this.method_0();
		this.method_1();
		commandBuffer.GetTemporaryRT(GClass977.Int_13, -1, -1);
		commandBuffer.Blit(BuiltinRenderTextureType.CameraTarget, GClass977.Int_13, this.Material_0, 0);
		commandBuffer.Blit(GClass977.Int_13, BuiltinRenderTextureType.CameraTarget, this.Material_0, 1);
		commandBuffer.ReleaseTemporaryRT(GClass977.Int_13);
	}

	// Token: 0x060049F2 RID: 18930 RVA: 0x003A33B0 File Offset: 0x003A15B0
	public void method_0()
	{
		GlitchUtilities glitchUtilities = this.ThermalVision_0.GlitchUtilities;
		Vector2 v = new Vector2(glitchUtilities.VerticalJumpCoef * this.method_2(glitchUtilities.VerticalJumpFrequency), glitchUtilities.VerticalJumpTimeScale);
		this.Material_0.SetVector(GClass977.Int_0, v);
		float num = glitchUtilities.ScanLineJitterCoef * this.method_2(glitchUtilities.ScanLineJitterFrequency);
		float y = Mathf.Clamp01(1f - num * 1.2f);
		float x = 0.002f + Mathf.Pow(num, 3f) * 0.05f;
		this.Material_0.SetVector(GClass977.Int_1, new Vector2(x, y));
		this.Material_0.SetFloat(GClass977.Int_2, glitchUtilities.HorizontalShake * this.method_2(glitchUtilities.HorizontalShakeFrequency));
		float value = glitchUtilities.ColorDriftCoef * glitchUtilities.MaxColorDrift * this.method_2(glitchUtilities.ColorDriftFrequency);
		this.Material_0.SetFloat(GClass977.Int_3, value);
		this.Material_0.SetFloat(GClass977.Int_4, glitchUtilities.DigitalMistakeIntensity * this.method_2(glitchUtilities.DigitalMistakeFrequency));
		this.Float_0 = glitchUtilities.ColorSwitchIntensity * this.method_2(glitchUtilities.ColorSwitchFrequency);
		this.Material_0.SetFloat(GClass977.Int_5, this.Float_0);
		this.Material_0.SetTexture(GClass977.Int_6, glitchUtilities.DisplacementMap);
	}

	// Token: 0x060049F3 RID: 18931 RVA: 0x003A3518 File Offset: 0x003A1718
	public void method_1()
	{
		GlitchUtilities glitchUtilities = this.ThermalVision_0.GlitchUtilities;
		this.Float_3 += Time.deltaTime * this.Float_0;
		if (this.Float_3 > this.Float_6)
		{
			this.Material_0.SetFloat(GClass977.Int_7, UnityEngine.Random.Range(-3f, 3f) * this.Float_0);
			this.Material_0.SetVector(GClass977.Int_8, Quaternion.AngleAxis((float)UnityEngine.Random.Range(0, 360) * this.Float_0, Vector3.forward) * Vector4.one);
			this.Float_3 = 0f;
			this.Float_6 = UnityEngine.Random.value;
		}
		if (this.Float_0 == 0f)
		{
			this.Material_0.SetFloat(GClass977.Int_7, 0f);
		}
		float num = glitchUtilities.VerticalFlipIntensity * this.method_2(glitchUtilities.VerticalFlipFrequency);
		this.Float_1 += Time.deltaTime * num;
		if (this.Float_1 > this.Float_4)
		{
			if (UnityEngine.Random.value < 0.1f * num)
			{
				this.Material_0.SetFloat(GClass977.Int_9, UnityEngine.Random.Range(0f, 1f) * num);
			}
			else
			{
				this.Material_0.SetFloat(GClass977.Int_9, 0f);
			}
			this.Float_1 = 0f;
			this.Float_4 = UnityEngine.Random.value / 10f;
		}
		if (num == 0f)
		{
			this.Material_0.SetFloat(GClass977.Int_9, 0f);
		}
		this.Float_2 += Time.deltaTime * num;
		if (this.Float_2 > this.Float_5)
		{
			if (UnityEngine.Random.value < 0.1f * num)
			{
				this.Material_0.SetFloat(GClass977.Int_10, 1f - UnityEngine.Random.Range(0f, 1f) * num);
			}
			else
			{
				this.Material_0.SetFloat(GClass977.Int_10, 1f);
			}
			this.Float_2 = 0f;
			this.Float_5 = UnityEngine.Random.value / 10f;
		}
		if (num == 0f)
		{
			this.Material_0.SetFloat(GClass977.Int_10, 1f);
		}
		if ((double)UnityEngine.Random.value < 0.05 * (double)glitchUtilities.DigitalMistakeIntensity)
		{
			this.Material_0.SetFloat(GClass977.Int_11, UnityEngine.Random.value * glitchUtilities.DigitalMistakeIntensity);
			this.Material_0.SetFloat(GClass977.Int_12, 1f - UnityEngine.Random.value * glitchUtilities.DigitalMistakeIntensity);
			return;
		}
		this.Material_0.SetFloat(GClass977.Int_11, 0f);
	}

	// Token: 0x060049F4 RID: 18932 RVA: 0x001A90BC File Offset: 0x001A72BC
	public float method_2(float frequency)
	{
		return (float)((UnityEngine.Random.Range(0f, 1f) < frequency) ? 1 : 0);
	}

	// Token: 0x04003FD7 RID: 16343
	[NonSerialized]
	public ThermalVision ThermalVision_0;

	// Token: 0x04003FD8 RID: 16344
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04003FD9 RID: 16345
	[NonSerialized]
	public float Float_0;

	// Token: 0x04003FDA RID: 16346
	[NonSerialized]
	public float Float_1 = 0.05f;

	// Token: 0x04003FDB RID: 16347
	[NonSerialized]
	public float Float_2 = 0.05f;

	// Token: 0x04003FDC RID: 16348
	[NonSerialized]
	public float Float_3 = 0.05f;

	// Token: 0x04003FDD RID: 16349
	[NonSerialized]
	public float Float_4 = 0.05f;

	// Token: 0x04003FDE RID: 16350
	[NonSerialized]
	public float Float_5 = 0.05f;

	// Token: 0x04003FDF RID: 16351
	[NonSerialized]
	public float Float_6 = 0.5f;

	// Token: 0x04003FE0 RID: 16352
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_VerticalJump");

	// Token: 0x04003FE1 RID: 16353
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_ScanLineJitter");

	// Token: 0x04003FE2 RID: 16354
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_HorizontalShake");

	// Token: 0x04003FE3 RID: 16355
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_ColorDrift");

	// Token: 0x04003FE4 RID: 16356
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_DigitalMistakeIntensity");

	// Token: 0x04003FE5 RID: 16357
	[NonSerialized]
	public static int Int_5 = Shader.PropertyToID("_ColorSwitchIntensity");

	// Token: 0x04003FE6 RID: 16358
	[NonSerialized]
	public static int Int_6 = Shader.PropertyToID("_DispTex");

	// Token: 0x04003FE7 RID: 16359
	[NonSerialized]
	public static int Int_7 = Shader.PropertyToID("_FilterRadius");

	// Token: 0x04003FE8 RID: 16360
	[NonSerialized]
	public static int Int_8 = Shader.PropertyToID("_Direction");

	// Token: 0x04003FE9 RID: 16361
	[NonSerialized]
	public static int Int_9 = Shader.PropertyToID("_Flip_up");

	// Token: 0x04003FEA RID: 16362
	[NonSerialized]
	public static int Int_10 = Shader.PropertyToID("_Flip_down");

	// Token: 0x04003FEB RID: 16363
	[NonSerialized]
	public static int Int_11 = Shader.PropertyToID("_Displace");

	// Token: 0x04003FEC RID: 16364
	[NonSerialized]
	public static int Int_12 = Shader.PropertyToID("_Scale");

	// Token: 0x04003FED RID: 16365
	[NonSerialized]
	public static int Int_13 = Shader.PropertyToID("_GlitchTempRT");
}
