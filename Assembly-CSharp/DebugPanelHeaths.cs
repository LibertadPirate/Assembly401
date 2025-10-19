using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000800 RID: 2048
public class DebugPanelHeaths : MonoBehaviour
{
	// Token: 0x17000A61 RID: 2657
	// (get) Token: 0x0600431E RID: 17182 RVA: 0x00378494 File Offset: 0x00376694
	public RectTransform RectTransform
	{
		get
		{
			RectTransform result;
			if ((result = this.rectTransform_0) == null)
			{
				result = (this.rectTransform_0 = base.transform.RectTransform());
			}
			return result;
		}
	}

	// Token: 0x0600431F RID: 17183 RVA: 0x003784C0 File Offset: 0x003766C0
	public void UpdateHealth(GStruct17 heathsData)
	{
		this.IconsHealthHead.color = this.GetHealthColor(heathsData.HealthHead, heathsData.MaxHealthHead);
		this.IconsHealthBody.color = this.GetHealthColor(heathsData.HealthBody, heathsData.MaxHealthBody);
		this.IconsHealthStomach.color = this.GetHealthColor(heathsData.HealthStomach, heathsData.MaxHealthStomach);
		this.IconsHealthLeftArm.color = this.GetHealthColor(heathsData.HealthLeftArm, heathsData.MaxHealthLeftArm);
		this.IconsHealthRightArm.color = this.GetHealthColor(heathsData.HealthRightArm, heathsData.MaxHealthRightArm);
		this.IconsHealthLeftLeg.color = this.GetHealthColor(heathsData.HealthLeftLeg, heathsData.MaxHealthLeftLeg);
		this.IconsHealthRightLeg.color = this.GetHealthColor(heathsData.HealthRightLeg, heathsData.MaxHealthRightLeg);
	}

	// Token: 0x06004320 RID: 17184 RVA: 0x00378598 File Offset: 0x00376798
	public Color GetHealthColor(int currentHealth, int maxHealth)
	{
		if (currentHealth == 0)
		{
			return Color.black;
		}
		if (currentHealth * 2 > maxHealth)
		{
			return Color.Lerp(Color.yellow, Color.green, ((float)currentHealth - (float)maxHealth * 0.5f) / (float)maxHealth);
		}
		return Color.Lerp(Color.yellow, Color.red, ((float)maxHealth * 0.5f - (float)currentHealth) / ((float)maxHealth * 0.5f));
	}

	// Token: 0x040036E7 RID: 14055
	public Image IconsHealthHead;

	// Token: 0x040036E8 RID: 14056
	public Image IconsHealthBody;

	// Token: 0x040036E9 RID: 14057
	public Image IconsHealthStomach;

	// Token: 0x040036EA RID: 14058
	public Image IconsHealthLeftArm;

	// Token: 0x040036EB RID: 14059
	public Image IconsHealthRightArm;

	// Token: 0x040036EC RID: 14060
	public Image IconsHealthLeftLeg;

	// Token: 0x040036ED RID: 14061
	public Image IconsHealthRightLeg;

	// Token: 0x040036EE RID: 14062
	private RectTransform rectTransform_0;
}
