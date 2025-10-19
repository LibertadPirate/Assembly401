using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AchievementsSystem
{
	// Token: 0x02000B98 RID: 2968
	public class AchievementIconView : UIElement
	{
		// Token: 0x06005D10 RID: 23824 RVA: 0x001B6436 File Offset: 0x001B4636
		public void Show(bool unlocked, GClass4061 template, IBackEndSession session, Action<PointerEventData> onHoverStart = null, Action<PointerEventData> onHoverEnd = null)
		{
			base.ShowGameObject();
			this.method_0(unlocked, template, session);
			if (onHoverStart != null && onHoverEnd != null)
			{
				this._iconHoverTrigger.Init(onHoverStart, onHoverEnd);
			}
		}

		// Token: 0x06005D11 RID: 23825 RVA: 0x003F507C File Offset: 0x003F327C
		public void method_0(bool unlocked, GClass4061 template, IBackEndSession session)
		{
			if (template.Sprite == null)
			{
				this.method_1(template, session).HandleExceptions();
			}
			else
			{
				this._iconImage.sprite = template.Sprite;
			}
			switch (template.Rarity)
			{
			case EAchievementRarity.Common:
				this._iconBackground.sprite = this._commonIconBackground;
				this._iconBorder.sprite = this._commonIconBorder;
				break;
			case EAchievementRarity.Rare:
				this._iconBackground.sprite = this._rareIconBackground;
				this._iconBorder.sprite = this._rareIconBorder;
				break;
			case EAchievementRarity.Legendary:
				this._iconBackground.sprite = this._legendaryIconBackground;
				this._iconBorder.sprite = this._legendaryIconBorder;
				break;
			}
			this._iconCanvasGroup.alpha = (unlocked ? 1f : this._notCompletedAlpha);
		}

		// Token: 0x06005D12 RID: 23826 RVA: 0x003F5158 File Offset: 0x003F3358
		public Task method_1(GClass4061 template, GInterface221 session)
		{
			AchievementIconView.Struct232 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.achievementIconView_0 = this;
			@struct.template = template;
			@struct.session = session;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AchievementIconView.Struct232>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04005238 RID: 21048
		[SerializeField]
		private Sprite _commonIconBorder;

		// Token: 0x04005239 RID: 21049
		[SerializeField]
		private Sprite _rareIconBorder;

		// Token: 0x0400523A RID: 21050
		[SerializeField]
		private Sprite _legendaryIconBorder;

		// Token: 0x0400523B RID: 21051
		[SerializeField]
		private Sprite _commonIconBackground;

		// Token: 0x0400523C RID: 21052
		[SerializeField]
		private Sprite _rareIconBackground;

		// Token: 0x0400523D RID: 21053
		[SerializeField]
		private Sprite _legendaryIconBackground;

		// Token: 0x0400523E RID: 21054
		[SerializeField]
		private HoverTrigger _iconHoverTrigger;

		// Token: 0x0400523F RID: 21055
		[SerializeField]
		private Image _iconImage;

		// Token: 0x04005240 RID: 21056
		[SerializeField]
		private Image _iconBorder;

		// Token: 0x04005241 RID: 21057
		[SerializeField]
		private Image _iconBackground;

		// Token: 0x04005242 RID: 21058
		[SerializeField]
		private CanvasGroup _iconCanvasGroup;

		// Token: 0x04005243 RID: 21059
		[Space]
		[SerializeField]
		private float _notCompletedAlpha = 0.25f;
	}
}
