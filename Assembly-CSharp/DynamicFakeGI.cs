using System;
using UnityEngine;

// Token: 0x020008A9 RID: 2217
[ExecuteInEditMode]
public class DynamicFakeGI : MonoBehaviour
{
	// Token: 0x06004847 RID: 18503 RVA: 0x001A7E39 File Offset: 0x001A6039
	public void Start()
	{
		if (!this.areaLight_0)
		{
			this.areaLight_0 = base.GetComponent<AreaLight>();
		}
		if (!this.light_0)
		{
			this.light_0 = base.GetComponent<Light>();
		}
	}

	// Token: 0x06004848 RID: 18504 RVA: 0x00399130 File Offset: 0x00397330
	public void Update()
	{
		if (!GClass4.IsAvailable)
		{
			return;
		}
		this.float_3 = Mathf.Clamp(Mathf.Lerp(MonoBehaviourSingleton<TOD_Sky>.Instance.AmbientColor.grayscale - this.lightSubtract, 1f, 1f - this.minMaxWeatherInfluenceAmount) * this.intensityMultiplier, 0f, 500f);
		Color.RGBToHSV(this.hue, out this.float_0, out this.float_1, out this.float_2);
		this.color_0 = Color.HSVToRGB(this.float_0, this.float_1, this.float_3);
		if (this.areaLight_0)
		{
			this.areaLight_0.m_Color = this.color_0;
			return;
		}
		this.light_0.color = this.color_0;
	}

	// Token: 0x04003DAB RID: 15787
	[SerializeField]
	private float intensityMultiplier = 1f;

	// Token: 0x04003DAC RID: 15788
	[SerializeField]
	private float lightSubtract = 0.25f;

	// Token: 0x04003DAD RID: 15789
	[SerializeField]
	private Color hue = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04003DAE RID: 15790
	[Range(0f, 1f)]
	public float minMaxWeatherInfluenceAmount;

	// Token: 0x04003DAF RID: 15791
	private Light light_0;

	// Token: 0x04003DB0 RID: 15792
	private AreaLight areaLight_0;

	// Token: 0x04003DB1 RID: 15793
	private Color color_0;

	// Token: 0x04003DB2 RID: 15794
	private float float_0;

	// Token: 0x04003DB3 RID: 15795
	private float float_1;

	// Token: 0x04003DB4 RID: 15796
	private float float_2;

	// Token: 0x04003DB5 RID: 15797
	private float float_3;
}
