using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF2 RID: 8178
	public class LocationPath : UIElement
	{
		// Token: 0x0600FD20 RID: 64800 RVA: 0x00600B9C File Offset: 0x005FED9C
		public void Show(LocationSettingsClass.Location source, LocationSettingsClass.Location destination, bool selected)
		{
			base.ShowGameObject();
			this._image.color = (selected ? this._selectedColor : this._idleColor);
			Vector2 relativeMapPos = source.RelativeMapPos;
			Vector2 vector = destination.RelativeMapPos - relativeMapPos;
			float magnitude = vector.magnitude;
			float z = (float)(Math.Atan2((double)vector.y, (double)vector.x) * 180.0 / 3.141592653589793);
			RectTransform rectTransform = (RectTransform)base.transform;
			rectTransform.anchorMin = relativeMapPos;
			rectTransform.anchorMax = new Vector2(relativeMapPos.x + magnitude, relativeMapPos.y);
			rectTransform.rotation = Quaternion.Euler(0f, 0f, z);
		}

		// Token: 0x0400C251 RID: 49745
		[SerializeField]
		private Image _image;

		// Token: 0x0400C252 RID: 49746
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400C253 RID: 49747
		[SerializeField]
		private Color _idleColor;
	}
}
