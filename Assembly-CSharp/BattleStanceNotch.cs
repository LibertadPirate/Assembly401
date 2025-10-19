using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020007F2 RID: 2034
public class BattleStanceNotch : MonoBehaviour
{
	// Token: 0x060042F6 RID: 17142 RVA: 0x001A43B4 File Offset: 0x001A25B4
	public void Init(RectTransform rect)
	{
		base.transform.SetParent(rect);
		base.transform.ResetTransform();
		this.Show(true);
	}

	// Token: 0x060042F7 RID: 17143 RVA: 0x001A43D4 File Offset: 0x001A25D4
	public void Show(bool available)
	{
		base.gameObject.SetActive(true);
		this._notchImage.color = (available ? this._availableColor : this._unavailableColor);
	}

	// Token: 0x040036AE RID: 13998
	[SerializeField]
	private Color _availableColor;

	// Token: 0x040036AF RID: 13999
	[SerializeField]
	private Color _unavailableColor;

	// Token: 0x040036B0 RID: 14000
	[SerializeField]
	private Image _notchImage;
}
