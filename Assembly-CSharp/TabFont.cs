using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200081F RID: 2079
public class TabFont : Tab
{
	// Token: 0x060043C7 RID: 17351 RVA: 0x001A4B50 File Offset: 0x001A2D50
	public override void OnPointerEnter(PointerEventData eventData)
	{
		this._label.SetFontStyle(this._hoverFont);
		this._label.color = this._hoverColor;
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x001A4B74 File Offset: 0x001A2D74
	public override void OnPointerExit(PointerEventData eventData)
	{
		this._label.SetFontStyle(this._defaultFont);
		this._label.color = this._defaultColor;
	}

	// Token: 0x060043C9 RID: 17353 RVA: 0x001A4B98 File Offset: 0x001A2D98
	public override void vmethod_0(bool active)
	{
		this.Interactable = active;
	}

	// Token: 0x040037B3 RID: 14259
	[SerializeField]
	private CustomTextMeshProUGUI _label;

	// Token: 0x040037B4 RID: 14260
	[SerializeField]
	private Color _defaultColor;

	// Token: 0x040037B5 RID: 14261
	[SerializeField]
	private Color _hoverColor;

	// Token: 0x040037B6 RID: 14262
	[SerializeField]
	private FontStyle _defaultFont;

	// Token: 0x040037B7 RID: 14263
	[SerializeField]
	private FontStyle _hoverFont;
}
