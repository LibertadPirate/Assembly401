using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F62 RID: 8034
	public abstract class BaseUiWindow : UIElement
	{
		// Token: 0x1700297E RID: 10622
		// (get) Token: 0x0600F7AE RID: 63406 RVA: 0x0021F195 File Offset: 0x0021D395
		public bool IsActive
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		// Token: 0x0600F7AF RID: 63407 RVA: 0x0021F1A2 File Offset: 0x0021D3A2
		public virtual void Awake()
		{
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			this._captionPanel.AddComponent<UIDragComponent>().Init(base.RectTransform, false);
		}

		// Token: 0x0600F7B0 RID: 63408 RVA: 0x0021F1D8 File Offset: 0x0021D3D8
		public BaseUiWindow()
		{
		}

		// Token: 0x0400BDCD RID: 48589
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400BDCE RID: 48590
		[SerializeField]
		private Button _closeButton;
	}
}
