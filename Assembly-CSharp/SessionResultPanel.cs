using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000809 RID: 2057
public class SessionResultPanel : MonoBehaviour
{
	// Token: 0x06004382 RID: 17282 RVA: 0x001A48DF File Offset: 0x001A2ADF
	public void Awake()
	{
		this._iconImage.sprite = this._icon;
		this._glowImage.sprite = this._glow;
	}

	// Token: 0x04003729 RID: 14121
	[SerializeField]
	private Sprite _icon;

	// Token: 0x0400372A RID: 14122
	[SerializeField]
	private Sprite _glow;

	// Token: 0x0400372B RID: 14123
	[SerializeField]
	private Image _iconImage;

	// Token: 0x0400372C RID: 14124
	[SerializeField]
	private Image _glowImage;
}
