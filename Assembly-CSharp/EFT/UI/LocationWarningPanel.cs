using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E55 RID: 7765
	public class LocationWarningPanel : UIElement
	{
		// Token: 0x0600EEEF RID: 61167 RVA: 0x005CCFB0 File Offset: 0x005CB1B0
		public void SetByRules(LocationSettingsClass.Location.LocationRules rules)
		{
			base.gameObject.SetActive(!GClass842.DisabledForNow);
			if (rules <= LocationSettingsClass.Location.LocationRules.AvoidOwnPmc)
			{
				this._description.text = "Avoid the engagement of your own PMC".Localized(null);
				return;
			}
			if (rules != LocationSettingsClass.Location.LocationRules.AvoidAllPmc)
			{
				throw new ArgumentOutOfRangeException("rules", rules, null);
			}
			this._description.text = "Avoid the engagement of all PMCs".Localized(null);
		}

		// Token: 0x0600EEF0 RID: 61168 RVA: 0x005CD018 File Offset: 0x005CB218
		public void SetByLevel(bool unavailableByLevel, int minLocationLevel, int maxLocationLevel, int minPlayerLevel, int maxPlayerLevel)
		{
			base.gameObject.SetActive(unavailableByLevel);
			if (minPlayerLevel < minLocationLevel)
			{
				this._description.text = string.Format("The map is available to players from level".Localized(null), minLocationLevel);
				return;
			}
			if (maxPlayerLevel > maxLocationLevel)
			{
				this._description.text = string.Format("The map is available to players up to level".Localized(null), maxLocationLevel);
			}
		}

		// Token: 0x0400B5D5 RID: 46549
		[SerializeField]
		private CustomTextMeshProUGUI _description;
	}
}
