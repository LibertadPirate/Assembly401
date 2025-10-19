using System;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FDF RID: 8159
	public class CoopSettingsWindow : BaseUiWindow
	{
		// Token: 0x0600FBB7 RID: 64439 RVA: 0x002222E0 File Offset: 0x002204E0
		public void Show(RaidSettings raidSettings)
		{
			base.ShowGameObject();
			this._summaryView.Show(raidSettings);
			this.UI.AddDisposable(new Action(this._summaryView.Close));
		}

		// Token: 0x0400C1A2 RID: 49570
		[SerializeField]
		private MatchmakerRaidSettingsSummaryView _summaryView;
	}
}
