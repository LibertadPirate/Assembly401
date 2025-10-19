using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;
using UnityEngine;

// Token: 0x02001E10 RID: 7696
public abstract class ContextInteractionsAbstractClass : ItemInfoInteractionsAbstractClass<EItemInfoButton>
{
	// Token: 0x140003D5 RID: 981
	// (add) Token: 0x0600EC1B RID: 60443 RVA: 0x005C0B08 File Offset: 0x005BED08
	// (remove) Token: 0x0600EC1C RID: 60444 RVA: 0x005C0B3C File Offset: 0x005BED3C
	public static event Action<string> OnRedrawByItemRequired
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = ContextInteractionsAbstractClass.action_4;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref ContextInteractionsAbstractClass.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = ContextInteractionsAbstractClass.action_4;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref ContextInteractionsAbstractClass.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003D6 RID: 982
	// (add) Token: 0x0600EC1D RID: 60445 RVA: 0x005C0B70 File Offset: 0x005BED70
	// (remove) Token: 0x0600EC1E RID: 60446 RVA: 0x005C0BA4 File Offset: 0x005BEDA4
	public static event Action<string> OnCloseByItemRequired
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = ContextInteractionsAbstractClass.action_5;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref ContextInteractionsAbstractClass.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = ContextInteractionsAbstractClass.action_5;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref ContextInteractionsAbstractClass.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700284E RID: 10318
	// (get) Token: 0x0600EC1F RID: 60447
	public abstract IEnumerable<EItemInfoButton> AvailableInteractions { get; }

	// Token: 0x1700284F RID: 10319
	// (get) Token: 0x0600EC20 RID: 60448 RVA: 0x00215FBE File Offset: 0x002141BE
	public override IEnumerable<EItemInfoButton> AllInteractions
	{
		get
		{
			return this.AvailableInteractions;
		}
	}

	// Token: 0x17002850 RID: 10320
	// (get) Token: 0x0600EC21 RID: 60449 RVA: 0x00215FC6 File Offset: 0x002141C6
	public override bool HasInteractions
	{
		get
		{
			return this.AllInteractions.Any<EItemInfoButton>() || base.DynamicInteractions.Any<DynamicInteractionClass>();
		}
	}

	// Token: 0x0600EC22 RID: 60450 RVA: 0x005C0BD8 File Offset: 0x005BEDD8
	public ContextInteractionsAbstractClass(ItemContextAbstractClass itemContext, ItemUiContext itemUiContext, Action closeAction) : base(itemUiContext)
	{
		this.ItemContextAbstractClass = itemContext;
		this.Item_0 = itemContext.Item;
		this.ItemUiContext_1 = itemUiContext;
		this.Action_6 = closeAction;
		this.ContextInteractionSwitcherClass = this.ItemUiContext_1.ContextInteractionsSwitcher.Init(this.ItemContextAbstractClass, this.ExaminationRequired);
	}

