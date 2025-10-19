using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FE2 RID: 8162
	public class ComradeView : UIElement
	{
		// Token: 0x0600FC61 RID: 64609 RVA: 0x00222946 File Offset: 0x00220B46
		public void TogglePlaceholder(bool active)
		{
			this._comradePlaceholder.gameObject.SetActive(active);
		}

		// Token: 0x0400C1DE RID: 49630
		[SerializeField]
		private Image _comradePlaceholder;
	}
}
