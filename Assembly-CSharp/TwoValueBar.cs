using System;
using UnityEngine;

// Token: 0x02000823 RID: 2083
public class TwoValueBar : MonoBehaviour
{
	// Token: 0x060043E9 RID: 17385 RVA: 0x001A4C8F File Offset: 0x001A2E8F
	public void SetBase(float value)
	{
		this._baseFill.anchorMax = new Vector2(value, this._baseFill.anchorMax.y);
		this.float_0 = ((value > 0f) ? this._spacing : 0f);
	}

	// Token: 0x060043EA RID: 17386 RVA: 0x0037B008 File Offset: 0x00379208
	public void SetNew(float value)
	{
		this._newFill.anchorMin = new Vector2(this._baseFill.anchorMax.x, this._newFill.anchorMin.y);
		this._newFill.anchorMax = new Vector2(value, this._newFill.anchorMax.y);
		this._newFill.anchoredPosition = new Vector2(this.float_0, this._newFill.anchoredPosition.y);
		this._newFill.sizeDelta = new Vector2(-this.float_0, this._newFill.sizeDelta.y);
		if (this._newGlow == null)
		{
			return;
		}
		this._newGlow.anchorMin = new Vector2(value, this._newFill.anchorMin.y);
		this._newGlow.anchorMax = new Vector2(value, this._newFill.anchorMax.y);
	}

	// Token: 0x040037CB RID: 14283
	[SerializeField]
	private RectTransform _baseFill;

	// Token: 0x040037CC RID: 14284
	[SerializeField]
	private RectTransform _newFill;

	// Token: 0x040037CD RID: 14285
	[SerializeField]
	private RectTransform _newGlow;

	// Token: 0x040037CE RID: 14286
	[SerializeField]
	private float _spacing;

	// Token: 0x040037CF RID: 14287
	private float float_0;
}
