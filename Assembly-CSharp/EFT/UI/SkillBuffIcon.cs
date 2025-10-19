using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EC6 RID: 7878
	public class SkillBuffIcon : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F2AA RID: 62122 RVA: 0x005DCA40 File Offset: 0x005DAC40
		public void Show(IPlayerBuff buff)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			base.ShowGameObject();
			this.iPlayerBuff = buff;
			this._image.sprite = (buff.Settings.IsBuff ? this._buffSprite : this._debuffSprite);
		}

		// Token: 0x0600F2AB RID: 62123 RVA: 0x005DCA90 File Offset: 0x005DAC90
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (!this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Show(this.iPlayerBuff.BuffName, null, 0f, null);
			}
		}

		// Token: 0x0600F2AC RID: 62124 RVA: 0x0021B0FF File Offset: 0x002192FF
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0600F2AD RID: 62125 RVA: 0x0021B11E File Offset: 0x0021931E
		public override void Close()
		{
			if (this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x0400B96A RID: 47466
		[SerializeField]
		private Image _image;

		// Token: 0x0400B96B RID: 47467
		[SerializeField]
		private Sprite _buffSprite;

		// Token: 0x0400B96C RID: 47468
		[SerializeField]
		private Sprite _debuffSprite;

		// Token: 0x0400B96D RID: 47469
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400B96E RID: 47470
		private IPlayerBuff iPlayerBuff;
	}
}
