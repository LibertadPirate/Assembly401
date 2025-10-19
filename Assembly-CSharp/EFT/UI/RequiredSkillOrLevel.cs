using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DD5 RID: 7637
	public class RequiredSkillOrLevel : UIElement
	{
		// Token: 0x0600EA28 RID: 59944 RVA: 0x005B88D8 File Offset: 0x005B6AD8
		public void Show(string text, bool available, Color goodColor, Color badColor, Sprite icon = null, float textWidth = -1f)
		{
			base.ShowGameObject();
			this._text.color = (available ? goodColor : badColor);
			this._text.text = text;
			if (textWidth > 0f)
			{
				Vector2 sizeDelta = ((RectTransform)this._text.transform).sizeDelta;
				sizeDelta.x = textWidth;
				((RectTransform)this._text.transform).sizeDelta = sizeDelta;
				this._text.overflowMode = TextOverflowModes.Ellipsis;
			}
		}

		// Token: 0x0400B1A4 RID: 45476
		[SerializeField]
		private TextMeshProUGUI _text;
	}
}
