using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E08 RID: 7688
	[UsedImplicitly]
	public class HideoutCircleOfCultistsScreen : AbstractHideoutAreaTransferItemsScreen<HideoutCircleOfCultistsScreen.GClass3903, HideoutCircleOfCultistsScreen>
	{
		// Token: 0x0600EBD1 RID: 60369 RVA: 0x00215B17 File Offset: 0x00213D17
		public override void Awake()
		{
			base.Awake();
			this._donateButton.OnClick.AddListener(new UnityAction(this.method_15));
		}

		// Token: 0x0600EBD2 RID: 60370 RVA: 0x005BF28C File Offset: 0x005BD48C
		public override void Show(HideoutCircleOfCultistsScreen.GClass3903 controller)
		{
			base.Show(controller.AreaData, controller.InventoryController, false, controller.Session);
			this._inventoryController.RemoveItemEvent += this.method_10;
			this._inventoryController.AddItemEvent += this.method_11;
			this.UI.AddDisposable(new Action(this.method_17));
			this.UI.AddDisposable(new Action(this.method_18));
			TemplatedGridsView templatedGridsView = this._containedGridsView as TemplatedGridsView;
			if (templatedGridsView != null)
			{
				templatedGridsView.MaxItemsText.text = string.Format("Hideout/CircleOfCultists/MaxItemsCount".Localized(null), this._areaStash.Grids[0].MaxItemsCount);
			}
			GClass2442[] cultistsSchemes = Singleton<HideoutClass>.Instance.ProductionSchemesCollection.CultistsSchemes;
			this.productionBuildAbstractClass = (cultistsSchemes.IsNullOrEmpty<GClass2442>() ? null : cultistsSchemes[0]);
			this.gclass2431_0 = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(this._mainAreaData)[0];
			GClass2438 gclass;
			if (this.productionBuildAbstractClass != null && this.gclass2431_0.ProducingItems.TryGetValue(this.productionBuildAbstractClass._id, out gclass) && gclass.AvailableForFinish)
			{
				this.bool_2 = true;
			}
			else
			{
				this.bool_2 = false;
			}
			this.method_14();
		}

		// Token: 0x0600EBD3 RID: 60371 RVA: 0x00215B3B File Offset: 0x00213D3B
		public void method_10(GEventArgs3 removeInfo)
		{
			if (removeInfo.Status == CommandStatus.Succeed && this._areaStash != null)
			{
				if (HideoutAreaStashController.IsContainerOfItemIsLocalStash(removeInfo.From.Container, this._areaStash))
				{
					this.method_13();
				}
				return;
			}
		}

		// Token: 0x0600EBD4 RID: 60372 RVA: 0x00215B6D File Offset: 0x00213D6D
		public void method_11(GEventArgs2 addInfo)
		{
			if (addInfo.Status == CommandStatus.Succeed && this._areaStash != null)
			{
				if (HideoutAreaStashController.IsContainerOfItemIsLocalStash(addInfo.To.Container, this._areaStash))
				{
					this.method_13();
				}
				return;
			}
		}

		// Token: 0x0600EBD5 RID: 60373 RVA: 0x00215B9F File Offset: 0x00213D9F
		public void method_12()
		{
			this.bool_2 = false;
			this._backEndSession.FinishCultistsProduction(this.productionBuildAbstractClass._id);
		}

		// Token: 0x0600EBD6 RID: 60374 RVA: 0x005BF3DC File Offset: 0x005BD5DC
		public void method_13()
		{
			GClass2438 gclass;
			if (this.bool_2 && this.gclass2431_0.ProducingItems.TryGetValue(this.productionBuildAbstractClass._id, out gclass) && gclass.AvailableForFinish)
			{
				this.method_12();
			}
			this._donateButton.Interactable = !this._areaStash.IsEmpty;
		}

		// Token: 0x0600EBD7 RID: 60375 RVA: 0x005BF438 File Offset: 0x005BD638
		public void method_14()
		{
			if (this.productionBuildAbstractClass == null || this.gclass2431_0 == null)
			{
				Debug.LogError("No scheme!");
				this._donateButton.Interactable = false;
				return;
			}
			GClass2438 gclass;
			if (this.gclass2431_0.ProducingItems.TryGetValue(this.productionBuildAbstractClass._id, out gclass))
			{
				this._donateButton.Interactable = !gclass.AvailableForFinish;
				return;
			}
			this._donateButton.Interactable = !this._areaStash.IsEmpty;
		}

		// Token: 0x0600EBD8 RID: 60376 RVA: 0x00215BBE File Offset: 0x00213DBE
		public void method_15()
		{
			this.method_16().HandleExceptions();
		}

		// Token: 0x0600EBD9 RID: 60377 RVA: 0x005BF4BC File Offset: 0x005BD6BC
		public Task method_16()
		{
			HideoutCircleOfCultistsScreen.Struct1046 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutCircleOfCultistsScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutCircleOfCultistsScreen.Struct1046>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EBDB RID: 60379 RVA: 0x00215BD3 File Offset: 0x00213DD3
		[CompilerGenerated]
		public void method_17()
		{
			this._inventoryController.RemoveItemEvent -= this.method_10;
		}

		// Token: 0x0600EBDC RID: 60380 RVA: 0x00215BEC File Offset: 0x00213DEC
		[CompilerGenerated]
		public void method_18()
		{
			this._inventoryController.AddItemEvent -= this.method_11;
		}

		// Token: 0x0400B379 RID: 45945
		[SerializeField]
		private DefaultUIButton _donateButton;

		// Token: 0x0400B37A RID: 45946
		private ProductionBuildAbstractClass productionBuildAbstractClass;

		// Token: 0x0400B37B RID: 45947
		private GClass2431 gclass2431_0;

		// Token: 0x0400B37C RID: 45948
		private bool bool_2;

		// Token: 0x0200348E RID: 13454
		public class GClass3903 : BaseHideoutAreaTransferItemsScreen<HideoutCircleOfCultistsScreen.GClass3903, HideoutCircleOfCultistsScreen>.GClass3901
		{
			// Token: 0x170033F5 RID: 13301
			// (get) Token: 0x06014BF7 RID: 84983 RVA: 0x00259303 File Offset: 0x00257503
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.HideoutCircleOfCultists;
				}
			}

			// Token: 0x170033F6 RID: 13302
			// (get) Token: 0x06014BF8 RID: 84984 RVA: 0x00259307 File Offset: 0x00257507
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170033F7 RID: 13303
			// (get) Token: 0x06014BF9 RID: 84985 RVA: 0x0025930A File Offset: 0x0025750A
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x06014BFA RID: 84986 RVA: 0x0025930D File Offset: 0x0025750D
			public GClass3903(AreaData areaData, ISession session, InventoryController inventoryController) : base(areaData, inventoryController, session)
			{
			}
		}
	}
}
