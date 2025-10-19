using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E8D RID: 7821
	public class SimpleStashPanel : UIInputNode, GClass3455.ISelectionContext, IDisposable
	{
		// Token: 0x0600F13A RID: 61754 RVA: 0x005D6B18 File Offset: 0x005D4D18
		public void Show(CompoundItem item, InventoryController inventoryController, ItemContextAbstractClass itemContext, bool inRaid, SortingTableItemClass sortingTable, SimpleStashPanel.EStashSearchAvailability searchAvailability, InventoryController leftSideInventoryController = null, ItemsPanel.EItemsTab tab = ItemsPanel.EItemsTab.Gear)
		{
			this.gclass3458_0 = ((itemContext as GClass3458) ?? GClass3458.CreateFromDefaultContext(itemContext));
			this.inventoryController_0 = inventoryController;
			this.compoundItem_0 = item;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.bool_0 = (this._stashScroll != null);
			this.bool_1 = inRaid;
			this.sortingTableItemClass = sortingTable;
			this.bool_2 = (this.compoundItem_0.Parent.GetOwner() is GClass3387);
			this.estashSearchAvailability_0 = searchAvailability;
			this.ShowGameObject(false);
			if (this._simplePanel != null)
			{
				this._simplePanel.Show(this.compoundItem_0, this.gclass3458_0, this.inventoryController_0, this._filterPanel, this.itemUiContext_0);
				this.UI.AddDisposable<SearchableItemView>(this._simplePanel);
			}
			StashItemClass stash = this.inventoryController_0.Inventory.Stash;
			IItemOwner owner = this.compoundItem_0.Parent.GetOwner();
			if (leftSideInventoryController != null && leftSideInventoryController != owner)
			{
				TraderControllerClass traderControllerClass = owner as TraderControllerClass;
				if (traderControllerClass != null)
				{
					this.inventoryController_1 = leftSideInventoryController;
					traderControllerClass.RefreshItemEvent += this.inventoryController_1.RaiseEvent;
				}
			}
			SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
			string correctedProfileNickname = instance.Game.Controller.GetCorrectedProfileNickname(owner.ID, owner.ContainerName);
			if (this._containerName != null)
			{
				this._containerName.text = correctedProfileNickname;
			}
			if (this._containerName != null)
			{
				this._containerNamePanel.SetActive(owner != this.inventoryController_0);
			}
			if (this._externalObtainIcon != null)
			{
				this._externalObtainIcon.SetActive(!this.bool_1);
			}
			if (this._moneyCountPanel != null && stash != null && owner == this.inventoryController_0)
			{
				this.gclass3793_0 = new GClass3793(this._moneyCountPanel, stash, this.inventoryController_0);
			}
			else if (this._moneyCountPanel != null)
			{
				this._moneyCountPanel.gameObject.SetActive(false);
			}
			SearchableItemItemClass searchableItemItemClass = this.compoundItem_0 as SearchableItemItemClass;
			if (searchableItemItemClass != null)
			{
				IPlayerSearchController playerSearchController = this.inventoryController_0.SearchController as IPlayerSearchController;
				if (playerSearchController != null && !playerSearchController.IsSearched(searchableItemItemClass))
				{
					playerSearchController.SearchContents(searchableItemItemClass);
				}
			}
			if (this._simpleGridName != null)
			{
				TMP_Text simpleGridName = this._simpleGridName;
				StashItemClass stashItemClass = this.compoundItem_0 as StashItemClass;
				simpleGridName.text = ((stashItemClass == null || stashItemClass.Id.Equals("fake", StringComparison.CurrentCultureIgnoreCase)) ? "LOOT" : "STASH").Localized(null);
			}
			if (this._pinModeButton != null)
			{
				this.UI.SubscribeEvent<bool>(this._pinModeButton.OnToggle, new Action<bool>(this.method_12));
			}
			if (this._lockModeButton != null)
			{
				this.UI.SubscribeEvent<bool>(this._lockModeButton.OnToggle, new Action<bool>(this.method_13));
			}
			if (this._priorityButton != null)
			{
				bool flag = instance.Game.Settings.PriorityWindowMode == GClass1085.EPriorityWindowMode.Auto && GClass3831.CanSelectGridWindow(this.gclass3458_0);
				this._priorityButton.gameObject.SetActive(flag);
				if (flag)
				{
					this.UI.SubscribeEvent<bool>(this._priorityButton.OnToggle, new Action<bool>(this.method_1));
					this.UI.BindState<GClass3831>(this.itemUiContext_0.CurrentPriorityGridWindowContext, new Action<GClass3831>(this.method_0));
				}
			}
			this.method_7(this.bool_2);
			this.method_5(tab);
			this.method_3(tab);
			this.method_6(tab);
		}

		// Token: 0x0600F13B RID: 61755 RVA: 0x005D6EBC File Offset: 0x005D50BC
		public void method_0(GClass3831 gridWindow)
		{
			if (this._priorityButton == null)
			{
				return;
			}
			if (!this._priorityButton.gameObject.activeInHierarchy)
			{
				return;
			}
			bool interactable = gridWindow != null;
			this._priorityButton.Interactable = interactable;
			this._priorityButton.SetValueSilently(false);
		}

		// Token: 0x0600F13C RID: 61756 RVA: 0x00219F35 File Offset: 0x00218135
		public void method_1(bool active)
		{
			this.itemUiContext_0.ResetCurrentPriorityWindow();
		}

		// Token: 0x0600F13D RID: 61757 RVA: 0x005D6F08 File Offset: 0x005D5108
		public void method_2(EItemPinLockState state)
		{
			if (state != EItemPinLockState.Free)
			{
				if (state != this.eitemPinLockState_0)
				{
					this.eitemPinLockState_0 = state;
					this.gclass3458_0.Enable(this);
					goto IL_35;
				}
			}
			this.eitemPinLockState_0 = EItemPinLockState.Free;
			this.gclass3458_0.Disable();
			IL_35:
			if (this._pinModeButton)
			{
				this._pinModeButton.SetValueSilently(this.eitemPinLockState_0 == EItemPinLockState.Pinned);
			}
			if (this._lockModeButton)
			{
				this._lockModeButton.SetValueSilently(this.eitemPinLockState_0 == EItemPinLockState.Locked);
			}
			ECursorType defaultCursor;
			switch (this.eitemPinLockState_0)
			{
			case EItemPinLockState.Free:
				defaultCursor = ECursorType.Idle;
				break;
			case EItemPinLockState.Pinned:
				defaultCursor = ECursorType.SetPin;
				break;
			case EItemPinLockState.Locked:
				defaultCursor = ECursorType.SetLock;
				break;
			default:
				throw new InvalidEnumArgumentException(this.eitemPinLockState_0.ToString(), (int)this.eitemPinLockState_0, this.eitemPinLockState_0.GetType());
			}
			GClass3746.SetDefaultCursor(defaultCursor);
		}

		// Token: 0x0600F13E RID: 61758 RVA: 0x005D6FE4 File Offset: 0x005D51E4
		public void method_3(ItemsPanel.EItemsTab tab)
		{
			bool flag = this.estashSearchAvailability_0 != SimpleStashPanel.EStashSearchAvailability.Unavailable && this._searchTab != null && tab == ItemsPanel.EItemsTab.Gear && this.bool_2 && (this.gclass3458_0.ViewType == EItemViewType.Inventory || this.gclass3458_0.ViewType == EItemViewType.TradingPlayer || this.gclass3458_0.ViewType == EItemViewType.TransferPlayer || this.gclass3458_0.ViewType == EItemViewType.ScavInventory);
			if (this._searchTab != null)
			{
				this._searchTab.gameObject.SetActive(flag);
			}
			if (this._header != null)
			{
				this._header.SetActive(!flag);
			}
			if (!flag)
			{
				return;
			}
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.SubscribeEvent<bool>(this._searchTab.OnStateChange, new Action<bool>(this.method_4));
			this._searchTab.Show(ToggleEFT.EToggleState.Off);
		}

		// Token: 0x0600F13F RID: 61759 RVA: 0x005D70D4 File Offset: 0x005D52D4
		public void method_4(bool active)
		{
			SimpleStashPanel.Class3010 @class = new SimpleStashPanel.Class3010();
			@class.simpleStashPanel_0 = this;
			this.compositeDisposableClass.Dispose();
			if (!active)
			{
				return;
			}
			InventoryController inventoryController = this.inventoryController_1 ?? this.inventoryController_0;
			InventoryEquipment equipment = (this.estashSearchAvailability_0 == SimpleStashPanel.EStashSearchAvailability.All) ? inventoryController.Inventory.Equipment : null;
			@class.searchWindowContext = this.itemUiContext_0.ShowStashSearchWindow(this.gclass3458_0.CreateChild(this.compoundItem_0), equipment);
			@class.searchWindowContext.OnClose += @class.method_1;
			this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
			this.compositeDisposableClass.AddDisposable<GClass3829>(@class.searchWindowContext);
		}

		// Token: 0x0600F140 RID: 61760 RVA: 0x00219F42 File Offset: 0x00218142
		public void method_5(ItemsPanel.EItemsTab tab)
		{
			if (tab == ItemsPanel.EItemsTab.Gear && this.inventoryController_0.IsAllowedToSort(this.compoundItem_0) && this._gridSortPanel != null)
			{
				this._gridSortPanel.Show(this.inventoryController_0, this.compoundItem_0);
			}
		}

		// Token: 0x0600F141 RID: 61761 RVA: 0x005D718C File Offset: 0x005D538C
		public void method_6(ItemsPanel.EItemsTab tab)
		{
			bool flag = this.sortingTableItemClass != null && this._sortingTableTab != null && this.bool_2 && tab == ItemsPanel.EItemsTab.Gear;
			if (this._sortingTableTab != null)
			{
				this._sortingTableTab.gameObject.SetActive(flag);
			}
			if (!flag)
			{
				return;
			}
			this.inventoryController_0.OnProfileUpdate += this.method_15;
			this.UI.AddDisposable(new Action(this.method_14));
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass_1);
			this.UI.SubscribeEvent<bool>(this._sortingTableTab.OnStateChange, new Action<bool>(this.method_8));
			this._sortingTableTab.Show(ToggleEFT.EToggleState.Off);
			if (this.sortingTableItemClass.IsActive)
			{
				this.method_9();
			}
		}

		// Token: 0x0600F142 RID: 61762 RVA: 0x005D7264 File Offset: 0x005D5464
		public void method_7(bool active)
		{
			foreach (GameObject gameObject in this._lobbyOnlyElements)
			{
				gameObject.SetActive(active);
			}
		}

		// Token: 0x0600F143 RID: 61763 RVA: 0x00219F82 File Offset: 0x00218182
		public void method_8(bool isVisible)
		{
			if (isVisible)
			{
				this.method_9();
				return;
			}
			this.method_11();
		}

		// Token: 0x0600F144 RID: 61764 RVA: 0x005D72B8 File Offset: 0x005D54B8
		public void method_9()
		{
			SimpleStashPanel.Class3011 @class = new SimpleStashPanel.Class3011();
			@class.simpleStashPanel_0 = this;
			if (this._gridSortPanel != null)
			{
				this._gridSortPanel.SetUnlockStatus(false);
			}
			this._sortingTableTab.Show(ToggleEFT.EToggleState.On);
			@class.sortingTableContext = this.itemUiContext_0.ShowSortingTable(this.gclass3458_0.CreateChild(this.sortingTableItemClass), this.sortingTableItemClass);
			@class.sortingTableContext.OnClose += this.method_10;
			this.gclass3832_0 = @class.sortingTableContext;
			this.compositeDisposableClass_1.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600F145 RID: 61765 RVA: 0x00219F94 File Offset: 0x00218194
		public void method_10()
		{
			this.compositeDisposableClass_1.Dispose();
			this._sortingTableTab.Show(ToggleEFT.EToggleState.Off);
			if (this._gridSortPanel != null)
			{
				this._gridSortPanel.SetUnlockStatus(true);
			}
		}

		// Token: 0x0600F146 RID: 61766 RVA: 0x00219FC7 File Offset: 0x002181C7
		public void method_11()
		{
			SortingTableWindow.GClass3832 gclass = this.gclass3832_0;
			if (gclass == null)
			{
				return;
			}
			gclass.TryClose().HandleExceptions();
		}

		// Token: 0x0600F147 RID: 61767 RVA: 0x005D735C File Offset: 0x005D555C
		[UsedImplicitly]
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			if (Input.GetKeyDown(KeyCode.PageUp))
			{
				this._stashScroll.normalizedPosition = Vector2.up;
			}
			if (Input.GetKeyDown(KeyCode.PageDown))
			{
				this._stashScroll.normalizedPosition = Vector2.zero;
			}
		}

		// Token: 0x0600F148 RID: 61768 RVA: 0x005D73AC File Offset: 0x005D55AC
		public override void Close()
		{
			SortingTableWindow.GClass3832 gclass = this.gclass3832_0;
			if (gclass != null)
			{
				gclass.CloseForced();
			}
			if (this._moneyCountPanel != null)
			{
				this._moneyCountPanel.gameObject.SetActive(false);
			}
			if (this.gclass3793_0 != null)
			{
				this.gclass3793_0.Dispose();
				this.gclass3793_0 = null;
			}
			if (this.inventoryController_1 != null)
			{
				TraderControllerClass traderControllerClass = this.compoundItem_0.Owner as TraderControllerClass;
				if (traderControllerClass != null)
				{
					traderControllerClass.RefreshItemEvent -= this.inventoryController_1.RaiseEvent;
				}
				this.inventoryController_1 = null;
			}
			base.Close();
			if (this.gclass3458_0 != null)
			{
				this.method_2(EItemPinLockState.Free);
				this.gclass3458_0.Dispose();
				this.gclass3458_0 = null;
			}
		}

		// Token: 0x140003EB RID: 1003
		// (add) Token: 0x0600F149 RID: 61769 RVA: 0x005D7468 File Offset: 0x005D5668
		// (remove) Token: 0x0600F14A RID: 61770 RVA: 0x005D74A0 File Offset: 0x005D56A0
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F14B RID: 61771 RVA: 0x005D74D8 File Offset: 0x005D56D8
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			Item item = context.Item;
			tooltip = null;
			return InteractionsHandlerClass.IsPinLockStateAllowed(this.eitemPinLockState_0, item.Parent, this.inventoryController_0) || InteractionsHandlerClass.IsPinLockStateAllowed(EItemPinLockState.Free, item.Parent, this.inventoryController_0);
		}

		// Token: 0x0600F14C RID: 61772 RVA: 0x00219FDE File Offset: 0x002181DE
		public bool IsSelected(Item item)
		{
			return false;
		}

		// Token: 0x0600F14D RID: 61773 RVA: 0x005D751C File Offset: 0x005D571C
		public void ToggleSelection(GClass3455 context)
		{
			Item item = context.Item;
			EItemPinLockState eitemPinLockState = this.eitemPinLockState_0;
			EItemInfoButton interaction;
			if (eitemPinLockState != EItemPinLockState.Pinned)
			{
				if (eitemPinLockState != EItemPinLockState.Locked)
				{
					throw new ArgumentOutOfRangeException(this.eitemPinLockState_0.ToString());
				}
				interaction = ((item.PinLockState != EItemPinLockState.Locked) ? EItemInfoButton.SetLock : EItemInfoButton.SetUnLock);
			}
			else
			{
				interaction = ((item.PinLockState != EItemPinLockState.Pinned) ? EItemInfoButton.SetPin : EItemInfoButton.SetUnPin);
			}
			this.itemUiContext_0.GetItemContextInteractions(context, null).ExecuteInteraction(interaction);
		}

		// Token: 0x0600F14E RID: 61774 RVA: 0x005D758C File Offset: 0x005D578C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this.bool_2)
			{
				if (command.IsCommand(ECommand.TogglePinMode))
				{
					this.method_2(EItemPinLockState.Pinned);
					return InputNode.ETranslateResult.Block;
				}
				if (command.IsCommand(ECommand.ToggleLockMode))
				{
					this.method_2(EItemPinLockState.Locked);
					return InputNode.ETranslateResult.Block;
				}
				if (command.IsCommand(ECommand.ExitPinLockMode))
				{
					this.method_2(EItemPinLockState.Free);
					return InputNode.ETranslateResult.Block;
				}
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600F14F RID: 61775 RVA: 0x005D75E4 File Offset: 0x005D57E4
		public Task<bool> TryClose()
		{
			SimpleStashPanel.Struct1112 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.simpleStashPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SimpleStashPanel.Struct1112>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F150 RID: 61776 RVA: 0x00219FE1 File Offset: 0x002181E1
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F151 RID: 61777 RVA: 0x00219FE3 File Offset: 0x002181E3
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600F152 RID: 61778 RVA: 0x00219FE6 File Offset: 0x002181E6
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x0600F154 RID: 61780 RVA: 0x0021A00C File Offset: 0x0021820C
		[CompilerGenerated]
		public void method_12(bool value)
		{
			this.method_2(value ? EItemPinLockState.Pinned : EItemPinLockState.Free);
		}

		// Token: 0x0600F155 RID: 61781 RVA: 0x0021A01B File Offset: 0x0021821B
		[CompilerGenerated]
		public void method_13(bool value)
		{
			this.method_2(value ? EItemPinLockState.Locked : EItemPinLockState.Free);
		}

		// Token: 0x0600F156 RID: 61782 RVA: 0x0021A02A File Offset: 0x0021822A
		[CompilerGenerated]
		public void method_14()
		{
			this.inventoryController_0.OnProfileUpdate -= this.method_15;
		}

		// Token: 0x0600F157 RID: 61783 RVA: 0x0021A043 File Offset: 0x00218243
		[CompilerGenerated]
		public void method_15()
		{
			if (this.sortingTableItemClass.IsActive)
			{
				this.method_9();
			}
		}

		// Token: 0x0400B7F2 RID: 47090
		[SerializeField]
		private GameObject _header;

		// Token: 0x0400B7F3 RID: 47091
		[SerializeField]
		private SearchableItemView _simplePanel;

		// Token: 0x0400B7F4 RID: 47092
		[SerializeField]
		private TextMeshProUGUI _simpleGridName;

		// Token: 0x0400B7F5 RID: 47093
		[SerializeField]
		private FilterPanel _filterPanel;

		// Token: 0x0400B7F6 RID: 47094
		[SerializeField]
		private DisplayMoneyPanel _moneyCountPanel;

		// Token: 0x0400B7F7 RID: 47095
		[SerializeField]
		private GameObject _containerNamePanel;

		// Token: 0x0400B7F8 RID: 47096
		[SerializeField]
		private TextMeshProUGUI _containerName;

		// Token: 0x0400B7F9 RID: 47097
		[SerializeField]
		private List<GameObject> _lobbyOnlyElements;

		// Token: 0x0400B7FA RID: 47098
		[SerializeField]
		private GridSortPanel _gridSortPanel;

		// Token: 0x0400B7FB RID: 47099
		[SerializeField]
		private ToggleEFT _sortingTableTab;

		// Token: 0x0400B7FC RID: 47100
		[SerializeField]
		private ToggleEFT _searchTab;

		// Token: 0x0400B7FD RID: 47101
		[SerializeField]
		private ScrollRect _stashScroll;

		// Token: 0x0400B7FE RID: 47102
		[SerializeField]
		private GameObject _externalObtainIcon;

		// Token: 0x0400B7FF RID: 47103
		[SerializeField]
		private ToggleButton _pinModeButton;

		// Token: 0x0400B800 RID: 47104
		[SerializeField]
		private ToggleButton _lockModeButton;

		// Token: 0x0400B801 RID: 47105
		[SerializeField]
		private ToggleButton _priorityButton;

		// Token: 0x0400B802 RID: 47106
		private GClass3793 gclass3793_0;

		// Token: 0x0400B803 RID: 47107
		private InventoryController inventoryController_0;

		// Token: 0x0400B804 RID: 47108
		private CompoundItem compoundItem_0;

		// Token: 0x0400B805 RID: 47109
		private GClass3458 gclass3458_0;

		// Token: 0x0400B806 RID: 47110
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B807 RID: 47111
		private InventoryController inventoryController_1;

		// Token: 0x0400B808 RID: 47112
		private bool bool_0;

		// Token: 0x0400B809 RID: 47113
		private bool bool_1;

		// Token: 0x0400B80A RID: 47114
		private bool bool_2;

		// Token: 0x0400B80B RID: 47115
		private SortingTableItemClass sortingTableItemClass;

		// Token: 0x0400B80C RID: 47116
		private SimpleStashPanel.EStashSearchAvailability estashSearchAvailability_0;

		// Token: 0x0400B80D RID: 47117
		private EItemPinLockState eitemPinLockState_0;

		// Token: 0x0400B80E RID: 47118
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400B80F RID: 47119
		private readonly CompositeDisposableClass compositeDisposableClass_1 = new CompositeDisposableClass();

		// Token: 0x0400B810 RID: 47120
		private SortingTableWindow.GClass3832 gclass3832_0;

		// Token: 0x0400B811 RID: 47121
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x02003581 RID: 13697
		public enum EStashSearchAvailability
		{
			// Token: 0x04011A1D RID: 72221
			Unavailable,
			// Token: 0x04011A1E RID: 72222
			StashOnly,
			// Token: 0x04011A1F RID: 72223
			All
		}

		// Token: 0x02003582 RID: 13698
		[CompilerGenerated]
		public class Class3010
		{
			// Token: 0x06014EE3 RID: 85731 RVA: 0x0025B3B7 File Offset: 0x002595B7
			public void method_0()
			{
				this.searchWindowContext.OnClose -= this.method_1;
			}

			// Token: 0x06014EE4 RID: 85732 RVA: 0x0025B3D0 File Offset: 0x002595D0
			public void method_1()
			{
				this.simpleStashPanel_0._searchTab.Show(ToggleEFT.EToggleState.Off);
			}

			// Token: 0x04011A20 RID: 72224
			public GClass3829 searchWindowContext;

			// Token: 0x04011A21 RID: 72225
			public SimpleStashPanel simpleStashPanel_0;
		}

		// Token: 0x02003583 RID: 13699
		[CompilerGenerated]
		public class Class3011
		{
			// Token: 0x06014EE6 RID: 85734 RVA: 0x0025B3EB File Offset: 0x002595EB
			public void method_0()
			{
				this.sortingTableContext.OnClose -= this.simpleStashPanel_0.method_10;
			}

			// Token: 0x04011A22 RID: 72226
			public SortingTableWindow.GClass3832 sortingTableContext;

			// Token: 0x04011A23 RID: 72227
			public SimpleStashPanel simpleStashPanel_0;
		}
	}
}
