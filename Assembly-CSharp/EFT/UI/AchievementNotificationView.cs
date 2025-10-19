using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E64 RID: 7780
	public class AchievementNotificationView : BaseNotificationView, GInterface482<GClass2556>
	{
		// Token: 0x170028DE RID: 10462
		// (get) Token: 0x0600EFEC RID: 61420 RVA: 0x00218E61 File Offset: 0x00217061
		public override bool ReturnToPool
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600EFED RID: 61421 RVA: 0x005D1800 File Offset: 0x005CFA00
		public void Init(GClass2556 notification)
		{
			base.Init(notification);
			this._title.text = notification.Title;
			this._achievementIcon.sprite = notification.Sprite;
			switch (notification.Rarity)
			{
			case EAchievementRarity.Common:
				this._iconBorder.sprite = this._commonIconBorder;
				this._iconBackground.sprite = this._commonIconBackground;
				this._backgroundGlow.sprite = this._commonBackgroundGlow;
				return;
			case EAchievementRarity.Rare:
				this._iconBorder.sprite = this._rareIconBorder;
				this._iconBackground.sprite = this._rareIconBackground;
				this._backgroundGlow.sprite = this._rareBackgroundGlow;
				return;
			case EAchievementRarity.Legendary:
				this._iconBorder.sprite = this._legendaryIconBorder;
				this._iconBackground.sprite = this._legendaryIconBackground;
				this._backgroundGlow.sprite = this._legendaryBackgroundGlow;
				return;
			default:
				return;
			}
		}

		// Token: 0x0400B6BE RID: 46782
		[Space]
		[SerializeField]
		private CustomTextMeshProUGUI _title;

		// Token: 0x0400B6BF RID: 46783
		[Space]
		[SerializeField]
		private Image _achievementIcon;

		// Token: 0x0400B6C0 RID: 46784
		[SerializeField]
		private Image _iconBorder;

		// Token: 0x0400B6C1 RID: 46785
		[SerializeField]
		private Image _iconBackground;

		// Token: 0x0400B6C2 RID: 46786
		[SerializeField]
		private Image _backgroundGlow;

		// Token: 0x0400B6C3 RID: 46787
		[Space]
		[SerializeField]
		private Sprite _commonIconBorder;

		// Token: 0x0400B6C4 RID: 46788
		[SerializeField]
		private Sprite _rareIconBorder;

		// Token: 0x0400B6C5 RID: 46789
		[SerializeField]
		private Sprite _legendaryIconBorder;

		// Token: 0x0400B6C6 RID: 46790
		[Space]
		[SerializeField]
		private Sprite _commonIconBackground;

		// Token: 0x0400B6C7 RID: 46791
		[SerializeField]
		private Sprite _rareIconBackground;

		// Token: 0x0400B6C8 RID: 46792
		[SerializeField]
		private Sprite _legendaryIconBackground;

		// Token: 0x0400B6C9 RID: 46793
		[Space]
		[SerializeField]
		private Sprite _commonBackgroundGlow;

		// Token: 0x0400B6CA RID: 46794
		[SerializeField]
		private Sprite _rareBackgroundGlow;

		// Token: 0x0400B6CB RID: 46795
		[SerializeField]
		private Sprite _legendaryBackgroundGlow;
	}
}
