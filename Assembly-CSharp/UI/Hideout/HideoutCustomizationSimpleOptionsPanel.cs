using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

namespace UI.Hideout
{
	// Token: 0x020009DB RID: 2523
	public class HideoutCustomizationSimpleOptionsPanel : HideoutCustomizationOptionsPanel
	{
		// Token: 0x06005299 RID: 21145 RVA: 0x003D5678 File Offset: 0x003D3878
		public void Show(EHideoutCustomizationType customizationType, MongoID selectedItemId, IEnumerable<HideoutCustomizationGlobalOffer> globalOffers, HideoutCustomizationIcons icons, IEnumerable<GClass3679> availableCustomizations, Action<HideoutCustomizationOffer> slotClickHandler)
		{
			this._slotClickHandler = slotClickHandler;
			this._icons = icons;
			this._header.text = string.Format("Hideout/Customization/{0}/WindowHeader", customizationType).Localized(null);
			this._cells.Clear();
			this.method_0(globalOffers, selectedItemId, availableCustomizations);
			base.ShowGameObject();
		}

		// Token: 0x0600529A RID: 21146 RVA: 0x003D56D4 File Offset: 0x003D38D4
		public void method_0(IEnumerable<HideoutCustomizationGlobalOffer> globalOffers, MongoID selectedItemId, IEnumerable<GClass3679> availableCustomizations)
		{
			int num = 0;
			GameObject currentCellsRow = base.CreateNewCellsRowIfNeeded(null);
			Tab initialTab = null;
			using (IEnumerator<HideoutCustomizationGlobalOffer> enumerator = globalOffers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					HideoutCustomizationSimpleOptionsPanel.Class731 @class = new HideoutCustomizationSimpleOptionsPanel.Class731();
					@class.offer = enumerator.Current;
					num++;
					currentCellsRow = base.CreateNewCellsRowIfNeeded(currentCellsRow);
					GClass3679 gclass = Singleton<CustomizationSolverClass>.Instance.HideoutCustomizationItems.FirstOrDefault(new Func<GClass3679, bool>(@class.method_0));
					string spriteId = (gclass != null) ? gclass.Name : "";
					Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociations = new Dictionary<HideoutCustomizationOffer, Slot>
					{
						{
							@class.offer,
							null
						}
					};
					bool flag = availableCustomizations.Any(new Func<GClass3679, bool>(@class.method_1));
					HideoutCustomizationCell hideoutCustomizationCell = base.CreateCell(offerSlotAssociations, currentCellsRow, spriteId, null, !flag && @class.offer.QuestStatus != EQuestStatus.Success, new int?(num));
					if (gclass != null && selectedItemId == gclass.Id)
					{
						initialTab = hideoutCustomizationCell;
					}
				}
			}
			base.CreateTabGroup(initialTab);
		}

		// Token: 0x0600529B RID: 21147 RVA: 0x003D57E8 File Offset: 0x003D39E8
		public override void OnCellSelected(HideoutCustomizationCell selectedCell)
		{
			base.OnCellSelected(selectedCell);
			HideoutCustomizationOffer key = selectedCell.OfferSlotAssociations.First<KeyValuePair<HideoutCustomizationOffer, Slot>>().Key;
			Action<HideoutCustomizationOffer> slotClickHandler = this._slotClickHandler;
			if (slotClickHandler == null)
			{
				return;
			}
			slotClickHandler(key);
		}

		// Token: 0x0200262E RID: 9774
		[CompilerGenerated]
		public class Class731
		{
			// Token: 0x060118E2 RID: 71906 RVA: 0x00236ADB File Offset: 0x00234CDB
			public bool method_0(GClass3679 i)
			{
				return i.Id == this.offer.ItemId;
			}

			// Token: 0x060118E3 RID: 71907 RVA: 0x00236AF3 File Offset: 0x00234CF3
			public bool method_1(GClass3679 i)
			{
				return i.Id == this.offer.ItemId;
			}

			// Token: 0x0400DF9C RID: 57244
			public HideoutCustomizationGlobalOffer offer;
		}
	}
}
