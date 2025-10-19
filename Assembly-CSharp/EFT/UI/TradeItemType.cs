using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F15 RID: 7957
	public class TradeItemType : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F4E9 RID: 62697 RVA: 0x005E614C File Offset: 0x005E434C
		public void Show(EItemType itemType)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			base.ShowGameObject();
			this._icon.gameObject.SetActive(itemType > EItemType.None);
			if (itemType == EItemType.None)
			{
				return;
			}
			this.eitemType_0 = itemType;
			this._icon.sprite = EFTHardSettings.Instance.StaticIcons.GetItemTypeIcon(itemType);
			this._icon.SetNativeSize();
			this._icon.color = (GClass842.True ? Color.white : this.color_0);
		}

		// Token: 0x0600F4EA RID: 62698 RVA: 0x005E61D4 File Offset: 0x005E43D4
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.simpleTooltip_0.Show(this.eitemType_0.ToString().Localized(null), null, 0f, null);
		}

		// Token: 0x0600F4EB RID: 62699 RVA: 0x0021CDCD File Offset: 0x0021AFCD
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0600F4EC RID: 62700 RVA: 0x0021CDDA File Offset: 0x0021AFDA
		public override void Close()
		{
			base.Close();
			if (this.simpleTooltip_0.isActiveAndEnabled)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400BBBD RID: 48061
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BBBE RID: 48062
		private readonly Color color_0 = new Color(0.51f, 0.04f, 0.031f);

		// Token: 0x0400BBBF RID: 48063
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400BBC0 RID: 48064
		private EItemType eitemType_0;
	}
}
