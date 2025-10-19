using System;
using Comfort.Common;
using EFT.UI;
using UnityEngine;

// Token: 0x02001E50 RID: 7760
public class GClass3790
{
	// Token: 0x0600EEDD RID: 61149 RVA: 0x005CC544 File Offset: 0x005CA744
	public void ProcessLocation(LocationSettingsClass.Location location, ZombieEventLocationInfectionInfo view)
	{
		BackendConfigSettingsClass.SeasonActivity seasonActivityConfig = Singleton<BackendConfigSettingsClass>.Instance.SeasonActivityConfig;
		BackendConfigSettingsClass.SeasonActivity.InfectionHalloween infectionHalloween = (seasonActivityConfig != null) ? seasonActivityConfig.InfectionHalloweenConfig : null;
		string text = (location != null) ? location.Id : null;
		if (!(text == "factory4_day") && !(text == "factory4_night"))
		{
			if (text == "Sandbox" || text == "Sandbox_high")
			{
				text = "Sandbox";
			}
		}
		else
		{
			text = "factory4";
		}
		int num;
		if (location != null && location.Enabled && !location.Locked && infectionHalloween != null && infectionHalloween.DisplayUIEnabled && infectionHalloween.LocationInfection.TryGetValue(text, out num) && num >= 1)
		{
			view.SetInfection(num, infectionHalloween.RedThreatValue);
			view.RectTransform().anchoredPosition = new Vector2(view.RectTransform().anchoredPosition.x, location.IsSecret ? -19f : -16f);
			view.ShowGameObject();
			return;
		}
		view.HideGameObject();
	}

	// Token: 0x0400B5A1 RID: 46497
	[NonSerialized]
	public const float Float_0 = -16f;

	// Token: 0x0400B5A2 RID: 46498
	[NonSerialized]
	public const float Float_1 = -19f;
}