	// Token: 0x0600EC23 RID: 60451 RVA: 0x005C0C30 File Offset: 0x005BEE30
	public override void ExecuteInteractionInternal(EItemInfoButton interaction)
	{
		switch (interaction)
		{
		case EItemInfoButton.Inspect:
			this.method_12();
			return;
		case EItemInfoButton.Repair:
			this.method_21();
			return;
		case EItemInfoButton.Unload:
			this.method_37().HandleExceptions();
			return;
		case EItemInfoButton.Equip:
			this.method_38().HandleExceptions();
			return;
		case EItemInfoButton.Unequip:
			this.method_23().HandleExceptions();
			return;
		case EItemInfoButton.Modding:
			this.method_28();
			return;
		case EItemInfoButton.EditBuild:
			this.method_22();
			return;
		case EItemInfoButton.ApplyMagPreset:
		case EItemInfoButton.LoadAmmo:
		case EItemInfoButton.AddToWishlist:
			return;
		case EItemInfoButton.Use:
			this.method_18();
			return;
		case EItemInfoButton.UseAll:
			this.method_19();
			return;
		case EItemInfoButton.HealAll:
			this.method_20();
			return;
		case EItemInfoButton.Uninstall:
			this.method_23().HandleExceptions();
			return;
		case EItemInfoButton.Open:
			this.method_17();
			return;
		case EItemInfoButton.ViewMap:
			this.method_39();
			return;
		case EItemInfoButton.UnloadAmmo:
			this.method_25().HandleExceptions();
			return;
		case EItemInfoButton.Examine:
			this.method_16();
			return;
		case EItemInfoButton.CheckMagazine:
			this.method_13();
			return;
		case EItemInfoButton.Insure:
			this.Insure();
			return;
		case EItemInfoButton.Overlook:
			this.method_28();
			return;
		case EItemInfoButton.TurnOn:
			this.method_31();
			return;
		case EItemInfoButton.TurnOff:
			this.method_31();
			return;
		case EItemInfoButton.Fold:
			this.method_32();
			return;
		case EItemInfoButton.Unfold:
			this.method_32();
			return;
		case EItemInfoButton.Disassemble:
			this.method_36().HandleExceptions();
			return;
		case EItemInfoButton.TopUp:
			this.method_14();
			return;
		case EItemInfoButton.Unpack:
			this.method_15().HandleExceptions();
			return;
		case EItemInfoButton.AddToFavorites:
			this.method_26();
			return;
		case EItemInfoButton.RemoveFromFavorites:
			this.method_27();
			return;
		case EItemInfoButton.FilterSearch:
			this.method_41();
			return;
		case EItemInfoButton.LinkedSearch:
			this.method_42();
			return;
		case EItemInfoButton.NeededSearch:
			this.method_43();
			return;
		case EItemInfoButton.Metrics:
			this.method_40();
			return;
		case EItemInfoButton.Discard:
			this.method_33();
			return;
		case EItemInfoButton.Tag:
			this.method_29();
			return;
		case EItemInfoButton.ResetTag:
			this.method_30();
			return;
		case EItemInfoButton.WatchProfile:
			this.method_44();
			return;
		case EItemInfoButton.SetPin:
			this.method_45(EItemPinLockState.Pinned).HandleExceptions();
			return;
		case EItemInfoButton.SetLock:
			this.method_45(EItemPinLockState.Locked).HandleExceptions();
			return;
		case EItemInfoButton.SetUnPin:
		case EItemInfoButton.SetUnLock:
			this.method_45(EItemPinLockState.Free).HandleExceptions();
			return;
		case EItemInfoButton.AddOffer:
			this.method_6();
			return;
		}
		throw new InvalidEnumArgumentException(interaction.ToString());
	}

	// Token: 0x0600EC24 RID: 60452 RVA: 0x00215FE2 File Offset: 0x002141E2
	public void method_6()
	{
		this.ItemUiContext_0.ShowAddOfferWindow(this.Item_0);
	}

	// Token: 0x0600EC25 RID: 60453 RVA: 0x00215FF6 File Offset: 0x002141F6
	public override bool IsActive(EItemInfoButton button)
	{
		return this.AllInteractions.Contains(button) && this.ContextInteractionSwitcherClass.IsActive(button);
	}

	// Token: 0x0600EC26 RID: 60454 RVA: 0x00216014 File Offset: 0x00214214
	public override IResult IsInteractive(EItemInfoButton button)
	{
		return this.ContextInteractionSwitcherClass.IsInteractive(button);
	}

	// Token: 0x0600EC27 RID: 60455 RVA: 0x005C0E70 File Offset: 0x005BF070
	public Action SubscribeOnEffectsChange(Action<IEffect> handler)
	{
		ContextInteractionsAbstractClass.Class2864 @class = new ContextInteractionsAbstractClass.Class2864();
		@class.ContextInteractionsAbstractClass = this;
		@class.handler = handler;
		this.ItemUiContext_1.OnEffectsChange += @class.handler;
		return new Action(@class.method_0);
	}

	// Token: 0x0600EC28 RID: 60456 RVA: 0x00216022 File Offset: 0x00214222
	public virtual void RequestRedrawForItem()
	{
		ContextInteractionsAbstractClass.RequestRedrawForItem(this.Item_0.TemplateId);
	}

	// Token: 0x0600EC29 RID: 60457 RVA: 0x00216039 File Offset: 0x00214239
	public static void RequestCloseForItem(string templateId)
	{
		Action<string> action = ContextInteractionsAbstractClass.action_5;
		if (action == null)
		{
			return;
		}
		action(templateId);
	}

