using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout
{
	// Token: 0x020013C6 RID: 5062
	[UsedImplicitly]
	public class PermanentProductionView : ProduceViewBase<GClass2434, GClass2440>
	{
		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x0600A21F RID: 41503 RVA: 0x001E3BE6 File Offset: 0x001E1DE6
		public override bool ShowItemsListWindow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600A220 RID: 41504 RVA: 0x004E7E74 File Offset: 0x004E6074
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, GClass2440 scheme, GClass2434 producer, Action<string> getItems)
		{
			base.Show(itemUiContext, inventoryController, scheme, producer, null, getItems);
			this._getItemsButton.OnClick.AddListener(new UnityAction(base.GetProducedItems));
			this._restartButton.OnClick.AddListener(new UnityAction(this.method_4));
			Item hideoutSchemeItem = Singleton<ItemFactoryClass>.Instance.GetHideoutSchemeItem(base.Scheme.endProduct, scheme._id, EOwnerType.HideoutProduction, false);
			this._resultItemIconView.Show(hideoutSchemeItem, base.InventoryController, base.ItemUiContext);
			this.UI.AddDisposable<HideoutItemViewFactory>(this._resultItemIconView);
			this.fuelSelectionCell_0 = new FuelSelectionCell[base.Producer.UsingItems.Length];
			base.Producer.OnConsumableItemChanged += this.method_3;
			for (int i = 0; i < base.Producer.UsingItems.Length; i++)
			{
				PermanentProductionView.Class1931 @class = new PermanentProductionView.Class1931();
				@class.permanentProductionView_0 = this;
				BarterItemItemClass currentSelectedItem = base.Producer.UsingItems[i];
				@class.selectionView = UnityEngine.Object.Instantiate<FuelSelectionCell>(this._resourceContainerTemplate, this._resourceCellsContainer);
				this.fuelSelectionCell_0[i] = @class.selectionView;
				@class.selectionView.Show(currentSelectedItem, base.Producer, new Func<Item, bool>(PermanentProductionView.Class1930.class1930_0.method_0), new Action<Item>(@class.method_0));
				this.UI.AddDisposable(new Action(@class.method_1));
			}
			this.UpdateView();
		}

		// Token: 0x0600A221 RID: 41505 RVA: 0x004E7FF8 File Offset: 0x004E61F8
		public void method_1(FuelSelectionCell sender, Item selectedItem)
		{
			int num = Array.IndexOf<FuelSelectionCell>(this.fuelSelectionCell_0, sender);
			if (num < 0)
			{
				return;
			}
			if (base.Producer.InstallSupplySlot(selectedItem, num))
			{
				this.UpdateView();
			}
		}

		// Token: 0x0600A222 RID: 41506 RVA: 0x004E802C File Offset: 0x004E622C
		public override void UpdateView()
		{
			if (this == null)
			{
				return;
			}
			base.UpdateView();
			bool isWorking = base.Producer.IsWorking;
			this._productionStatus.gameObject.SetActive(isWorking);
			this._productionPercentagesPanel.gameObject.SetActive(isWorking);
			int itemsCount = base.Producer.CompleteItemsStorage.GetItemsCount(base.Scheme._id);
			this._loaderPanel.SetActive(base.GettingItems);
			this._getItemsButton.gameObject.SetActive(!base.GettingItems && itemsCount > 0);
			this._resultItemIconView.ShowInfo(base.Scheme.productionLimitCount > 1, false);
			if (base.Scheme.productionLimitCount > 1)
			{
				this._resultItemIconView.SetCounterText(string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", itemsCount, base.Scheme.productionLimitCount));
			}
			bool interactable = base.Producer.CanStart && base.Producer.CanStartByProductionCount();
			this._restartButton.Interactable = interactable;
			if (this.fuelSelectionCell_0 != null)
			{
				FuelSelectionCell[] array = this.fuelSelectionCell_0;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetProductionState(base.Producer.GetProductionState(base.Scheme._id));
				}
			}
		}

		// Token: 0x0600A223 RID: 41507 RVA: 0x004E8180 File Offset: 0x004E6380
		[UsedImplicitly]
		public void Update()
		{
			GClass2438 producingItem;
			if (!base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem))
			{
				return;
			}
			this.method_2(producingItem);
		}

		// Token: 0x0600A224 RID: 41508 RVA: 0x004E81B4 File Offset: 0x004E63B4
		public void method_2(GClass2438 producingItem)
		{
			this._productionStatus.SetMonospaceText(("hideout/" + EDetailsType.Producing.ToString()).Localized(null) + " (" + producingItem.EstimatedTimeInt.ToTimeString() + ")...", true);
			this._productionPercentages.SetMonospaceText(string.Format("{0}%", Mathf.FloorToInt((float)producingItem.Progress * 100f)), true);
		}

		// Token: 0x0600A225 RID: 41509 RVA: 0x001E3BE9 File Offset: 0x001E1DE9
		public void method_3(Item item, int index)
		{
			this.fuelSelectionCell_0[index].SetItem(item);
		}

		// Token: 0x0600A226 RID: 41510 RVA: 0x004E8234 File Offset: 0x004E6434
		public override void Close()
		{
			this.fuelSelectionCell_0 = null;
			this._getItemsButton.OnClick.RemoveListener(new UnityAction(base.GetProducedItems));
			base.Producer.OnConsumableItemChanged -= this.method_3;
			base.Close();
		}

		// Token: 0x0600A228 RID: 41512 RVA: 0x001E3C01 File Offset: 0x001E1E01
		[CompilerGenerated]
		public void method_4()
		{
			base.RestartProducing().HandleExceptions();
		}

		// Token: 0x0400841F RID: 33823
		private const string string_0 = "<color=#c5c3b2><b>{0}</b></color>/{1}";

		// Token: 0x04008420 RID: 33824
		[SerializeField]
		private HideoutItemViewFactory _resultItemIconView;

		// Token: 0x04008421 RID: 33825
		[SerializeField]
		private GameObject _productionPercentagesPanel;

		// Token: 0x04008422 RID: 33826
		[SerializeField]
		private TextMeshProUGUI _productionPercentages;

		// Token: 0x04008423 RID: 33827
		[SerializeField]
		private DefaultUIButton _getItemsButton;

		// Token: 0x04008424 RID: 33828
		[SerializeField]
		private TextMeshProUGUI _productionStatus;

		// Token: 0x04008425 RID: 33829
		[SerializeField]
		private FuelSelectionCell _resourceContainerTemplate;

		// Token: 0x04008426 RID: 33830
		[SerializeField]
		private Transform _resourceCellsContainer;

		// Token: 0x04008427 RID: 33831
		[SerializeField]
		private GameObject _loaderPanel;

		// Token: 0x04008428 RID: 33832
		private FuelSelectionCell[] fuelSelectionCell_0;

		// Token: 0x02002D90 RID: 11664
		[CompilerGenerated]
		[Serializable]
		public class Class1930
		{
			// Token: 0x060133E0 RID: 78816 RVA: 0x00248EBD File Offset: 0x002470BD
			public bool method_0(Item itemToTest)
			{
				return true;
			}

			// Token: 0x0400FE1E RID: 65054
			public static readonly PermanentProductionView.Class1930 class1930_0 = new PermanentProductionView.Class1930();

			// Token: 0x0400FE1F RID: 65055
			public static Func<Item, bool> func_0;
		}

		// Token: 0x02002D91 RID: 11665
		[CompilerGenerated]
		public class Class1931
		{
			// Token: 0x060133E2 RID: 78818 RVA: 0x00248EC8 File Offset: 0x002470C8
			public void method_0(Item selectedItem)
			{
				this.permanentProductionView_0.method_1(this.selectionView, selectedItem);
			}

			// Token: 0x060133E3 RID: 78819 RVA: 0x00248EDC File Offset: 0x002470DC
			public void method_1()
			{
				this.selectionView.Close();
				UnityEngine.Object.Destroy(this.selectionView.gameObject);
			}

			// Token: 0x0400FE20 RID: 65056
			public FuelSelectionCell selectionView;

			// Token: 0x0400FE21 RID: 65057
			public PermanentProductionView permanentProductionView_0;
		}
	}
}
