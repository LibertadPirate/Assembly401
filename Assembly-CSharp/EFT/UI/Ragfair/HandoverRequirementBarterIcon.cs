using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020AA RID: 8362
	public class HandoverRequirementBarterIcon : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x06010534 RID: 66868 RVA: 0x006251E0 File Offset: 0x006233E0
		public void Show(GClass2571 requisite, SimpleTooltip tooltip)
		{
			this.gclass2571_0 = requisite;
			this.simpleTooltip_0 = tooltip;
			if (this.gclass2571_0.IsDogtagRequired)
			{
				this.string_0 = string.Concat(new string[]
				{
					"Dogtag".Localized(null),
					" ≥ ",
					this.gclass2571_0.Level.ToString(),
					" ",
					"LVLKILLLIST".Localized(null),
					((this.gclass2571_0.Side != EDogtagExchangeSide.Any) ? (", " + this.gclass2571_0.Side.ToString()) : "").ToUpper()
				});
			}
			else
			{
				this.string_0 = this.gclass2571_0.RequiredItem.ShortName.Localized(null);
			}
			if (requisite.OnlyFunctional)
			{
				this.string_0 = this.string_0 + "\n(" + "ragfair/Only functional".Localized(null) + ")";
			}
			base.ShowGameObject();
			this.UpdateView();
		}

		// Token: 0x06010535 RID: 66869 RVA: 0x002299E5 File Offset: 0x00227BE5
		public void UpdateView()
		{
			this._barterIcon.color = (this.gclass2571_0.Enough ? this._selectedColor : this._unavailableColor);
		}

		// Token: 0x06010536 RID: 66870 RVA: 0x006252F4 File Offset: 0x006234F4
		public void OnPointerEnter([CanBeNull] PointerEventData eventData)
		{
			this.simpleTooltip_0.Show(string.Concat(new string[]
			{
				this.string_0,
				" <b>(",
				Mathf.Clamp(this.gclass2571_0.PreparedItemsCount, 0, this.gclass2571_0.RequiredItemsCount).ToString(),
				" / ",
				this.gclass2571_0.RequiredItemsCount.ToString(),
				")</b>"
			}), null, 0f, null);
		}

		// Token: 0x06010537 RID: 66871 RVA: 0x00229A0D File Offset: 0x00227C0D
		public void OnPointerExit([CanBeNull] PointerEventData eventData)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0400C92A RID: 51498
		[SerializeField]
		private Image _barterIcon;

		// Token: 0x0400C92B RID: 51499
		[SerializeField]
		private Color _unavailableColor;

		// Token: 0x0400C92C RID: 51500
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400C92D RID: 51501
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400C92E RID: 51502
		private string string_0;

		// Token: 0x0400C92F RID: 51503
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C930 RID: 51504
		private GClass2571 gclass2571_0;
	}
}
