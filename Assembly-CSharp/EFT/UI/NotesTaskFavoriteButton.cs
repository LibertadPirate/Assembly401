using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EB7 RID: 7863
	public class NotesTaskFavoriteButton : UIElement
	{
		// Token: 0x0600F24C RID: 62028 RVA: 0x0021AD04 File Offset: 0x00218F04
		public void Start()
		{
			this._favoriteButton.onClick.AddListener(new UnityAction(this.method_0));
			this._notFavoriteButton.onClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x0600F24D RID: 62029 RVA: 0x0021AD3E File Offset: 0x00218F3E
		public void Init(string questId, GClass3794 favoriteQuests)
		{
			this.string_0 = questId;
			this.gclass3794_0 = favoriteQuests;
			this.method_1();
		}

		// Token: 0x0600F24E RID: 62030 RVA: 0x0021AD54 File Offset: 0x00218F54
		public void SetOpenState(bool isOpen)
		{
			if (!this.gclass3794_0.IsFavorite(this.string_0))
			{
				return;
			}
			this._favoriteBackground.color = (isOpen ? this._openColor : this._closeColor);
		}

		// Token: 0x0600F24F RID: 62031 RVA: 0x0021AD86 File Offset: 0x00218F86
		public void method_0()
		{
			this.gclass3794_0.ToggleFavorite(this.string_0);
			this.method_1();
		}

		// Token: 0x0600F250 RID: 62032 RVA: 0x005DAC4C File Offset: 0x005D8E4C
		public void method_1()
		{
			bool flag = this.gclass3794_0.IsFavorite(this.string_0);
			this._favoriteRoot.SetActive(flag);
			this._notFavoriteRoot.SetActive(!flag);
		}

		// Token: 0x0400B90A RID: 47370
		[SerializeField]
		private GameObject _favoriteRoot;

		// Token: 0x0400B90B RID: 47371
		[SerializeField]
		private GameObject _notFavoriteRoot;

		// Token: 0x0400B90C RID: 47372
		[SerializeField]
		private Button _favoriteButton;

		// Token: 0x0400B90D RID: 47373
		[SerializeField]
		private Button _notFavoriteButton;

		// Token: 0x0400B90E RID: 47374
		[SerializeField]
		private Image _favoriteBackground;

		// Token: 0x0400B90F RID: 47375
		[SerializeField]
		private Color _openColor;

		// Token: 0x0400B910 RID: 47376
		[SerializeField]
		private Color _closeColor;

		// Token: 0x0400B911 RID: 47377
		private GClass3794 gclass3794_0;

		// Token: 0x0400B912 RID: 47378
		private string string_0;
	}
}
