using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.Events;

namespace UI.Hideout
{
	// Token: 0x020009D9 RID: 2521
	public class HideoutCustomizationOptionsWithSlotsPanel : HideoutCustomizationOptionsPanel
	{
		// Token: 0x06005286 RID: 21126 RVA: 0x003D4E80 File Offset: 0x003D3080
		public void Show(EHideoutCustomizationType customizationType, GClass2421 customizationController, Action<HideoutCustomizationOffer> slotClickHandler)
		{
			HideoutCustomizationOptionsWithSlotsPanel.Class728 @class = new HideoutCustomizationOptionsWithSlotsPanel.Class728();
			@class.customizationController = customizationController;
			@class.hideoutCustomizationOptionsWithSlotsPanel_0 = this;
			this.action_0 = new Action<ItemAddress, Item>(@class.customizationController.OnSlotItemSelectionChanged);
			this.func_0 = new Func<Item, bool>(@class.customizationController.CanSelect);
			this._slotClickHandler = slotClickHandler;
			this._icons = @class.customizationController.Icons;
			this._header.text = string.Format("Hideout/Customization/{0}/WindowHeader", customizationType).Localized(null);
			@class.customizationController.ItemSelectionInProcessAction += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
			this._cells.Clear();
			this._slotsGroup.transform.SetParent(this._allCellsContainer.transform);
			this.method_2(@class.customizationController.GetSlotOffers(customizationType), @class.customizationController.GetStashSlots());
			this._resetAllButton.OnClick.AddListener(new UnityAction(this.method_1));
			this.UI.AddDisposable(new Action(this._resetAllButton.OnClick.RemoveAllListeners));
			base.ShowGameObject();
		}

		// Token: 0x06005287 RID: 21127 RVA: 0x003D4FBC File Offset: 0x003D31BC
		public void method_0(bool itemSelectionInProcess)
		{
			foreach (HideoutCustomizationCell hideoutCustomizationCell in this._cells.Where(new Func<HideoutCustomizationCell, bool>(HideoutCustomizationOptionsWithSlotsPanel.Class727.class727_0.method_0)))
			{
				hideoutCustomizationCell.vmethod_0(!itemSelectionInProcess);
			}
			this._slotsGroup.SetInteractable(!itemSelectionInProcess);
		}

		// Token: 0x06005288 RID: 21128 RVA: 0x001AF0B5 File Offset: 0x001AD2B5
		public void method_1()
		{
		}

		// Token: 0x06005289 RID: 21129 RVA: 0x003D5040 File Offset: 0x003D3240
		public void method_2(IEnumerable<HideoutCustomizationSlotOffer> slotsOffers, Slot[] stashSlots)
		{
			AreaData[] source = Singleton<HideoutClass>.Instance.AreaDatas.Where(new Func<AreaData, bool>(HideoutCustomizationOptionsWithSlotsPanel.Class727.class727_0.method_1)).ToArray<AreaData>();
			GameObject currentCellsRow = base.CreateNewCellsRowIfNeeded(null);
			Dictionary<EAreaType, List<HideoutCustomizationSlotOffer>> dictionary = HideoutCustomizationOptionsWithSlotsPanel.smethod_1(slotsOffers);
			Tab tab = null;
			using (Dictionary<EAreaType, List<HideoutCustomizationSlotOffer>>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					HideoutCustomizationOptionsWithSlotsPanel.Class729 @class = new HideoutCustomizationOptionsWithSlotsPanel.Class729();
					KeyValuePair<EAreaType, List<HideoutCustomizationSlotOffer>> keyValuePair = enumerator.Current;
					EAreaType areaType;
					List<HideoutCustomizationSlotOffer> list;
					keyValuePair.Deconstruct(out areaType, out list);
					@class.areaType = areaType;
					List<HideoutCustomizationSlotOffer> offers = list;
					AreaData areaData = source.FirstOrDefault(new Func<AreaData, bool>(@class.method_0));
					if (areaData != null)
					{
						int currentLevel = areaData.CurrentLevel;
						string name = areaData.Template.Name;
						currentCellsRow = base.CreateNewCellsRowIfNeeded(currentCellsRow);
						Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociations = HideoutCustomizationOptionsWithSlotsPanel.smethod_0(stashSlots, offers);
						HideoutCustomizationCell hideoutCustomizationCell = base.CreateCell(offerSlotAssociations, currentCellsRow, areaData.Template.Type.ToString(), name, currentLevel <= 0, null);
						if (!hideoutCustomizationCell.IsLocked && tab == null)
						{
							tab = hideoutCustomizationCell;
						}
					}
				}
			}
			if (tab != null)
			{
				base.CreateTabGroup(tab);
			}
		}

