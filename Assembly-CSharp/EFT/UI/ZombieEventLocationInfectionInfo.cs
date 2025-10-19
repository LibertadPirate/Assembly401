using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E51 RID: 7761
	public class ZombieEventLocationInfectionInfo : UIElement
	{
		// Token: 0x0600EEDF RID: 61151 RVA: 0x005CC638 File Offset: 0x005CA838
		public void SetInfection(int infection, int redThreat)
		{
			this._label.text = string.Format("{0}%", infection);
			this._label.color = ((infection < redThreat) ? this._yellowColor : this._redColor);
			this._icon.sprite = ((infection < redThreat) ? this._yellowSprite : this._redSprite);
		}

		// Token: 0x0400B5A3 RID: 46499
		[SerializeField]
		private TMP_Text _label;

		// Token: 0x0400B5A4 RID: 46500
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B5A5 RID: 46501
		[SerializeField]
		private Sprite _yellowSprite;

		// Token: 0x0400B5A6 RID: 46502
		[SerializeField]
		private Sprite _redSprite;

		// Token: 0x0400B5A7 RID: 46503
		[SerializeField]
		private Color _yellowColor = new Color(0.8f, 0.325f, 0.129f, 1f);

		// Token: 0x0400B5A8 RID: 46504
		[SerializeField]
		private Color _redColor = new Color(0.996f, 0f, 0f);
	}
}
