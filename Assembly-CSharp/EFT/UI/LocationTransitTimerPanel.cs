using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D92 RID: 7570
	public class LocationTransitTimerPanel : BattleUIPanel
	{
		// Token: 0x0600E7E2 RID: 59362 RVA: 0x005B1A10 File Offset: 0x005AFC10
		public void Show(float time, string overrideLocalizationKey = null)
		{
			base.StopAllCoroutines();
			base.ShowGameObject();
			string localizationKey = overrideLocalizationKey ?? "Transition in {0:F1}";
			base.StartCoroutine(base.Co_ShowInfoPanel(0.5f, 1f));
			base.StartCoroutine(this.method_0(time, localizationKey));
		}

		// Token: 0x0600E7E3 RID: 59363 RVA: 0x00212752 File Offset: 0x00210952
		public override void Close()
		{
			base.StopAllCoroutines();
			base.Close();
		}

		// Token: 0x0600E7E4 RID: 59364 RVA: 0x00212760 File Offset: 0x00210960
		public IEnumerator method_0(float time, string localizationKey)
		{
			LocationTransitTimerPanel.Class2770 @class = new LocationTransitTimerPanel.Class2770(0);
			@class.locationTransitTimerPanel_0 = this;
			@class.time = time;
			@class.localizationKey = localizationKey;
			return @class;
		}

		// Token: 0x0400AF96 RID: 44950
		private const string string_0 = "Transition in {0:F1}";

		// Token: 0x0400AF97 RID: 44951
		[SerializeField]
		private TextMeshProUGUI _extractionLabel;
	}
}
