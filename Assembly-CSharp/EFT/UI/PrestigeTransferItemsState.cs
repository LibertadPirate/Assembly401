using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E75 RID: 7797
	[Serializable]
	public class PrestigeTransferItemsState : GClass3745, GClass3455.ISelectionContext
	{
		// Token: 0x140003E8 RID: 1000
		// (add) Token: 0x0600F09A RID: 61594 RVA: 0x005D3BFC File Offset: 0x005D1DFC
		// (remove) Token: 0x0600F09B RID: 61595 RVA: 0x005D3C34 File Offset: 0x005D1E34
		public event Action<Item, bool> OnItemSelected;

		// Token: 0x0600F09C RID: 61596 RVA: 0x005D3C6C File Offset: 0x005D1E6C
		public void Init(InventoryController inventoryController, ISession session, int prestigeLevelToOpen)
		{
			this._stateCanvasGroup.blocksRaycasts = true;
			this.ItemUiContext = ItemUiContext.Instance;
			this.Session = session;
			this.SelectedItems = new HashSet<Item>();
			this.PrestigeSettings = Singleton<BackendConfigSettingsClass>.Instance.PrestigeSettings;
			PrestigeIconsDataDictionary prestigeIcons = EFTHardSettings.Instance.ChatSpecialIconSettings.PrestigeIcons;
			this._prestigeLevel.sprite = prestigeIcons[prestigeLevelToOpen].ConformationIcon;
			this.StashConfig = this.PrestigeSettings.Templates[prestigeLevelToOpen - 1].TransferConfig.StashConfig;
			this.InventoryController = inventoryController;
			StashItemClass stash = inventoryController.Inventory.Stash;
			GClass3461 gclass = new GClass3461(EItemViewType.InventoryWithoutDiscard, this);
			this._stashView.Show(stash.Grid, gclass.CreatePlayerSideChild(stash, false), this.InventoryController, this.ItemUiContext, null, false);
			this._stashPanel.Show(stash, this.InventoryController, gclass, false, this.InventoryController.Inventory.SortingTable, SimpleStashPanel.EStashSearchAvailability.StashOnly, null, ItemsPanel.EItemsTab.Gear);
			this.CompositeDisposableClass.AddDisposable<GridView>(this._stashView);
			this.method_3();
			this._transferView.OnItemSelected += this.method_2;
			this._transferView.Show(this.TransferGrid, gclass, this.InventoryController, this.ItemUiContext, null, false);
			this.CompositeDisposableClass.AddDisposable<ArenaEftItemTransferGridView>(this._transferView);
			this.CompositeDisposableClass.AddDisposable(this._fitItemsButton.OnToggle.Subscribe(new Action<bool>(this.method_0)));
		}

		// Token: 0x0600F09D RID: 61597 RVA: 0x005D3DF0 File Offset: 0x005D1FF0
		public override Task ShowState()
		{
			PrestigeTransferItemsState.Struct1105 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.prestigeTransferItemsState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeTransferItemsState.Struct1105>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F09E RID: 61598 RVA: 0x005D3E34 File Offset: 0x005D2034
		public override Task HideState()
		{
			PrestigeTransferItemsState.Struct1102 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.prestigeTransferItemsState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeTransferItemsState.Struct1102>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F09F RID: 61599 RVA: 0x005D3E78 File Offset: 0x005D2078
		public void method_0(bool active)
		{
			if (active == this._fitItemsWindow.IsVisible)
			{
				return;
			}
			if (active)
			{
				GClass3461 itemContext = new GClass3461(EItemViewType.InventoryWithoutDiscard, this);
				this._fitItemsWindow.Show(itemContext, this.InventoryController, this.ItemUiContext, new Action(this.method_8), this, this.StashConfig);
				return;
			}
			this._fitItemsWindow.Close();
		}

		// Token: 0x0600F0A0 RID: 61600 RVA: 0x005D3ED8 File Offset: 0x005D20D8
		public Task<bool> NextClickHandler()
		{
			PrestigeTransferItemsState.Struct1103 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.prestigeTransferItemsState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeTransferItemsState.Struct1103>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F0A1 RID: 61601 RVA: 0x005D3F1C File Offset: 0x005D211C
		public Task<bool> method_1()
		{
			PrestigeTransferItemsState.Struct1104 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.prestigeTransferItemsState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PrestigeTransferItemsState.Struct1104>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F0A2 RID: 61602 RVA: 0x005D3F60 File Offset: 0x005D2160
		public void method_2(Item item, GClass3393 to = null)
		{
			this.ItemUiContext.CloseAllWindows();
			GStruct154<GClass3415> gstruct = (to == null) ? this.TransferGrid.AddAnywhere(item, EErrorHandlingType.Ignore) : this.TransferGrid.Add(item, to.LocationInGrid, false);
			if (!gstruct.Failed)
			{
				this.SelectedItems.Add(item);
				Action<Item, bool> onItemSelected = this.OnItemSelected;
				if (onItemSelected != null)
				{
					onItemSelected(item, true);
				}
				gstruct.Value.RaiseEvents(this.FakeController, CommandStatus.Begin);
				gstruct.Value.RaiseEvents(this.FakeController, CommandStatus.Succeed);
				return;
			}
			GClass1540 gclass = gstruct.Error as GClass1540;
			if (gclass != null)
			{
				NotificationManagerClass.DisplaySingletonWarningNotification(gclass.GetLocalizedDescription(), ENotificationDurationType.Default);
				return;
			}
			UnityEngine.Debug.LogError(gstruct.Error);
		}

		// Token: 0x0600F0A3 RID: 61603 RVA: 0x005D4018 File Offset: 0x005D2218
		public StashItemClass method_3()
		{
			StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
			this.FakeController = new TraderControllerClass(stashItemClass, "fakeProfileId", "fakeItemControllerArenaEftTransfer", true, EOwnerType.Profile);
			string text = string.Format("({0}x{1})", this.StashConfig.Size.x, this.StashConfig.Size.y);
			this._sizeLabel.text = text;
			this.TransferGrid = new GClass3116("transferGrid", this.StashConfig.Size.x, this.StashConfig.Size.y, false, false, Array.Empty<ItemFilter>(), stashItemClass, true);
			stashItemClass.Grids = new StashGridClass[]
			{
				this.TransferGrid
			};
			return stashItemClass;
		}

		// Token: 0x0600F0A4 RID: 61604 RVA: 0x00219709 File Offset: 0x00217909
		public bool method_4(Item item)
		{
			return this.SelectedItems.Contains(item);
		}

		// Token: 0x0600F0A5 RID: 61605 RVA: 0x005D40F0 File Offset: 0x005D22F0
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			if (!this.StashConfig.Filters.Contains(context.Item.Template))
			{
				tooltip = "UI/Trader/TransferLocked";
				return false;
			}
			CompoundItem compoundItem = context.Item as CompoundItem;
			if (compoundItem != null && !compoundItem.IsEmpty)
			{
				tooltip = "UI/Prestige/NonEmptyContainerError";
				return false;
			}
			tooltip = null;
			return true;
		}

		// Token: 0x0600F0A6 RID: 61606 RVA: 0x00219717 File Offset: 0x00217917
		public bool IsSelected(Item item)
		{
			return this.method_4(item);
		}

		// Token: 0x0600F0A7 RID: 61607 RVA: 0x005D4148 File Offset: 0x005D2348
		public void ToggleSelection(GClass3455 context)
		{
			Item item = context.Item;
			if (this.method_4(item))
			{
				GStruct154<GClass3413> gstruct = this.TransferGrid.Remove(item, false);
				if (gstruct.Failed)
				{
					UnityEngine.Debug.LogError(gstruct.Error);
					return;
				}
				this.SelectedItems.Remove(item);
				Action<Item, bool> onItemSelected = this.OnItemSelected;
				if (onItemSelected != null)
				{
					onItemSelected(item, false);
				}
				GClass3393 from = this.TransferGrid.CreateItemAddress(new LocationInGrid());
				this.FakeController.RaiseRemoveEvent(new GEventArgs3(item, from, CommandStatus.Begin, this.FakeController));
				this.FakeController.RaiseRemoveEvent(new GEventArgs3(item, from, CommandStatus.Succeed, this.FakeController));
				return;
			}
			else
			{
				GStruct154<GClass3415> gstruct2 = this.TransferGrid.AddAnywhere(item, EErrorHandlingType.Ignore);
				if (!gstruct2.Failed)
				{
					this.SelectedItems.Add(item);
					Action<Item, bool> onItemSelected2 = this.OnItemSelected;
					if (onItemSelected2 != null)
					{
						onItemSelected2(item, true);
					}
					GClass3393 to = this.TransferGrid.FindLocationForItem(item);
					this.FakeController.RaiseAddEvent(new GEventArgs2(item, to, CommandStatus.Begin, this.FakeController));
					this.FakeController.RaiseAddEvent(new GEventArgs2(item, to, CommandStatus.Succeed, this.FakeController));
					return;
				}
				GClass1540 gclass = gstruct2.Error as GClass1540;
				if (gclass != null)
				{
					NotificationManagerClass.DisplaySingletonWarningNotification(gclass.GetLocalizedDescription(), ENotificationDurationType.Default);
					return;
				}
				UnityEngine.Debug.LogError(gstruct2.Error);
				return;
			}
		}

		// Token: 0x0600F0A8 RID: 61608 RVA: 0x005D4298 File Offset: 0x005D2498
		public void method_5()
		{
			PrestigeTransferItemsState.Struct1106 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.prestigeTransferItemsState_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PrestigeTransferItemsState.Struct1106>(ref @struct);
		}

		// Token: 0x0600F0A9 RID: 61609 RVA: 0x00219720 File Offset: 0x00217920
		public override void Close()
		{
			this._transferView.OnItemSelected -= this.method_2;
			base.Close();
		}

		// Token: 0x0600F0AB RID: 61611 RVA: 0x00219747 File Offset: 0x00217947
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_6()
		{
			return base.ShowState();
		}

		// Token: 0x0600F0AC RID: 61612 RVA: 0x0021974F File Offset: 0x0021794F
		[CompilerGenerated]
		[DebuggerHidden]
		public Task method_7()
		{
			return base.HideState();
		}

		// Token: 0x0600F0AD RID: 61613 RVA: 0x00219757 File Offset: 0x00217957
		[CompilerGenerated]
		public void method_8()
		{
			this._fitItemsButton.SetValueSilently(false);
		}

		// Token: 0x0400B769 RID: 46953
		public const string MESSAGE_DESCRIPTION = "TransferItemsMessage/Description";

		// Token: 0x0400B76A RID: 46954
		[SerializeField]
		public GridView _stashView;

		// Token: 0x0400B76B RID: 46955
		[SerializeField]
		public SimpleStashPanel _stashPanel;

		// Token: 0x0400B76C RID: 46956
		[SerializeField]
		public ArenaEftItemTransferGridView _transferView;

		// Token: 0x0400B76D RID: 46957
		[SerializeField]
		public Image _prestigeLevel;

		// Token: 0x0400B76E RID: 46958
		[SerializeField]
		public TMP_Text _sizeLabel;

		// Token: 0x0400B76F RID: 46959
		[SerializeField]
		public RectTransform _transferRoot;

		// Token: 0x0400B770 RID: 46960
		[SerializeField]
		public ToggleButton _fitItemsButton;

		// Token: 0x0400B771 RID: 46961
		[SerializeField]
		public PrestigeTransferTableWindow _fitItemsWindow;

		// Token: 0x0400B772 RID: 46962
		[NonSerialized]
		public HashSet<Item> SelectedItems;

		// Token: 0x0400B773 RID: 46963
		[NonSerialized]
		public ItemUiContext ItemUiContext;

		// Token: 0x0400B774 RID: 46964
		[NonSerialized]
		public GClass3116 TransferGrid;

		// Token: 0x0400B775 RID: 46965
		[NonSerialized]
		public TraderControllerClass FakeController;

		// Token: 0x0400B776 RID: 46966
		[NonSerialized]
		public InventoryController InventoryController;

		// Token: 0x0400B777 RID: 46967
		[NonSerialized]
		public ISession Session;

		// Token: 0x0400B778 RID: 46968
		[NonSerialized]
		public GClass2661.GClass2662.GClass2663 StashConfig;

		// Token: 0x0400B779 RID: 46969
		[NonSerialized]
		public GClass1791 PrestigeSettings;

		// Token: 0x02003560 RID: 13664
		[CompilerGenerated]
		[Serializable]
		public class Class2996
		{
			// Token: 0x06014E7F RID: 85631 RVA: 0x0025B05A File Offset: 0x0025925A
			public void method_0()
			{
			}

			// Token: 0x06014E80 RID: 85632 RVA: 0x00701698 File Offset: 0x006FF898
			public PrestigeObtainData method_1(KeyValuePair<Item, LocationInGrid> itemInCollection)
			{
				KeyValuePair<Item, LocationInGrid> keyValuePair = itemInCollection;
				Item item;
				LocationInGrid locationInGrid;
				keyValuePair.Deconstruct(out item, out locationInGrid);
				Item item2 = item;
				LocationInGrid locationInGrid2 = locationInGrid;
				return new PrestigeObtainData(item2.Id, locationInGrid2);
			}

			// Token: 0x040119B3 RID: 72115
			public static readonly PrestigeTransferItemsState.Class2996 class2996_0 = new PrestigeTransferItemsState.Class2996();

			// Token: 0x040119B4 RID: 72116
			public static Action action_0;

			// Token: 0x040119B5 RID: 72117
			public static Func<KeyValuePair<Item, LocationInGrid>, PrestigeObtainData> func_0;
		}
	}
}
