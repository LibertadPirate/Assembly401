using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000079 RID: 121
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Hue, Saturation, Value")]
public class CC_HueSaturationValue : CC_Base
{
	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000334 RID: 820 RVA: 0x00177839 File Offset: 0x00175A39
	// (set) Token: 0x06000335 RID: 821 RVA: 0x00177841 File Offset: 0x00175A41
	public float hue
	{
		get
		{
			return this.masterHue;
		}
		set
		{
			this.masterHue = value;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000336 RID: 822 RVA: 0x0017784A File Offset: 0x00175A4A
	// (set) Token: 0x06000337 RID: 823 RVA: 0x00177852 File Offset: 0x00175A52
	public float saturation
	{
		get
		{
			return this.masterSaturation;
		}
		set
		{
			this.masterSaturation = value;
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000338 RID: 824 RVA: 0x0017785B File Offset: 0x00175A5B
	// (set) Token: 0x06000339 RID: 825 RVA: 0x00177863 File Offset: 0x00175A63
	public float value
	{
		get
		{
			return this.masterValue;
		}
		set
		{
			this.masterValue = value;
		}
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00274604 File Offset: 0x00272804
	[ImageEffectTransformsToLDR]
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetVector(CC_HueSaturationValue.int_0, new Vector3(this.masterHue / 360f, this.masterSaturation * 0.01f, this.masterValue * 0.01f));
		if (this.advanced)
		{
			base.material.SetVector(CC_HueSaturationValue.int_1, new Vector3(this.redsHue / 360f, this.redsSaturation * 0.01f, this.redsValue * 0.01f));
			base.material.SetVector(CC_HueSaturationValue.int_2, new Vector3(this.yellowsHue / 360f, this.yellowsSaturation * 0.01f, this.yellowsValue * 0.01f));
			base.material.SetVector(CC_HueSaturationValue.int_3, new Vector3(this.greensHue / 360f, this.greensSaturation * 0.01f, this.greensValue * 0.01f));
			base.material.SetVector(CC_HueSaturationValue.int_4, new Vector3(this.cyansHue / 360f, this.cyansSaturation * 0.01f, this.cyansValue * 0.01f));
			base.material.SetVector(CC_HueSaturationValue.int_5, new Vector3(this.bluesHue / 360f, this.bluesSaturation * 0.01f, this.bluesValue * 0.01f));
			base.material.SetVector(CC_HueSaturationValue.int_6, new Vector3(this.magentasHue / 360f, this.magentasSaturation * 0.01f, this.magentasValue * 0.01f));
			DebugGraphics.Blit(source, destination, base.material, 1);
			return;
		}
		DebugGraphics.Blit(source, destination, base.material, 0);
	}

	// Token: 0x040001F4 RID: 500
	[Range(-180f, 180f)]
	public float masterHue;

	// Token: 0x040001F5 RID: 501
	[Range(-100f, 100f)]
	public float masterSaturation;

	// Token: 0x040001F6 RID: 502
	[Range(-100f, 100f)]
	public float masterValue;

	// Token: 0x040001F7 RID: 503
	[Range(-180f, 180f)]
	public float redsHue;

	// Token: 0x040001F8 RID: 504
	[Range(-100f, 100f)]
	public float redsSaturation;

	// Token: 0x040001F9 RID: 505
	[Range(-100f, 100f)]
	public float redsValue;

	// Token: 0x040001FA RID: 506
	[Range(-180f, 180f)]
	public float yellowsHue;

	// Token: 0x040001FB RID: 507
	[Range(-100f, 100f)]
	public float yellowsSaturation;

	// Token: 0x040001FC RID: 508
	[Range(-100f, 100f)]
	public float yellowsValue;

	// Token: 0x040001FD RID: 509
	[Range(-180f, 180f)]
	public float greensHue;

	// Token: 0x040001FE RID: 510
	[Range(-100f, 100f)]
	public float greensSaturation;

	// Token: 0x040001FF RID: 511
	[Range(-100f, 100f)]
	public float greensValue;

	// Token: 0x04000200 RID: 512
	[Range(-180f, 180f)]
	public float cyansHue;

	// Token: 0x04000201 RID: 513
	[Range(-100f, 100f)]
	public float cyansSaturation;

	// Token: 0x04000202 RID: 514
	[Range(-100f, 100f)]
	public float cyansValue;

	// Token: 0x04000203 RID: 515
	[Range(-180f, 180f)]
	public float bluesHue;

	// Token: 0x04000204 RID: 516
	[Range(-100f, 100f)]
	public float bluesSaturation;

	// Token: 0x04000205 RID: 517
	[Range(-100f, 100f)]
	public float bluesValue;

	// Token: 0x04000206 RID: 518
	[Range(-180f, 180f)]
	public float magentasHue;

	// Token: 0x04000207 RID: 519
	[Range(-100f, 100f)]
	public float magentasSaturation;

	// Token: 0x04000208 RID: 520
	[Range(-100f, 100f)]
	public float magentasValue;

	// Token: 0x04000209 RID: 521
	public bool advanced;

	// Token: 0x0400020A RID: 522
	public int currentChannel;

	// Token: 0x0400020B RID: 523
	private static readonly int int_0 = Shader.PropertyToID("_Master");

	// Token: 0x0400020C RID: 524
	private static readonly int int_1 = Shader.PropertyToID("_Reds");

	// Token: 0x0400020D RID: 525
	private static readonly int int_2 = Shader.PropertyToID("_Yellows");

	// Token: 0x0400020E RID: 526
	private static readonly int int_3 = Shader.PropertyToID("_Greens");

	// Token: 0x0400020F RID: 527
	private static readonly int int_4 = Shader.PropertyToID("_Cyans");

	// Token: 0x04000210 RID: 528
	private static readonly int int_5 = Shader.PropertyToID("_Blues");

	// Token: 0x04000211 RID: 529
	private static readonly int int_6 = Shader.PropertyToID("_Magentas");
}
