using System;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200081A RID: 2074
public class FilterTab : Tab
{
	// Token: 0x060043A2 RID: 17314 RVA: 0x001A499C File Offset: 0x001A2B9C
	public override void OnAwake()
	{
		this.rectTransform_0 = this._filterIcon.GetComponent<RectTransform>();
		base.OnAwake();
	}

	// Token: 0x060043A3 RID: 17315 RVA: 0x00379F7C File Offset: 0x0037817C
	public void SetIcon(Sprite icon)
	{
		if (icon == null)
		{
			return;
		}
		this._filterIcon.sprite = icon;
		if (this.rectTransform_0 == null)
		{
			this.rectTransform_0 = this._filterIcon.GetComponent<RectTransform>();
		}
		this.rectTransform_0.sizeDelta = new Vector2(this._filterIcon.preferredWidth, this._filterIcon.preferredHeight);
	}

	// Token: 0x060043A4 RID: 17316 RVA: 0x001A49B5 File Offset: 0x001A2BB5
	public override void vmethod_0(bool active)
	{
		base.vmethod_0(active);
		this._filterIcon.ChangeImageAlpha(active ? 1f : 0.15f);
		base.GetComponent<ButtonFeedback>().enabled = active;
	}

	// Token: 0x04003798 RID: 14232
	[SerializeField]
	private Image _filterIcon;

	// Token: 0x04003799 RID: 14233
	private RectTransform rectTransform_0;
}