	// Token: 0x0600EC2A RID: 60458 RVA: 0x0021604B File Offset: 0x0021424B
	public void method_7(string itemId)
	{
		if (itemId == this.Item_0.TemplateId)
		{
			base.method_0();
		}
	}

	// Token: 0x0600EC2B RID: 60459 RVA: 0x0021606B File Offset: 0x0021426B
	public void method_8(string itemId)
	{
		if (itemId == this.Item_0.TemplateId)
		{
			base.method_1();
		}
	}

	// Token: 0x0600EC2C RID: 60460 RVA: 0x0021608B File Offset: 0x0021428B
	public static void RequestRedrawForItem(string templateId)
	{
		Action<string> action = ContextInteractionsAbstractClass.action_4;
		if (action == null)
		{
			return;
		}
		action(templateId);
	}

	// Token: 0x0600EC2D RID: 60461 RVA: 0x0021609D File Offset: 0x0021429D
	public void method_9(bool isLocked)
	{
		base.method_0();
	}

	// Token: 0x0600EC2E RID: 60462 RVA: 0x002160A5 File Offset: 0x002142A5
	public void method_10(GEventArgs1 activeEvent)
	{
		base.method_0();
	}

	// Token: 0x0600EC2F RID: 60463 RVA: 0x005C0EB0 File Offset: 0x005BF0B0
	public override Action SubscribeOnRedraw()
	{
		ContextInteractionsAbstractClass.Class2865 @class = new ContextInteractionsAbstractClass.Class2865();
		@class.ContextInteractionsAbstractClass = this;
		GClass3752.Event_0 += base.method_0;
		ContextInteractionsAbstractClass.OnRedrawByItemRequired += this.method_7;
		this.ItemUiContext_1.OnInventoryLocked += this.method_9;
		@class.unsubscriber = this.method_11(new Action<GEventArgs1>(this.method_10));
		return new Action(@class.method_0);
	}

	// Token: 0x0600EC30 RID: 60464 RVA: 0x005C0F28 File Offset: 0x005BF128
	public override Action SubscribeOnClose()
	{
		ContextInteractionsAbstractClass.Class2866 @class = new ContextInteractionsAbstractClass.Class2866();
		@class.ContextInteractionsAbstractClass = this;
		GClass3752.Event_1 += base.method_1;
		ContextInteractionsAbstractClass.OnCloseByItemRequired += this.method_8;
		@class.unsubscriber = this.method_11(new Action<GEventArgs1>(@class.method_0));
		return new Action(@class.method_1);
	}

	// Token: 0x0600EC31 RID: 60465 RVA: 0x005C0F88 File Offset: 0x005BF188
	public Action method_11(Action<GEventArgs1> handler)
	{
		ContextInteractionsAbstractClass.Class2867 @class = new ContextInteractionsAbstractClass.Class2867();
		@class.handler = handler;
		@class.itemOwner = ((!this.ContextInteractionSwitcherClass.IsOwnedByPlayer) ? this.Item_0.Owner : null);
		if (@class.itemOwner == null)
		{
			return null;
		}
		@class.itemOwner.ActiveEventsChanged += @class.handler;
		return new Action(@class.method_0);
	}

	// Token: 0x0600EC32 RID: 60466 RVA: 0x002160AD File Offset: 0x002142AD
	public void method_12()
	{
		this.Action_6();
		this.ItemUiContext_1.Inspect(this.ItemContextAbstractClass, this);
	}

	// Token: 0x0600EC33 RID: 60467 RVA: 0x002160CC File Offset: 0x002142CC
	public void method_13()
	{
		this.ItemUiContext_1.CheckMagazine((MagazineItemClass)this.Item_0);
	}

	// Token: 0x0600EC34 RID: 60468 RVA: 0x002160E4 File Offset: 0x002142E4
	public void method_14()
	{
		this.ItemUiContext_1.TopUpItem(this.Item_0);
	}

