using System;

namespace EFT.UI
{
	// Token: 0x02001E9D RID: 7837
	public class AchievementGlobalProgressTooltip : LabelsTooltip
	{
		// Token: 0x0600F1B5 RID: 61877 RVA: 0x005D84F4 File Offset: 0x005D66F4
		public void Show(string title, float progressValue)
		{
			base.Show(title, 1);
			this._labelsPool[0].Show(string.Format("OtherPlayerProfile/AchievementGlobalProgressTooltip".Localized(null), (float)Math.Round((double)progressValue, 1)), null, null);
			this._labelsPool[0].gameObject.SetActive(true);
		}
	}
}
