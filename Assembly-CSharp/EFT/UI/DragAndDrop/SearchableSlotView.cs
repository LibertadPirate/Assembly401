using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200200F RID: 8207
	[UsedImplicitly]
	public class SearchableSlotView : SlotView
	{
		// Token: 0x0600FE77 RID: 65143 RVA: 0x0060734C File Offset: 0x0060554C
		public override void Show(Slot slot, ItemContextAbstractClass parentItemContext, TraderControllerClass itemController, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance, bool canClickOnHeader = false)
		{
			this.UI.Dispose();
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			base.Show(slot, parentItemContext, itemController, itemUiContext, skills, insurance, canClickOnHeader);
			this.bool_1 = (itemController == slot.ParentItem.Owner);
			this.iplayerSearchController_0 = (itemController.SearchController as IPlayerSearchController);
			this.method_12(base.Slot.ContainedItem);
			if (this.iplayerSearchController_0 != null)
			{
				this.UI.BindEvent(this.iplayerSearchController_0.SearchOperations.ItemsChanged, new Action(this.method_15));
			}
			if (slot.ID == "Pockets" || slot.IsSpecial)
			{
				return;
			}
			Sprite sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("Slots/Equipment/" + slot.Name);
			if (sprite == null)
			{
				Debug.LogWarning("Icon " + slot.Name + " is null");
				return;
			}
			base.SetSlotBackImage(sprite);
		}

		// Token: 0x0600FE78 RID: 65144 RVA: 0x0022433A File Offset: 0x0022253A
		public void method_12(Item item)
		{
			this.method_13(item);
			this.method_14(item);
		}

		// Token: 0x0600FE79 RID: 65145 RVA: 0x00607448 File Offset: 0x00605648
		public void method_13(Item item)
		{
			CompoundItem compoundItem = item as CompoundItem;
			if (compoundItem == null)
			{
				return;
			}
			this._searchableItemView.Show(compoundItem, base.ParentItemContext.CreateChild(compoundItem), this.ItemController, null, this.ItemUiContext);
			this.compositeDisposableClass.AddDisposable<SearchableItemView>(this._searchableItemView);
		}

		// Token: 0x0600FE7A RID: 65146 RVA: 0x00607498 File Offset: 0x00605698
		public void method_14(Item item)
		{
			if (this.bool_1 && !(this._specSlotsPanel == null))
			{
				CompoundItem compoundItem = item as CompoundItem;
				if (compoundItem != null && compoundItem.Slots.Length != 0)
				{
					List<Slot> list = compoundItem.Slots.Where(new Func<Slot, bool>(SearchableSlotView.Class3342.class3342_0.method_0)).ToList<Slot>();
					if (list.Count == 0)
					{
						return;
					}
					this._specSlotsPanel.gameObject.SetActive(true);
					this._specSlotsPanel.SetAsLastSibling();
					this.compositeDisposableClass.AddDisposable(new Action(this.method_16));
					if (this._specSlotHeader != null)
					{
						this._specSlotHeader.text = "InventoryScreen/SpecialSlotsHeader".Localized(null).ToUpper();
					}
					foreach (Slot slot in list)
					{
						SearchableSlotView.Class3343 @class = new SearchableSlotView.Class3343();
						@class.itemSlotView = UnityEngine.Object.Instantiate<SlotView>(this._specSlotTemplate);
						@class.itemSlotView.transform.SetParent(this._specSlotsPanel, false);
						@class.itemSlotView.Show(slot, base.ParentItemContext, this.ItemController, this.ItemUiContext, this.Skills, this.InsuranceCompany, false);
						this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
					}
					return;
				}
			}
		}

		// Token: 0x0600FE7B RID: 65147 RVA: 0x00607624 File Offset: 0x00605824
		public void method_15()
		{
			bool flag = false;
			if (this.iplayerSearchController_0 != null)
			{
				using (IEnumerator<SearchContentOperation> enumerator = this.iplayerSearchController_0.SearchOperations.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Item == base.Slot.ContainedItem)
						{
							flag = true;
						}
					}
				}
			}
			if (this.itemView_0 != null)
			{
				this.itemView_0.IsBeingSearched.Value = flag;
			}
			this.SearchIcon.SetActive(flag);
		}

		// Token: 0x0600FE7C RID: 65148 RVA: 0x0022434A File Offset: 0x0022254A
		public override void DragStarted()
		{
			this._searchableItemView.HideContents();
			base.DragStarted();
		}

		// Token: 0x0600FE7D RID: 65149 RVA: 0x0022435D File Offset: 0x0022255D
		public override void DragCancelled()
		{
			this._searchableItemView.ShowContents();
			base.DragCancelled();
		}

		// Token: 0x0600FE7E RID: 65150 RVA: 0x00224370 File Offset: 0x00222570
		public override void OnAddToSlot(Item item, GEventArgs2 args)
		{
			base.OnAddToSlot(item, args);
			if (args.Status == CommandStatus.Succeed)
			{
				this.method_12(item);
			}
		}

		// Token: 0x0600FE7F RID: 65151 RVA: 0x0022438A File Offset: 0x0022258A
		public override void OnRemoveFromSlot(Item item, GEventArgs3 args)
		{
			base.OnRemoveFromSlot(item, args);
			if (args.Status == CommandStatus.Succeed)
			{
				this.compositeDisposableClass.Dispose();
				base.ShowGameObject();
				return;
			}
			this._searchableItemView.HideContents();
		}

		// Token: 0x0600FE81 RID: 65153 RVA: 0x002243CD File Offset: 0x002225CD
		[CompilerGenerated]
		public void method_16()
		{
			this._specSlotsPanel.gameObject.SetActive(false);
		}

		// Token: 0x0400C36D RID: 50029
		[SerializeField]
		private SearchableItemView _searchableItemView;

		// Token: 0x0400C36E RID: 50030
		[SerializeField]
		private Transform _specSlotsPanel;

		// Token: 0x0400C36F RID: 50031
		[SerializeField]
		private SlotView _specSlotTemplate;

		// Token: 0x0400C370 RID: 50032
		[SerializeField]
		private TMP_Text _specSlotHeader;

		// Token: 0x0400C371 RID: 50033
		private const string string_0 = "Pockets";

		// Token: 0x0400C372 RID: 50034
		private const string string_1 = "InventoryScreen/SpecialSlotsHeader";

		// Token: 0x0400C373 RID: 50035
		[CanBeNull]
		private IPlayerSearchController iplayerSearchController_0;

		// Token: 0x0400C374 RID: 50036
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400C375 RID: 50037
		private bool bool_1;

		// Token: 0x0200376B RID: 14187
		[CompilerGenerated]
		[Serializable]
		public class Class3342
		{
			// Token: 0x060154CC RID: 87244 RVA: 0x0025F9C3 File Offset: 0x0025DBC3
			public bool method_0(Slot slot)
			{
				return !(slot is GClass3125);
			}

			// Token: 0x04012090 RID: 73872
			public static readonly SearchableSlotView.Class3342 class3342_0 = new SearchableSlotView.Class3342();

			// Token: 0x04012091 RID: 73873
			public static Func<Slot, bool> func_0;
		}

		// Token: 0x0200376C RID: 14188
		[CompilerGenerated]
		public class Class3343
		{
			// Token: 0x060154CE RID: 87246 RVA: 0x0025F9D9 File Offset: 0x0025DBD9
			public void method_0()
			{
				this.itemSlotView.Close();
				UnityEngine.Object.Destroy(this.itemSlotView.gameObject);
			}

			// Token: 0x04012092 RID: 73874
			public SlotView itemSlotView;
		}
	}
}
