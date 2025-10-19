using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200089F RID: 2207
public class HBAOControl : MonoBehaviour
{
	// Token: 0x060047D4 RID: 18388 RVA: 0x00393D60 File Offset: 0x00391F60
	public void ToggleShowAO()
	{
		if (this.hbao.generalSettings.displayMode != HBAO_Core.DisplayMode.Normal)
		{
			HBAO_Core.GeneralSettings generalSettings = this.hbao.generalSettings;
			generalSettings.displayMode = HBAO_Core.DisplayMode.Normal;
			this.hbao.generalSettings = generalSettings;
			return;
		}
		HBAO_Core.GeneralSettings generalSettings2 = this.hbao.generalSettings;
		generalSettings2.displayMode = HBAO_Core.DisplayMode.AOOnly;
		this.hbao.generalSettings = generalSettings2;
	}

	// Token: 0x060047D5 RID: 18389 RVA: 0x00393DC0 File Offset: 0x00391FC0
	public void UpdateAoRadius()
	{
		HBAO_Core.AOSettings aoSettings = this.hbao.aoSettings;
		aoSettings.radius = this.aoRadiusSlider.value;
		this.hbao.aoSettings = aoSettings;
	}

	// Token: 0x04003D2A RID: 15658
	public HBAO hbao;

	// Token: 0x04003D2B RID: 15659
	public Slider aoRadiusSlider;
}
