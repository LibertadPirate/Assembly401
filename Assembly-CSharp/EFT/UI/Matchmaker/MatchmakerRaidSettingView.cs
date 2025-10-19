using System;
using TMPro;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FFC RID: 8188
	public class MatchmakerRaidSettingView : MonoBehaviour
	{
		// Token: 0x0600FD85 RID: 64901 RVA: 0x00223819 File Offset: 0x00221A19
		public void Awake()
		{
			this.canvasGroup_0 = base.GetComponent<CanvasGroup>();
		}

		// Token: 0x0600FD86 RID: 64902 RVA: 0x00223827 File Offset: 0x00221A27
		public void Refresh(string value, bool isActive)
		{
			this._valueText.text = value;
			this.canvasGroup_0.SetUnlockStatus(isActive, false);
		}

		// Token: 0x0400C2B1 RID: 49841
		[SerializeField]
		private TMP_Text _valueText;

		// Token: 0x0400C2B2 RID: 49842
		private CanvasGroup canvasGroup_0;
	}
}
