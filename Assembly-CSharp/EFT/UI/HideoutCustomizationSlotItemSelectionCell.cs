using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E04 RID: 7684
	public class HideoutCustomizationSlotItemSelectionCell : ItemSelectionCell, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x17002843 RID: 10307
		// (get) Token: 0x0600EBA5 RID: 60325 RVA: 0x002157F9 File Offset: 0x002139F9
		public override IEnumerable<Item> AvailableItems
		{
			get
			{
				return Singleton<HideoutClass>.Instance.GetAvailableItemsByFilter<Item>(base.SelectingItems, null, true);
			}
		}

		// Token: 0x0600EBA6 RID: 60326 RVA: 0x005BEE3C File Offset: 0x005BD03C
		public void Show([CanBeNull] Item currentSelectedItem, Func<Item, bool> selectionChecker, Action<Item> selectionHandler, Action slotClickHandler, IEnumerable<MongoID> filters, HideoutCustomizationOffer offer)
		{
			HideoutCustomizationSlotItemSelectionCell.Class2860 @class = new HideoutCustomizationSlotItemSelectionCell.Class2860();
			@class.slotClickHandler = slotClickHandler;
			@class.hideoutCustomizationSlotItemSelectionCell_0 = this;
			base.Show(currentSelectedItem, selectionChecker, selectionHandler, filters);
			this.hideoutCustomizationOffer_0 = offer;
			if (offer.QuestStatus == EQuestStatus.Success)
			{
				this._clickHandlerButton.onClick.AddListener(new UnityAction(@class.method_0));
				this.UI.AddDisposable(new Action(@class.method_1));
				return;
			}
			this.method_5();
		}

		// Token: 0x0600EBA7 RID: 60327 RVA: 0x0021580D File Offset: 0x00213A0D
		public void method_5()
		{
			this._lockIcon.gameObject.SetActive(true);
			this.SetItemsSetAbility(false);
			this.bool_2 = true;
		}

		// Token: 0x0600EBA8 RID: 60328 RVA: 0x0021582E File Offset: 0x00213A2E
		public override void SetItemsSetAbility(bool canSet)
		{
			if (this.bool_2)
			{
				return;
			}
			base.SetItemsSetAbility(canSet);
		}

		// Token: 0x0600EBA9 RID: 60329 RVA: 0x005BEEB8 File Offset: 0x005BD0B8
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.hideoutCustomizationOffer_0.QuestStatus != EQuestStatus.Success)
			{
				ItemUiContext.Instance.TaskConditionsTooltip.Show(this.hideoutCustomizationOffer_0.Title, this.hideoutCustomizationOffer_0.ProgressCheckers, this.hideoutCustomizationOffer_0.Conditions[EQuestStatus.AvailableForFinish], this.hideoutCustomizationOffer_0.QuestStatus == EQuestStatus.Success);
			}
		}

		// Token: 0x0600EBAA RID: 60330 RVA: 0x00215840 File Offset: 0x00213A40
		public void OnPointerExit(PointerEventData eventData)
		{
			ItemUiContext.Instance.TaskConditionsTooltip.Close();
		}

		// Token: 0x0600EBAB RID: 60331 RVA: 0x00215851 File Offset: 0x00213A51
		public override void Close()
		{
			ItemUiContext.Instance.TaskConditionsTooltip.Close();
			base.Close();
		}

		// Token: 0x0400B354 RID: 45908
		[SerializeField]
		private Button _clickHandlerButton;

		// Token: 0x0400B355 RID: 45909
		[SerializeField]
		private Image _lockIcon;

		// Token: 0x0400B356 RID: 45910
		private HideoutCustomizationOffer hideoutCustomizationOffer_0;

		// Token: 0x0400B357 RID: 45911
		private bool bool_2;

		// Token: 0x02003489 RID: 13449
		[CompilerGenerated]
		public class Class2860
		{
			// Token: 0x06014BE9 RID: 84969 RVA: 0x002592B8 File Offset: 0x002574B8
			public void method_0()
			{
				Action action = this.slotClickHandler;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014BEA RID: 84970 RVA: 0x002592CA File Offset: 0x002574CA
			public void method_1()
			{
				this.hideoutCustomizationSlotItemSelectionCell_0._clickHandlerButton.onClick.RemoveAllListeners();
			}

			// Token: 0x040116F7 RID: 71415
			public Action slotClickHandler;

			// Token: 0x040116F8 RID: 71416
			public HideoutCustomizationSlotItemSelectionCell hideoutCustomizationSlotItemSelectionCell_0;
		}
	}
}
