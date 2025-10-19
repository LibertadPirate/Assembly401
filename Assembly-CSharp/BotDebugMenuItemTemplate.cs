using System;
using TMPro;
using UnityEngine;

// Token: 0x020007F4 RID: 2036
public class BotDebugMenuItemTemplate : MonoBehaviour
{
	// Token: 0x060042FB RID: 17147 RVA: 0x001A444C File Offset: 0x001A264C
	public void ChangeSelection(bool selected)
	{
		this._selector.SetActive(selected);
	}

	// Token: 0x060042FC RID: 17148 RVA: 0x001A445A File Offset: 0x001A265A
	public void SetArrowsVisible(bool left, bool right)
	{
		this._leftArrow.SetActive(left);
		this._rightArrow.SetActive(right);
	}

	// Token: 0x060042FD RID: 17149 RVA: 0x001A4474 File Offset: 0x001A2674
	public void SetHitActive(bool active)
	{
		this._hintRoot.SetActive(active);
	}

	// Token: 0x040036B3 RID: 14003
	public TMP_Text ItemLabel;

	// Token: 0x040036B4 RID: 14004
	public TMP_Text HintText;

	// Token: 0x040036B5 RID: 14005
	[SerializeField]
	private GameObject _selector;

	// Token: 0x040036B6 RID: 14006
	[SerializeField]
	private GameObject _leftArrow;

	// Token: 0x040036B7 RID: 14007
	[SerializeField]
	private GameObject _rightArrow;

	// Token: 0x040036B8 RID: 14008
	[SerializeField]
	private GameObject _hintRoot;
}
