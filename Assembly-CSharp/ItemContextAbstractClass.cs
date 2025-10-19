using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001AE1 RID: 6881
public abstract class ItemContextAbstractClass : IDisposable
{
	// Token: 0x170023BC RID: 9148
	// (get) Token: 0x0600D190 RID: 53648 RVA: 0x0020238E File Offset: 0x0020058E
	public virtual IEnumerable<EItemViewComponent> ViewComponents
	{
		get
		{
			return ItemContextAbstractClass.EitemViewComponent_0;
		}
	}

	// Token: 0x170023BD RID: 9149
	// (get) Token: 0x0600D191 RID: 53649 RVA: 0x00202395 File Offset: 0x00200595
	// (set) Token: 0x0600D192 RID: 53650 RVA: 0x0020239D File Offset: 0x0020059D
	public virtual GClass1540 Error { get; set; }

	// Token: 0x1400037D RID: 893
	// (add) Token: 0x0600D193 RID: 53651 RVA: 0x0056AAAC File Offset: 0x00568CAC
	// (remove) Token: 0x0600D194 RID: 53652 RVA: 0x0056AAE4 File Offset: 0x00568CE4
	public event Action OnUpdate
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400037E RID: 894
	// (add) Token: 0x0600D195 RID: 53653 RVA: 0x0056AB1C File Offset: 0x00568D1C
	// (remove) Token: 0x0600D196 RID: 53654 RVA: 0x0056AB54 File Offset: 0x00568D54
	public event Action OnCloseDependentWindow
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400037F RID: 895
	// (add) Token: 0x0600D197 RID: 53655 RVA: 0x0056AB8C File Offset: 0x00568D8C
	// (remove) Token: 0x0600D198 RID: 53656 RVA: 0x0056ABC4 File Offset: 0x00568DC4
	public event Action<bool> OnDragStateChange
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000380 RID: 896
	// (add) Token: 0x0600D199 RID: 53657 RVA: 0x0056ABFC File Offset: 0x00568DFC
	// (remove) Token: 0x0600D19A RID: 53658 RVA: 0x0056AC34 File Offset: 0x00568E34
	public event Action<InventoryError> OnInventoryError
	{
		[CompilerGenerated]
		add
		{
			Action<InventoryError> action = this.action_3;
			Action<InventoryError> action2;
			do
			{
				action2 = action;
				Action<InventoryError> value2 = (Action<InventoryError>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<InventoryError>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<InventoryError> action = this.action_3;
			Action<InventoryError> action2;
			do
			{
				action2 = action;
				Action<InventoryError> value2 = (Action<InventoryError>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<InventoryError>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000381 RID: 897
	// (add) Token: 0x0600D19B RID: 53659 RVA: 0x0056AC6C File Offset: 0x00568E6C
	// (remove) Token: 0x0600D19C RID: 53660 RVA: 0x0056ACA4 File Offset: 0x00568EA4
	public event Action<ItemContextClass> OnCheckAccept
	{
		[CompilerGenerated]
		add
		{
			Action<ItemContextClass> action = this.action_4;
			Action<ItemContextClass> action2;
			do
			{
				action2 = action;
				Action<ItemContextClass> value2 = (Action<ItemContextClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ItemContextClass>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ItemContextClass> action = this.action_4;
			Action<ItemContextClass> action2;
			do
			{
				action2 = action;
				Action<ItemContextClass> value2 = (Action<ItemContextClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ItemContextClass>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000382 RID: 898
	// (add) Token: 0x0600D19D RID: 53661 RVA: 0x0056ACDC File Offset: 0x00568EDC
	// (remove) Token: 0x0600D19E RID: 53662 RVA: 0x0056AD14 File Offset: 0x00568F14
	public event Action OnDisposed
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170023BE RID: 9150
	// (get) Token: 0x0600D19F RID: 53663 RVA: 0x002023A6 File Offset: 0x002005A6
	// (set) Token: 0x0600D1A0 RID: 53664 RVA: 0x0056AD4C File Offset: 0x00568F4C
	[CanBeNull]
	public ItemContextAbstractClass ItemContextAbstractClass
	{
		get
		{
			return this.ItemContextAbstractClass_1;
		}
		set
		{
			this.method_1();
			if (value == null)
			{
				return;
			}
			this.ItemContextAbstractClass_1 = value;
			this.ItemContextAbstractClass_1.OnDisposed += this.SwitchToParentsSource;
			this.ItemContextAbstractClass_1.OnCloseDependentWindow += this.CloseDependentWindows;
			this.ItemContextAbstractClass_1.OnInventoryError += this.InventoryErrorHandler;
		}
	}

	// Token: 0x170023BF RID: 9151
	// (get) Token: 0x0600D1A1 RID: 53665 RVA: 0x002023AE File Offset: 0x002005AE
	public ItemContextAbstractClass ItemContextAbstractClass_1
	{
		get
		{
			ItemContextAbstractClass gclass3449_ = this.ItemContextAbstractClass;
			ItemContextAbstractClass result;
			if (gclass3449_ != null)
			{
				if ((result = gclass3449_.ItemContextAbstractClass_1) != null)
				{
					return result;
				}
			}
			result = this;
			return result;
		}
	}

	// Token: 0x170023C0 RID: 9152
	// (get) Token: 0x0600D1A2 RID: 53666 RVA: 0x0056ADB4 File Offset: 0x00568FB4
	public virtual ItemRotation? RotationLock
	{
		get
		{
			return null;
		}
	}

	// Token: 0x170023C1 RID: 9153
	// (get) Token: 0x0600D1A3 RID: 53667 RVA: 0x002023C7 File Offset: 0x002005C7
	public virtual bool ModificationAvailable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170023C2 RID: 9154
	// (get) Token: 0x0600D1A4 RID: 53668 RVA: 0x0056ADCC File Offset: 0x00568FCC
	public virtual bool DragAvailable
	{
		get
		{
			EItemViewType viewType = this.ViewType;
			switch (viewType)
			{
			case EItemViewType.Inventory:
			case EItemViewType.ScavInventory:
			case EItemViewType.TradingPlayer:
			case EItemViewType.TransferPlayer:
			case EItemViewType.NewOffer:
			case EItemViewType.Insurance:
				return true;
			case EItemViewType.TradingTrader:
			case EItemViewType.TradingSell:
			case EItemViewType.Ragfair:
			case EItemViewType.WeaponModdingSimple:
				break;
			case EItemViewType.TransferTrader:
				return !this.Item.QuestItem;
			default:
				if (viewType == EItemViewType.HideoutAreaStash)
				{
					return true;
				}
				if (viewType - EItemViewType.InventoryWithoutDiscard <= 1)
				{
					return true;
				}
				break;
			}
			return false;
		}
	}

	// Token: 0x170023C3 RID: 9155
	// (get) Token: 0x0600D1A5 RID: 53669 RVA: 0x0056AE34 File Offset: 0x00569034
	public virtual bool SplitAvailable
	{
		get
		{
			EItemViewType viewType = this.ViewType;
			if (viewType <= EItemViewType.TradingPlayer)
			{
				if (viewType == EItemViewType.Inventory || viewType == EItemViewType.TradingPlayer)
				{
					return true;
				}
			}
			else if (viewType == EItemViewType.TransferPlayer || viewType == EItemViewType.Insurance || viewType - EItemViewType.InventoryWithoutDiscard <= 1)
			{
				return true;
			}
			return false;
		}
	}

	// Token: 0x170023C4 RID: 9156
	// (get) Token: 0x0600D1A6 RID: 53670 RVA: 0x0056AE6C File Offset: 0x0056906C
	public virtual bool MergeAvailable
	{
		get
		{
			if (this.SplitAvailable)
			{
				return true;
			}
			EItemViewType viewType = this.ViewType;
			return viewType == EItemViewType.ScavInventory || viewType - EItemViewType.WeaponModdingSimple <= 1;
		}
	}

	// Token: 0x170023C5 RID: 9157
	// (set) Token: 0x0600D1A7 RID: 53671 RVA: 0x002023CA File Offset: 0x002005CA
	public InventoryError InventoryError
	{
		set
		{
			if (this.ItemContextAbstractClass != null)
			{
				this.ItemContextAbstractClass.InventoryError = value;
				return;
			}
			this.InventoryErrorHandler(value);
		}
	}

	// Token: 0x0600D1A8 RID: 53672
	public abstract ItemContextAbstractClass CreateChild(Item item);

	// Token: 0x170023C6 RID: 9158
	// (get) Token: 0x0600D1A9 RID: 53673 RVA: 0x0056AE98 File Offset: 0x00569098
	public virtual bool IsPreviewHighlightAvailable
	{
		get
		{
			EItemViewType viewType = this.ViewType;
			if (viewType != EItemViewType.Handbook)
			{
				if (viewType != EItemViewType.Quest)
				{
					EHighlightScope value = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.HighlightScope.Value;
					if (value != EHighlightScope.Merge)
					{
						return value != EHighlightScope.None;
					}
					return this.Item == null || this.Item.MergesWithChildren || this.Item.StackMaxSize > 1;
				}
			}
			return false;
		}
	}

	// Token: 0x0600D1AA RID: 53674 RVA: 0x002023E8 File Offset: 0x002005E8
	public ItemContextAbstractClass(Item item, EItemViewType viewType, ItemContextAbstractClass sourceContext = null)
	{
		this.Item = item;
		this.ViewType = viewType;
		this.ItemContextAbstractClass = sourceContext;
		this.method_0();
	}

	// Token: 0x0600D1AB RID: 53675 RVA: 0x00202412 File Offset: 0x00200612
	public virtual ItemInfoInteractionsAbstractClass<EItemInfoButton> GetItemContextInteractions(Action closeAction)
	{
		return null;
	}

	// Token: 0x0600D1AC RID: 53676 RVA: 0x0056AF04 File Offset: 0x00569104
	public void method_0()
	{
		EItemViewType viewType = this.ViewType;
		if (viewType <= EItemViewType.HideoutAreaStash)
		{
			switch (viewType)
			{
			case EItemViewType.Inventory:
				goto IL_7B;
			case EItemViewType.ScavInventory:
				goto IL_6A;
			case EItemViewType.TradingPlayer:
			case EItemViewType.TradingSell:
				break;
			case EItemViewType.TradingTrader:
			case EItemViewType.Ragfair:
			case EItemViewType.WeaponModdingSimple:
			case EItemViewType.NewOffer:
				goto IL_73;
			case EItemViewType.TransferPlayer:
			case EItemViewType.TransferTrader:
				this.EtargetContainer_0 = ETargetContainer.All;
				return;
			case EItemViewType.Insurance:
				this.EtargetContainer_0 = ETargetContainer.Equipment;
				return;
			default:
				if (viewType != EItemViewType.HideoutAreaStash)
				{
					goto IL_73;
				}
				break;
			}
			this.EtargetContainer_0 = ETargetContainer.Stash;
			return;
		}
		if (viewType == EItemViewType.InventoryWithoutDiscard)
		{
			goto IL_7B;
		}
		if (viewType != EItemViewType.InventoryDuringMatching)
		{
			goto IL_73;
		}
		IL_6A:
		this.EtargetContainer_0 = (ETargetContainer.Stash | ETargetContainer.SortingTable);
		return;
		IL_73:
		this.EtargetContainer_0 = ETargetContainer.None;
		return;
		IL_7B:
		this.EtargetContainer_0 = ETargetContainer.All;
	}

	// Token: 0x0600D1AD RID: 53677 RVA: 0x00202415 File Offset: 0x00200615
	public virtual bool IsDropAvailable(ItemContextClass itemContext)
	{
		return this.DragAvailable;
	}

	// Token: 0x0600D1AE RID: 53678 RVA: 0x0020241D File Offset: 0x0020061D
	public virtual bool CanQuickMoveTo(ETargetContainer targetContainer)
	{
		return this.EtargetContainer_0.HasFlagNoBox(targetContainer);
	}

	// Token: 0x0600D1AF RID: 53679 RVA: 0x0056AF94 File Offset: 0x00569194
	public bool IsOperationAllowed(IRaiseEvents operation)
	{
		if (operation is GClass3425 || operation is GInterface430)
		{
			return this.MergeAvailable && this.SplitAvailable;
		}
		if (!(operation is GClass3417))
		{
			return !(operation is GClass3421) || this.SplitAvailable;
		}
		return this.MergeAvailable;
	}

	// Token: 0x0600D1B0 RID: 53680 RVA: 0x0020242B File Offset: 0x0020062B
	public bool HasViewComponent(EItemViewComponent viewComponent)
	{
		return this.ViewComponents.Contains(viewComponent);
	}

	// Token: 0x0600D1B1 RID: 53681 RVA: 0x00202439 File Offset: 0x00200639
	public virtual void DragStarted()
	{
		Action<bool> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(true);
	}

	// Token: 0x0600D1B2 RID: 53682 RVA: 0x0020244C File Offset: 0x0020064C
	public virtual void DragCancelled()
	{
		Action<bool> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(false);
	}

	// Token: 0x0600D1B3 RID: 53683 RVA: 0x0056AFE4 File Offset: 0x005691E4
	public virtual void CheckAccept(ItemContextClass itemContext)
	{
		try
		{
			Action<ItemContextClass> action = this.action_4;
			if (action != null)
			{
				action(itemContext);
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	// Token: 0x0600D1B4 RID: 53684 RVA: 0x0020245F File Offset: 0x0020065F
	public virtual void UpdateView()
	{
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		ItemContextAbstractClass gclass3449_ = this.ItemContextAbstractClass;
		if (gclass3449_ == null)
		{
			return;
		}
		gclass3449_.UpdateView();
	}

	// Token: 0x0600D1B5 RID: 53685 RVA: 0x00202482 File Offset: 0x00200682
	public virtual void CloseDependentWindows()
	{
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600D1B6 RID: 53686 RVA: 0x00202494 File Offset: 0x00200694
	public virtual void InventoryErrorHandler(InventoryError error)
	{
		Action<InventoryError> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(error);
	}

	// Token: 0x0600D1B7 RID: 53687 RVA: 0x002024A7 File Offset: 0x002006A7
	public virtual void SwitchToParentsSource()
	{
		ItemContextAbstractClass gclass3449_ = this.ItemContextAbstractClass;
		this.ItemContextAbstractClass = ((gclass3449_ != null) ? gclass3449_.ItemContextAbstractClass : null);
	}

	// Token: 0x0600D1B8 RID: 53688 RVA: 0x0056B01C File Offset: 0x0056921C
	public void method_1()
	{
		if (this.ItemContextAbstractClass == null)
		{
			return;
		}
		this.ItemContextAbstractClass.OnDisposed -= this.SwitchToParentsSource;
		this.ItemContextAbstractClass.OnCloseDependentWindow -= this.CloseDependentWindows;
		this.ItemContextAbstractClass.OnInventoryError -= this.InventoryErrorHandler;
	}

	// Token: 0x0600D1B9 RID: 53689 RVA: 0x0056B07C File Offset: 0x0056927C
	public override string ToString()
	{
		string name = this.Item.Template.Name;
		GInterface496 instance = Singleton<GInterface496>.Instance;
		Enum @enum = (instance != null) ? instance.CurrentScreenType : null;
		return string.Format("Context:\"{0} {1} {2}\",\r\n CurrentScreen: {3},\r\n RootItem: {4}", new object[]
		{
			base.GetType(),
			this.ViewType,
			name,
			@enum,
			this.ItemContextAbstractClass_1.Item
		});
	}

	// Token: 0x0600D1BA RID: 53690 RVA: 0x002024C1 File Offset: 0x002006C1
	public virtual void Dispose()
	{
		Action action = this.action_5;
		if (action != null)
		{
			action();
		}
		this.method_1();
	}

	// Token: 0x0400A28C RID: 41612
	public readonly Item Item;

	// Token: 0x0400A28D RID: 41613
	public readonly EItemViewType ViewType;

	// Token: 0x0400A28E RID: 41614
	public bool Searched;

	// Token: 0x0400A28F RID: 41615
	[NonSerialized]
	public static EItemViewComponent[] EitemViewComponent_0 = new EItemViewComponent[]
	{
		EItemViewComponent.WeaponSkill,
		EItemViewComponent.ResourceInfo,
		EItemViewComponent.QuestItem,
		EItemViewComponent.TogglableComponent
	};

	// Token: 0x0400A290 RID: 41616
	[CompilerGenerated]
	[NonSerialized]
	public GClass1540 Gclass1540_0;

	// Token: 0x0400A291 RID: 41617
	[NonSerialized]
	public ETargetContainer EtargetContainer_0 = ETargetContainer.None;

	// Token: 0x0400A292 RID: 41618
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400A293 RID: 41619
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x0400A294 RID: 41620
	[CompilerGenerated]
	private Action<bool> action_2;

	// Token: 0x0400A295 RID: 41621
	[CompilerGenerated]
	private Action<InventoryError> action_3;

	// Token: 0x0400A296 RID: 41622
	[CompilerGenerated]
	private Action<ItemContextClass> action_4;

	// Token: 0x0400A297 RID: 41623
	[CompilerGenerated]
	private Action action_5;

	// Token: 0x0400A298 RID: 41624
	[CanBeNull]
	[NonSerialized]
	public ItemContextAbstractClass ItemContextAbstractClass_1;
}
