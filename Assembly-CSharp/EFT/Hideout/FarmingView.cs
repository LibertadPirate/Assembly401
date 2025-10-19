using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x020013C5 RID: 5061
	public class FarmingView : ProduceViewBase<GClass2435, GClass2440>
	{
		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x0600A210 RID: 41488 RVA: 0x001E3B16 File Offset: 0x001E1D16
		public override bool ShowItemsListWindow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600A211 RID: 41489 RVA: 0x004E7910 File Offset: 0x004E5B10
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, GClass2440 scheme, GClass2435 producer, Action<string> getProducedItems)
		{
			base.Show(itemUiContext, inventoryController, scheme, producer, null, getProducedItems);
			this._getItemsButton.OnClick.AddListener(new UnityAction(base.GetProducedItems));
			this._setAllButton.onClick.AddListener(new UnityAction(this.method_3));
			this._setOneButton.onClick.AddListener(new UnityAction(this.method_2));
			this._removeButton.onClick.AddListener(new UnityAction(this.method_1));
			this._restartButton.OnClick.AddListener(new UnityAction(this.method_8));
			ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
			if (base.Producer.SlotItemTemplate != null)
			{
				Item hideoutSchemeItem = instance.GetHideoutSchemeItem(base.Producer.SlotItemTemplate.Value, scheme.areaType.ToString("0"), EOwnerType.HideoutSlot, false);
				this._stashItemIconViewFactory.Show(hideoutSchemeItem, base.InventoryController, base.ItemUiContext);
				this.UI.AddDisposable<HideoutItemViewFactory>(this._stashItemIconViewFactory);
				this._installedIconViewFactory.Show(hideoutSchemeItem, base.InventoryController, base.ItemUiContext);
				this.UI.AddDisposable<HideoutItemViewFactory>(this._installedIconViewFactory);
			}
			Item hideoutSchemeItem2 = instance.GetHideoutSchemeItem(base.Scheme.endProduct, scheme._id, EOwnerType.HideoutProduction, false);
			this._resultItemIconViewFactory.Show(hideoutSchemeItem2, base.InventoryController, base.ItemUiContext);
			this.UI.AddDisposable<HideoutItemViewFactory>(this._resultItemIconViewFactory);
			this.method_6();
			this.method_5();
		}

		// Token: 0x0600A212 RID: 41490 RVA: 0x001E3B19 File Offset: 0x001E1D19
		public override void UpdateView()
		{
			if (this == null)
			{
				return;
			}
			base.UpdateView();
			this.method_5();
			this.method_6();
		}

		// Token: 0x0600A213 RID: 41491 RVA: 0x001E3B37 File Offset: 0x001E1D37
		public void method_1()
		{
			this.bool_1 = true;
			base.Producer.RemoveSupply(new Action(this.method_4));
			this.UpdateView();
		}

		// Token: 0x0600A214 RID: 41492 RVA: 0x001E3B5D File Offset: 0x001E1D5D
		public void method_2()
		{
			this.bool_1 = true;
			base.Producer.InstallSupplies(false, new Action(this.method_4));
			this.UpdateView();
		}

		// Token: 0x0600A215 RID: 41493 RVA: 0x001E3B84 File Offset: 0x001E1D84
		public void method_3()
		{
			this.bool_1 = true;
			base.Producer.InstallSupplies(true, new Action(this.method_4));
			this.UpdateView();
		}

		// Token: 0x0600A216 RID: 41494 RVA: 0x001E3BAB File Offset: 0x001E1DAB
		public void method_4()
		{
			this.bool_1 = false;
			this.UpdateView();
		}

		// Token: 0x0600A217 RID: 41495 RVA: 0x004E7A9C File Offset: 0x004E5C9C
		public void method_5()
		{
			this._stashItemIconViewFactory.SetCounterText(string.Format("<color=#c5c3b2>{0}</color>\n({1})", base.Producer.AvailableItemsCount, "stash".Localized(null)));
			this._installedIconViewFactory.SetCounterText(string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", base.Producer.InstalledSuppliesCount, base.Producer.MaxSuppliesCount));
		}

		// Token: 0x0600A218 RID: 41496 RVA: 0x004E7B10 File Offset: 0x004E5D10
		public void method_6()
		{
			int itemsCount = base.Producer.CompleteItemsStorage.GetItemsCount(base.Scheme._id);
			int itemsLimit = base.Producer.CompleteItemsStorage.GetItemsLimit(base.Scheme._id);
			bool flag = !base.GettingItems && itemsCount > 0;
			EProductionState productionState = base.Producer.GetProductionState(base.Scheme._id);
			base.ApplyState(productionState, this._stateActiveObjects);
			this._getItemsButton.gameObject.SetActive(flag);
			this._loaderPanel.SetActive(base.GettingItems);
			bool interactable = base.Producer.CanStart && base.Producer.CanStartByProductionCount() && base.Producer.CanStartScheme(base.Scheme);
			this._restartButton.Interactable = interactable;
			this._resultItemIconViewFactory.SetCounterText(string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", itemsCount, itemsLimit));
			GClass2438 producingItem;
			bool flag2 = base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem) && base.Producer.IsWorking;
			this._productionStatus.gameObject.SetActive(flag2);
			this._productionPercentagesPanel.SetActive(flag2);
			if (flag2)
			{
				this.method_7(producingItem);
			}
			this._statusContainer.SetActive(flag || base.GettingItems || flag2);
			bool value = !this.bool_1 && base.Producer.AvailableItemsCount > 0 && base.Producer.InstalledSuppliesCount < base.Producer.MaxSuppliesCount;
			bool value2 = !this.bool_1 && base.Producer.InstalledSuppliesCount > 0;
			CanvasGroup[] array = this._addButtonsCanvases;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetUnlockStatus(value, true);
			}
			array = this._removeButtonsCanvases;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetUnlockStatus(value2, true);
			}
		}

		// Token: 0x0600A219 RID: 41497 RVA: 0x004E7D20 File Offset: 0x004E5F20
		public void Update()
		{
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if ((utcNow - this.dateTime_0).TotalSeconds < 0.5)
			{
				return;
			}
			this.dateTime_0 = utcNow;
			GClass2438 producingItem;
			if (!base.Producer.ProducingItems.TryGetValue(base.Scheme._id, out producingItem))
			{
				return;
			}
			this.method_7(producingItem);
		}

		// Token: 0x0600A21A RID: 41498 RVA: 0x004E7D84 File Offset: 0x004E5F84
		public void method_7(GClass2438 producingItem)
		{
			this._productionStatus.SetMonospaceText(FarmingView.string_2.Localized(null) + " (" + producingItem.EstimatedTimeInt.ToTimeString() + ")...", true);
			this._productionPercentages.SetMonospaceText(string.Format("{0}%", Mathf.FloorToInt((float)producingItem.Progress * 100f)), true);
		}

		// Token: 0x0600A21B RID: 41499 RVA: 0x004E7DF0 File Offset: 0x004E5FF0
		public override void Close()
		{
			this._getItemsButton.OnClick.RemoveListener(new UnityAction(base.GetProducedItems));
			this._setAllButton.onClick.RemoveListener(new UnityAction(this.method_3));
			this._setOneButton.onClick.RemoveListener(new UnityAction(this.method_2));
			this._removeButton.onClick.RemoveListener(new UnityAction(this.method_1));
			base.Close();
		}

		// Token: 0x0600A21E RID: 41502 RVA: 0x001E3BD9 File Offset: 0x001E1DD9
		[CompilerGenerated]
		public void method_8()
		{
			base.RestartProducing().HandleExceptions();
		}

		// Token: 0x0400840A RID: 33802
		private const float float_0 = 0.5f;

		// Token: 0x0400840B RID: 33803
		private const string string_0 = "<color=#c5c3b2>{0}</color>\n({1})";

		// Token: 0x0400840C RID: 33804
		private const string string_1 = "<color=#c5c3b2><b>{0}</b></color>/{1}";

		// Token: 0x0400840D RID: 33805
		private static readonly string string_2 = "hideout/" + EDetailsType.Farming.ToStringNoBox<EDetailsType>();

		// Token: 0x0400840E RID: 33806
		[SerializeField]
		private HideoutItemViewFactory _stashItemIconViewFactory;

		// Token: 0x0400840F RID: 33807
		[SerializeField]
		private HideoutItemViewFactory _installedIconViewFactory;

		// Token: 0x04008410 RID: 33808
		[SerializeField]
		private HideoutItemViewFactory _resultItemIconViewFactory;

		// Token: 0x04008411 RID: 33809
		[SerializeField]
		private GameObject _productionPercentagesPanel;

		// Token: 0x04008412 RID: 33810
		[SerializeField]
		private TextMeshProUGUI _productionPercentages;

		// Token: 0x04008413 RID: 33811
		[SerializeField]
		private DefaultUIButton _getItemsButton;

		// Token: 0x04008414 RID: 33812
		[SerializeField]
		private TextMeshProUGUI _productionStatus;

		// Token: 0x04008415 RID: 33813
		[SerializeField]
		private GameObject _statusContainer;

		// Token: 0x04008416 RID: 33814
		[SerializeField]
		private Button _setAllButton;

		// Token: 0x04008417 RID: 33815
		[SerializeField]
		private Button _setOneButton;

		// Token: 0x04008418 RID: 33816
		[SerializeField]
		private Button _removeButton;

		// Token: 0x04008419 RID: 33817
		[SerializeField]
		private CanvasGroup[] _addButtonsCanvases;

		// Token: 0x0400841A RID: 33818
		[SerializeField]
		private CanvasGroup[] _removeButtonsCanvases;

		// Token: 0x0400841B RID: 33819
		[SerializeField]
		private GameObject _loaderPanel;

		// Token: 0x0400841C RID: 33820
		[SerializeField]
		private new Dictionary<EProductionState, List<GameObject>> _stateActiveObjects;

		// Token: 0x0400841D RID: 33821
		private bool bool_1;

		// Token: 0x0400841E RID: 33822
		private DateTime dateTime_0;
	}
}
