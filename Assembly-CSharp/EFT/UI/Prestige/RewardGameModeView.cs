using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Prestige
{
	// Token: 0x02001FD0 RID: 8144
	[UsedImplicitly]
	public class RewardGameModeView : UIElement
	{
		// Token: 0x0600FB0C RID: 64268 RVA: 0x005FA8FC File Offset: 0x005F8AFC
		public void Show(GClass4050.ERewardGameMode viewMode)
		{
			this.UI.Dispose();
			bool flag = viewMode != GClass4050.ERewardGameMode.Arena;
			this._onState.SetActive(flag);
			this._offState.SetActive(!flag);
			this._modeName.text = viewMode.Localized(EStringCase.None);
			base.ShowGameObject();
		}

		// Token: 0x0400C104 RID: 49412
		[SerializeField]
		private GameObject _onState;

		// Token: 0x0400C105 RID: 49413
		[SerializeField]
		private GameObject _offState;

		// Token: 0x0400C106 RID: 49414
		[SerializeField]
		private TMP_Text _modeName;
	}
}
