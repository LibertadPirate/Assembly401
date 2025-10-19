using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013D2 RID: 5074
	public abstract class ProduceViewBase<TItemsProducer, TProductionScheme> : UIElement, GInterface251 where TItemsProducer : GClass2431 where TProductionScheme : ProductionBuildAbstractClass
	{
		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x0600A306 RID: 41734 RVA: 0x001E459E File Offset: 0x001E279E
		// (set) Token: 0x0600A307 RID: 41735 RVA: 0x001E45A6 File Offset: 0x001E27A6
		public bool GettingItems { get; set; }

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x0600A308 RID: 41736 RVA: 0x001E45AF File Offset: 0x001E27AF
		// (set) Token: 0x0600A309 RID: 41737 RVA: 0x001E45B7 File Offset: 0x001E27B7
		public InventoryController InventoryController { get; set; }

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x0600A30A RID: 41738 RVA: 0x001E45C0 File Offset: 0x001E27C0
		// (set) Token: 0x0600A30B RID: 41739 RVA: 0x001E45C8 File Offset: 0x001E27C8
		public ItemUiContext ItemUiContext { get; set; }

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x0600A30C RID: 41740 RVA: 0x001E45D1 File Offset: 0x001E27D1
		// (set) Token: 0x0600A30D RID: 41741 RVA: 0x001E45D9 File Offset: 0x001E27D9
		public TItemsProducer Producer { get; set; }

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x0600A30E RID: 41742 RVA: 0x001E45E2 File Offset: 0x001E27E2
		// (set) Token: 0x0600A30F RID: 41743 RVA: 0x001E45EA File Offset: 0x001E27EA
		public TProductionScheme Scheme { get; set; }

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x0600A310 RID: 41744 RVA: 0x001E45F3 File Offset: 0x001E27F3
		// (set) Token: 0x0600A311 RID: 41745 RVA: 0x001E45FB File Offset: 0x001E27FB
		public Action<string> OnStartProducing { get; set; }

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x0600A312 RID: 41746 RVA: 0x001E4604 File Offset: 0x001E2804
		// (set) Token: 0x0600A313 RID: 41747 RVA: 0x001E460C File Offset: 0x001E280C
		public Action<string> OnGetProducedItems { get; set; }

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x0600A314 RID: 41748
		public abstract bool ShowItemsListWindow { get; }

		// Token: 0x0600A315 RID: 41749 RVA: 0x004EAC94 File Offset: 0x004E8E94
		public virtual void UpdateView()
		{
			EProductionState productionState = this.Producer.GetProductionState(this.Scheme._id);
			bool flag = productionState == EProductionState.Error;
			if (this._electricityNeededIcon != null)
			{
				this._electricityNeededIcon.gameObject.SetActive(this.Scheme.needFuelForAllProductionTime && !flag);
			}
			this.ApplyState(productionState, this._stateActiveObjects);
		}

		// Token: 0x0600A316 RID: 41750 RVA: 0x001E4615 File Offset: 0x001E2815
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, TProductionScheme scheme, TItemsProducer producer, Action<string> onStartProducing, Action<string> getProducedItems)
		{
			this.ItemUiContext = itemUiContext;
			this.InventoryController = inventoryController;
			this.Scheme = scheme;
			this.Producer = producer;
			this.OnStartProducing = onStartProducing;
			this.OnGetProducedItems = getProducedItems;
			base.ShowGameObject();
			this.UpdateView();
		}

		// Token: 0x0600A317 RID: 41751 RVA: 0x001E4650 File Offset: 0x001E2850
		public void GetProducedItems()
		{
			if (this.GettingItems)
			{
				return;
			}
			this.GettingItems = true;
			this.UpdateView();
			this.method_0().HandleExceptions();
		}

		// Token: 0x0600A318 RID: 41752 RVA: 0x004EAD0C File Offset: 0x004E8F0C
		public void ApplyState(EProductionState state, Dictionary<EProductionState, List<GameObject>> _stateActiveObjects)
		{
			if (_stateActiveObjects == null)
			{
				return;
			}
			foreach (KeyValuePair<EProductionState, List<GameObject>> keyValuePair in _stateActiveObjects)
			{
				EProductionState eproductionState;
				List<GameObject> list;
				keyValuePair.Deconstruct(out eproductionState, out list);
				EProductionState eproductionState2 = eproductionState;
				List<GameObject> list2 = list;
				if (eproductionState2 != state)
				{
					foreach (GameObject gameObject in list2)
					{
						gameObject.SetActive(false);
					}
				}
			}
			List<GameObject> list3;
			if (_stateActiveObjects.TryGetValue(state, out list3))
			{
				foreach (GameObject gameObject2 in list3)
				{
					gameObject2.SetActive(true);
				}
			}
		}

		// Token: 0x0600A319 RID: 41753 RVA: 0x004EADF0 File Offset: 0x004E8FF0
		public Task RestartProducing()
		{
			ProduceViewBase<TItemsProducer, TProductionScheme>.Struct648 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.produceViewBase_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProduceViewBase<TItemsProducer, TProductionScheme>.Struct648>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A31A RID: 41754 RVA: 0x004EAE34 File Offset: 0x004E9034
		public Task CancelProducing()
		{
			ProduceViewBase<TItemsProducer, TProductionScheme>.Struct646 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.produceViewBase_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProduceViewBase<TItemsProducer, TProductionScheme>.Struct646>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A31B RID: 41755 RVA: 0x004EAE78 File Offset: 0x004E9078
		public Task method_0()
		{
			ProduceViewBase<TItemsProducer, TProductionScheme>.Struct647 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.produceViewBase_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ProduceViewBase<TItemsProducer, TProductionScheme>.Struct647>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A31C RID: 41756 RVA: 0x001E4673 File Offset: 0x001E2873
		public ProduceViewBase()
		{
		}

		// Token: 0x0400847B RID: 33915
		protected const string REQUIREMENTS_NOT_FULFILLED = "hideout/Requirements are not fulfilled";

		// Token: 0x0400847C RID: 33916
		protected const string OUT_OF_FUEL = "hideout/Cannot start production without the fuel in Generator";

		// Token: 0x0400847D RID: 33917
		protected const string OTHER_ITEMS_READY = "hideout/Take crafted items";

		// Token: 0x0400847E RID: 33918
		protected const string RAGFAIR_UNAVAILABLE = "ragfair/Flea market is not available now";

		// Token: 0x0400847F RID: 33919
		protected const string HAVE_ALL_ITEMS = "Hideout/Craft/HaveAllCraftItems";

		// Token: 0x04008480 RID: 33920
		protected const string CANT_BUY_FIR_ITEMS = "Hideout/Craft/CantBuyFIRItems";

		// Token: 0x04008481 RID: 33921
		[SerializeField]
		protected Dictionary<EProductionState, List<GameObject>> _stateActiveObjects;

		// Token: 0x04008482 RID: 33922
		[SerializeField]
		protected DefaultUIButton _restartButton;

		// Token: 0x04008483 RID: 33923
		[SerializeField]
		protected DefaultUIButton _cancelButton;

		// Token: 0x04008484 RID: 33924
		[SerializeField]
		private InteractableElement _electricityNeededIcon;

		// Token: 0x04008485 RID: 33925
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04008486 RID: 33926
		[CompilerGenerated]
		private InventoryController inventoryController_0;

		// Token: 0x04008487 RID: 33927
		[CompilerGenerated]
		private ItemUiContext itemUiContext_0;

		// Token: 0x04008488 RID: 33928
		[CompilerGenerated]
		private TItemsProducer gparam_0;

		// Token: 0x04008489 RID: 33929
		[CompilerGenerated]
		private TProductionScheme gparam_1;

		// Token: 0x0400848A RID: 33930
		[CompilerGenerated]
		private Action<string> action_0;

		// Token: 0x0400848B RID: 33931
		[CompilerGenerated]
		private Action<string> action_1;
	}
}