	// Token: 0x0600EC35 RID: 60469 RVA: 0x005C0FEC File Offset: 0x005BF1EC
	public Task method_15()
	{
		ContextInteractionsAbstractClass.Struct1058 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1058>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC36 RID: 60470 RVA: 0x002160F7 File Offset: 0x002142F7
	public void method_16()
	{
		this.ItemUiContext_1.Examine(this.Item_0, new Action(this.RequestRedrawForItem));
	}

	// Token: 0x0600EC37 RID: 60471 RVA: 0x005C1030 File Offset: 0x005BF230
	public void method_17()
	{
		this.Action_6();
		CompoundItem compoundItem = this.Item_0 as CompoundItem;
		if (compoundItem == null)
		{
			Debug.LogError("Trying to open an item which is not a CompoundItem!");
			return;
		}
		this.ItemUiContext_1.OpenItem(compoundItem, this.ItemContextAbstractClass);
	}

	// Token: 0x0600EC38 RID: 60472 RVA: 0x00216117 File Offset: 0x00214317
	public void method_18()
	{
		this.ItemUiContext_1.UseItem(this.Item_0);
	}

	// Token: 0x0600EC39 RID: 60473 RVA: 0x0021612A File Offset: 0x0021432A
	public void method_19()
	{
		this.ItemUiContext_1.UseAll(this.Item_0);
	}

	// Token: 0x0600EC3A RID: 60474 RVA: 0x005C1074 File Offset: 0x005BF274
	public void method_20()
	{
		MedsItemClass medsItemClass = this.Item_0 as MedsItemClass;
		if (medsItemClass != null)
		{
			this.ItemUiContext_1.HealAll(medsItemClass);
		}
	}

	// Token: 0x0600EC3B RID: 60475 RVA: 0x0021613D File Offset: 0x0021433D
	public void method_21()
	{
		ItemUiContext itemUiContext_ = this.ItemUiContext_1;
		ISession session = this.ItemUiContext_1.Session;
		itemUiContext_.OpenRepairWindow((session != null) ? session.RepairController : null, this.ItemContextAbstractClass);
	}

	// Token: 0x0600EC3C RID: 60476 RVA: 0x00216167 File Offset: 0x00214367
	public void method_22()
	{
		Action action_ = this.Action_6;
		if (action_ != null)
		{
			action_();
		}
		this.ItemUiContext_1.EditWeaponBuild((Weapon)this.Item_0);
	}

	// Token: 0x0600EC3D RID: 60477 RVA: 0x00216190 File Offset: 0x00214390
	public virtual void Insure()
	{
		this.ItemUiContext_1.OpenInsuranceWindow(this.ItemContextAbstractClass);
	}

	// Token: 0x0600EC3E RID: 60478 RVA: 0x005C109C File Offset: 0x005BF29C
	public Task method_23()
	{
		ContextInteractionsAbstractClass.Struct1055 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1055>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC3F RID: 60479 RVA: 0x005C10E0 File Offset: 0x005BF2E0
	public Task method_24()
	{
		ContextInteractionsAbstractClass.Struct1052 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1052>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC40 RID: 60480 RVA: 0x005C1124 File Offset: 0x005BF324
	public Task method_25()
	{
		ContextInteractionsAbstractClass.Struct1056 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1056>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC41 RID: 60481 RVA: 0x002161A3 File Offset: 0x002143A3
	public void method_26()
	{
		this.ItemUiContext_1.AddToFavorites(this.Item_0, new Action(this.RequestRedrawForItem));
	}

	// Token: 0x0600EC42 RID: 60482 RVA: 0x002161C3 File Offset: 0x002143C3
	public void method_27()
	{
		this.ItemUiContext_1.RemoveFromFavorites(this.Item_0, new Action(this.RequestRedrawForItem));
	}

	// Token: 0x0600EC43 RID: 60483 RVA: 0x002161E3 File Offset: 0x002143E3
	public void method_28()
	{
		this.Action_6();
		this.ItemUiContext_1.ModWeapon(this.Item_0);
	}

	// Token: 0x0600EC44 RID: 60484 RVA: 0x005C1168 File Offset: 0x005BF368
	public void method_29()
	{
		TagComponent itemComponent = this.Item_0.GetItemComponent<TagComponent>();
		if (itemComponent == null)
		{
			return;
		}
		this.ItemUiContext_1.EditTag(this.ItemContextAbstractClass, itemComponent);
	}

	// Token: 0x0600EC45 RID: 60485 RVA: 0x005C1198 File Offset: 0x005BF398
	public void method_30()
	{
		TagComponent itemComponent = this.Item_0.GetItemComponent<TagComponent>();
		if (itemComponent == null)
		{
			return;
		}
		this.ItemUiContext_1.ResetTag(itemComponent);
	}

	// Token: 0x0600EC46 RID: 60486 RVA: 0x005C11C4 File Offset: 0x005BF3C4
	public void method_31()
	{
		ContextInteractionsAbstractClass.Struct1054 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1054>(ref @struct);
	}

	// Token: 0x0600EC47 RID: 60487 RVA: 0x00216201 File Offset: 0x00214401
	public void method_32()
	{
		this.ItemUiContext_1.FoldItem(this.Item_0);
	}

	// Token: 0x0600EC48 RID: 60488 RVA: 0x00216214 File Offset: 0x00214414
	public void method_33()
	{
		if (!this.method_34())
		{
			return;
		}
		this.ItemUiContext_1.ThrowItem(this.Item_0).HandleExceptions();
	}

	// Token: 0x0600EC49 RID: 60489 RVA: 0x005C11FC File Offset: 0x005BF3FC
	public bool method_34()
	{
		if (this.Item_0.IsUnremovable)
		{
			NotificationManagerClass.DisplayNotification(new GClass2552());
			return false;
		}
		CompoundItem compoundItem = this.Item_0 as CompoundItem;
		return compoundItem == null || this.method_35(compoundItem);
	}

	// Token: 0x0600EC4A RID: 60490 RVA: 0x005C123C File Offset: 0x005BF43C
	public bool method_35(CompoundItem compoundItem)
	{
		foreach (EFT.InventoryLogic.IContainer container in compoundItem.Containers)
		{
			foreach (Item item in container.Items)
			{
				if (item.IsUnremovable)
				{
					NotificationManagerClass.DisplayNotification(new GClass2553());
					return false;
				}
				CompoundItem compoundItem2 = item as CompoundItem;
				if (compoundItem2 != null && !this.method_35(compoundItem2))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600EC4B RID: 60491 RVA: 0x005C12F0 File Offset: 0x005BF4F0
	public Task method_36()
	{
		ContextInteractionsAbstractClass.Struct1050 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1050>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC4C RID: 60492 RVA: 0x005C1334 File Offset: 0x005BF534
	public Task method_37()
	{
		ContextInteractionsAbstractClass.Struct1057 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1057>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC4D RID: 60493 RVA: 0x005C1378 File Offset: 0x005BF578
	public Task method_38()
	{
		ContextInteractionsAbstractClass.Struct1051 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1051>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600EC4E RID: 60494 RVA: 0x005C13BC File Offset: 0x005BF5BC
	public void method_39()
	{
		InventoryScreen.GClass3871 gclass = CurrentScreenSingletonClass.Instance.CurrentScreenController as InventoryScreen.GClass3871;
		if (gclass != null)
		{
			gclass.ShowMap(this.Item_0.GetItemComponent<MapComponent>());
		}
	}

	// Token: 0x0600EC4F RID: 60495 RVA: 0x00216235 File Offset: 0x00214435
	public void method_40()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600EC50 RID: 60496 RVA: 0x0021623C File Offset: 0x0021443C
	public void method_41()
	{
		this.Search(new GClass3943(EFilterType.FilterSearch, this.Item_0.TemplateId, true));
	}

	// Token: 0x0600EC51 RID: 60497 RVA: 0x0021625B File Offset: 0x0021445B
	public void method_42()
	{
		this.Search(new GClass3943(EFilterType.LinkedSearch, this.Item_0.TemplateId, true));
	}

	// Token: 0x0600EC52 RID: 60498 RVA: 0x0021627A File Offset: 0x0021447A
	public void method_43()
	{
		this.Search(new GClass3943(EFilterType.NeededSearch, this.Item_0.TemplateId, true));
	}

	// Token: 0x0600EC53 RID: 60499 RVA: 0x00216299 File Offset: 0x00214499
	public virtual void Search(GClass3943 ragfairSearch)
	{
		this.ItemUiContext_0.ExternalRagfairSearch(ragfairSearch);
	}

	// Token: 0x0600EC54 RID: 60500 RVA: 0x005C13F0 File Offset: 0x005BF5F0
	public void method_44()
	{
		string text = string.Empty;
		DogtagComponent itemComponent = this.Item_0.GetItemComponent<DogtagComponent>();
		if (itemComponent != null)
		{
			text = itemComponent.AccountId;
		}
		if (text == string.Empty)
		{
			return;
		}
		this.ItemUiContext_1.ShowPlayerProfileScreen(text, EItemViewType.OtherPlayerProfile).HandleExceptions();
	}

	// Token: 0x0600EC55 RID: 60501 RVA: 0x005C143C File Offset: 0x005BF63C
	public Task method_45(EItemPinLockState state)
	{
		ContextInteractionsAbstractClass.Struct1053 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.ContextInteractionsAbstractClass = this;
		@struct.state = state;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ContextInteractionsAbstractClass.Struct1053>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400B3B1 RID: 46001
	[CompilerGenerated]
	private static Action<string> action_4;

	// Token: 0x0400B3B2 RID: 46002
	[CompilerGenerated]
	private static Action<string> action_5;

	// Token: 0x0400B3B3 RID: 46003
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400B3B4 RID: 46004
	[NonSerialized]
	public ItemContextAbstractClass ItemContextAbstractClass;

	// Token: 0x0400B3B5 RID: 46005
	[NonSerialized]
	public ItemUiContext ItemUiContext_1;

	// Token: 0x0400B3B6 RID: 46006
	[NonSerialized]
	public Action Action_6;

	// Token: 0x0400B3B7 RID: 46007
	[NonSerialized]
	public ContextInteractionSwitcherClass ContextInteractionSwitcherClass;

	// Token: 0x02003495 RID: 13461
	[CompilerGenerated]
	public class Class2864
	{
		// Token: 0x06014C12 RID: 85010 RVA: 0x0025941B File Offset: 0x0025761B
		public void method_0()
		{
			this.ContextInteractionsAbstractClass.ItemUiContext_1.OnEffectsChange -= this.handler;
		}

		// Token: 0x04011712 RID: 71442
		public ContextInteractionsAbstractClass ContextInteractionsAbstractClass;

		// Token: 0x04011713 RID: 71443
		public Action<IEffect> handler;
	}

	// Token: 0x02003496 RID: 13462
	[CompilerGenerated]
	public class Class2865
	{
		// Token: 0x06014C14 RID: 85012 RVA: 0x006FB5EC File Offset: 0x006F97EC
		public void method_0()
		{
			GClass3752.Event_0 -= this.ContextInteractionsAbstractClass.method_0;
			ContextInteractionsAbstractClass.OnRedrawByItemRequired -= this.ContextInteractionsAbstractClass.method_7;
			this.ContextInteractionsAbstractClass.ItemUiContext_1.OnInventoryLocked -= this.ContextInteractionsAbstractClass.method_9;
			Action action = this.unsubscriber;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04011714 RID: 71444
		public ContextInteractionsAbstractClass ContextInteractionsAbstractClass;

		// Token: 0x04011715 RID: 71445
		public Action unsubscriber;
	}

	// Token: 0x02003497 RID: 13463
	[CompilerGenerated]
	public class Class2866
	{
		// Token: 0x06014C16 RID: 85014 RVA: 0x00259443 File Offset: 0x00257643
		public void method_0(GEventArgs1 activeEvent)
		{
			if (activeEvent is GEventArgs3 && activeEvent.Item == this.ContextInteractionsAbstractClass.Item_0)
			{
				GClass3752.RequestGlobalClose();
			}
		}

		// Token: 0x06014C17 RID: 85015 RVA: 0x00259465 File Offset: 0x00257665
		public void method_1()
		{
			GClass3752.Event_1 -= this.ContextInteractionsAbstractClass.method_1;
			ContextInteractionsAbstractClass.OnCloseByItemRequired -= this.ContextInteractionsAbstractClass.method_8;
			Action action = this.unsubscriber;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04011716 RID: 71446
		public ContextInteractionsAbstractClass ContextInteractionsAbstractClass;

		// Token: 0x04011717 RID: 71447
		public Action unsubscriber;
	}

	// Token: 0x02003498 RID: 13464
	[CompilerGenerated]
	public class Class2867
	{
		// Token: 0x06014C19 RID: 85017 RVA: 0x002594AB File Offset: 0x002576AB
		public void method_0()
		{
			this.itemOwner.ActiveEventsChanged -= this.handler;
		}

		// Token: 0x04011718 RID: 71448
		public IItemOwner itemOwner;

		// Token: 0x04011719 RID: 71449
		public Action<GEventArgs1> handler;
	}
}