		// Token: 0x0600528A RID: 21130 RVA: 0x003D5190 File Offset: 0x003D3390
		public static Dictionary<HideoutCustomizationOffer, Slot> smethod_0(Slot[] stashSlots, IEnumerable<HideoutCustomizationSlotOffer> offers)
		{
			Dictionary<HideoutCustomizationOffer, Slot> dictionary = new Dictionary<HideoutCustomizationOffer, Slot>();
			using (IEnumerator<HideoutCustomizationSlotOffer> enumerator = offers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					HideoutCustomizationOptionsWithSlotsPanel.Class730 @class = new HideoutCustomizationOptionsWithSlotsPanel.Class730();
					@class.offer = enumerator.Current;
					Slot slot = stashSlots.FirstOrDefault(new Func<Slot, bool>(@class.method_0));
					if (slot != null)
					{
						dictionary.Add(@class.offer, slot);
					}
					else
					{
						Debug.LogError("Could not find stash slot for " + @class.offer.SlotId);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600528B RID: 21131 RVA: 0x003D5224 File Offset: 0x003D3424
		public static Dictionary<EAreaType, List<HideoutCustomizationSlotOffer>> smethod_1(IEnumerable<HideoutCustomizationSlotOffer> slotsOffers)
		{
			Dictionary<EAreaType, List<HideoutCustomizationSlotOffer>> dictionary = new Dictionary<EAreaType, List<HideoutCustomizationSlotOffer>>();
			foreach (HideoutCustomizationSlotOffer hideoutCustomizationSlotOffer in slotsOffers)
			{
				EAreaType areaType = hideoutCustomizationSlotOffer.AreaType;
				if (dictionary.ContainsKey(areaType))
				{
					dictionary[areaType].Add(hideoutCustomizationSlotOffer);
				}
				else
				{
					dictionary.Add(areaType, new List<HideoutCustomizationSlotOffer>
					{
						hideoutCustomizationSlotOffer
					});
				}
			}
			return dictionary;
		}

		// Token: 0x0600528C RID: 21132 RVA: 0x001AF0B7 File Offset: 0x001AD2B7
		public override void OnCellSelected(HideoutCustomizationCell selectedCell)
		{
			base.OnCellSelected(selectedCell);
			this.method_3(selectedCell);
		}

		// Token: 0x0600528D RID: 21133 RVA: 0x003D52A0 File Offset: 0x003D34A0
		public void method_3(HideoutCustomizationCell selectedCell)
		{
			this._slotsGroup.Close();
			this._slotsGroup.transform.SetSiblingIndex(this._slotsGroup.transform.parent.childCount - 1);
			int siblingIndex = selectedCell.transform.parent.GetSiblingIndex();
			this._slotsGroup.transform.SetSiblingIndex(siblingIndex + 1);
			this._slotsGroup.Show(selectedCell.OfferSlotAssociations, this.action_0, this.func_0, this._slotClickHandler).HandleExceptions();
		}

		// Token: 0x0600528E RID: 21134 RVA: 0x001AF0C7 File Offset: 0x001AD2C7
		public override void Close()
		{
			this._slotsGroup.Close();
			this._slotsGroup.transform.SetParent(base.transform);
			base.Close();
		}

		// Token: 0x040048FB RID: 18683
		[SerializeField]
		private HideoutCustomizationSlotsGroupView _slotsGroup;

		// Token: 0x040048FC RID: 18684
		[SerializeField]
		private DefaultUIButton _resetAllButton;

		// Token: 0x040048FD RID: 18685
		private Action<ItemAddress, Item> action_0;

		// Token: 0x040048FE RID: 18686
		private Func<Item, bool> func_0;

		// Token: 0x02002629 RID: 9769
		[CompilerGenerated]
		[Serializable]
		public class Class727
		{
			// Token: 0x060118D7 RID: 71895 RVA: 0x00236A34 File Offset: 0x00234C34
			public bool method_0(HideoutCustomizationCell cell)
			{
				return !cell.IsLocked;
			}

			// Token: 0x060118D8 RID: 71896 RVA: 0x00236A3F File Offset: 0x00234C3F
			public bool method_1(AreaData x)
			{
				return x.DisplayInterface;
			}

			// Token: 0x0400DF93 RID: 57235
			public static readonly HideoutCustomizationOptionsWithSlotsPanel.Class727 class727_0 = new HideoutCustomizationOptionsWithSlotsPanel.Class727();

			// Token: 0x0400DF94 RID: 57236
			public static Func<HideoutCustomizationCell, bool> func_0;

			// Token: 0x0400DF95 RID: 57237
			public static Func<AreaData, bool> func_1;
		}

		// Token: 0x0200262A RID: 9770
		[CompilerGenerated]
		public class Class728
		{
			// Token: 0x060118DA RID: 71898 RVA: 0x00236A4F File Offset: 0x00234C4F
			public void method_0()
			{
				this.customizationController.ItemSelectionInProcessAction -= this.hideoutCustomizationOptionsWithSlotsPanel_0.method_0;
			}

			// Token: 0x0400DF96 RID: 57238
			public GClass2421 customizationController;

			// Token: 0x0400DF97 RID: 57239
			public HideoutCustomizationOptionsWithSlotsPanel hideoutCustomizationOptionsWithSlotsPanel_0;
		}

		// Token: 0x0200262B RID: 9771
		[CompilerGenerated]
		public class Class729
		{
			// Token: 0x060118DC RID: 71900 RVA: 0x00236A75 File Offset: 0x00234C75
			public bool method_0(AreaData a)
			{
				return a.Template.Type == this.areaType;
			}

			// Token: 0x0400DF98 RID: 57240
			public EAreaType areaType;
		}

		// Token: 0x0200262C RID: 9772
		[CompilerGenerated]
		public class Class730
		{
			// Token: 0x060118DE RID: 71902 RVA: 0x00236A92 File Offset: 0x00234C92
			public bool method_0(Slot s)
			{
				return s.Name == this.offer.SlotId;
			}

			// Token: 0x0400DF99 RID: 57241
			public HideoutCustomizationSlotOffer offer;
		}
	}
}
