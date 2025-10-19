using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;

// Token: 0x02001E1B RID: 7707
public class ContextInteractionSwitcherClass
{
	// Token: 0x1700285F RID: 10335
	// (get) Token: 0x0600EC92 RID: 60562 RVA: 0x00216510 File Offset: 0x00214710
	public bool IsOwnedByPlayer
	{
		get
		{
			return this.TraderControllerClass == this.Item_0_1.Owner;
		}
	}

	// Token: 0x17002860 RID: 10336
	// (get) Token: 0x0600EC93 RID: 60563 RVA: 0x00216525 File Offset: 0x00214725
	public bool Boolean_0
	{
		get
		{
			return this.Item_0_1.QuestItem;
		}
	}

	// Token: 0x17002861 RID: 10337
	// (get) Token: 0x0600EC94 RID: 60564 RVA: 0x00216532 File Offset: 0x00214732
	public EItemViewType EItemViewType_0
	{
		get
		{
			return this.ItemContextAbstractClass.ViewType;
		}
	}

	// Token: 0x17002862 RID: 10338
	// (get) Token: 0x0600EC95 RID: 60565 RVA: 0x0021653F File Offset: 0x0021473F
	public bool Boolean_1
	{
		get
		{
			return GClass2340.InRaid;
		}
	}

	// Token: 0x17002863 RID: 10339
	// (get) Token: 0x0600EC96 RID: 60566 RVA: 0x00216546 File Offset: 0x00214746
	public bool Boolean_2
	{
		get
		{
			return !this.Bool_0 || this.TraderControllerClass.Examined(this.Item_0_1);
		}
	}

	// Token: 0x17002864 RID: 10340
	// (get) Token: 0x0600EC97 RID: 60567 RVA: 0x00216563 File Offset: 0x00214763
	public bool Boolean_3
	{
		get
		{
			InventoryEquipment inventoryEquipment_ = this.InventoryEquipment_0;
			InventoryEquipment equipment;
			if (inventoryEquipment_ == null)
			{
				InventoryController inventoryController = this.TraderControllerClass as InventoryController;
				if (inventoryController != null)
				{
					if ((equipment = inventoryController.Inventory.Equipment) != null)
					{
						goto IL_31;
					}
				}
			}
			else
			{
				equipment = inventoryEquipment_;
				if (inventoryEquipment_ != null)
				{
					goto IL_31;
				}
			}
			return false;
			IL_31:
			return equipment.IsItemEquipped(this.Item_0_1);
		}
	}

	// Token: 0x17002865 RID: 10341
	// (get) Token: 0x0600EC98 RID: 60568 RVA: 0x002165A1 File Offset: 0x002147A1
	public bool Boolean_4
	{
		get
		{
			return this.EitemUiContextType_0 == EItemUiContextType.ScavengerInventoryScreen || this.EitemUiContextType_0 == EItemUiContextType.TransferItemsScreen;
		}
	}

	// Token: 0x17002866 RID: 10342
	// (get) Token: 0x0600EC99 RID: 60569 RVA: 0x005C1898 File Offset: 0x005BFA98
	public bool Boolean_5
	{
		get
		{
			return !this.Boolean_1 && this.Boolean_2 && !this.Boolean_0 && (this.EitemUiContextType_0 == EItemUiContextType.TraderScreen || this.EitemUiContextType_0 == EItemUiContextType.InventoryScreen || this.EitemUiContextType_0 == EItemUiContextType.RagfairScreen || this.EitemUiContextType_0 == EItemUiContextType.Hideout);
		}
	}

	// Token: 0x17002867 RID: 10343
	// (get) Token: 0x0600EC9A RID: 60570 RVA: 0x002165B6 File Offset: 0x002147B6
	public FoldableComponent FoldableComponent_0
	{
		get
		{
			return this.Item_0_1.GetItemComponentsInChildren(true).FirstOrDefault<FoldableComponent>();
		}
	}

	// Token: 0x17002868 RID: 10344
	// (get) Token: 0x0600EC9B RID: 60571 RVA: 0x002165C9 File Offset: 0x002147C9
	public RecodableComponent RecodableComponent_0
	{
		get
		{
			return this.Item_0_1.GetItemComponentsInChildren(true).FirstOrDefault<RecodableComponent>();
		}
	}

	// Token: 0x17002869 RID: 10345
	// (get) Token: 0x0600EC9C RID: 60572 RVA: 0x002165DC File Offset: 0x002147DC
	public Weapon Weapon_0
	{
		get
		{
			return this.Item_0_1 as Weapon;
		}
	}

	// Token: 0x1700286A RID: 10346
	// (get) Token: 0x0600EC9D RID: 60573 RVA: 0x002165E9 File Offset: 0x002147E9
	public bool Boolean_6
	{
		get
		{
			Weapon weapon_ = this.Weapon_0;
			return ((weapon_ != null) ? weapon_.GetCurrentMagazine() : null) == null;
		}
	}

	// Token: 0x1700286B RID: 10347
	// (get) Token: 0x0600EC9E RID: 60574 RVA: 0x00216600 File Offset: 0x00214800
	public bool Boolean_7
	{
		get
		{
			Weapon weapon_ = this.Weapon_0;
			return weapon_ != null && weapon_.ReloadMode == Weapon.EReloadMode.InternalMagazine;
		}
	}

	// Token: 0x1700286C RID: 10348
	// (get) Token: 0x0600EC9F RID: 60575 RVA: 0x00216616 File Offset: 0x00214816
	public IItemOwner IItemOwner_0
	{
		get
		{
			return this.Item_0_1.Parent.GetOwner();
		}
	}

	// Token: 0x1700286D RID: 10349
	// (get) Token: 0x0600ECA0 RID: 60576 RVA: 0x00216628 File Offset: 0x00214828
	public TogglableComponent TogglableComponent_0
	{
		get
		{
			return this.Item_0_1.GetItemComponentsInChildren(true).FirstOrDefault<TogglableComponent>();
		}
	}

	// Token: 0x1700286E RID: 10350
	// (get) Token: 0x0600ECA1 RID: 60577 RVA: 0x0021663B File Offset: 0x0021483B
	public bool Boolean_8
	{
		get
		{
			return this.TogglableComponent_0 != null && (this.Item_0_1.GetItemComponent<FaceShieldComponent>() == null || this.Item_0_1.GetItemComponent<HelmetComponent>() != null);
		}
	}

	// Token: 0x1700286F RID: 10351
	// (get) Token: 0x0600ECA2 RID: 60578 RVA: 0x00216664 File Offset: 0x00214864
	public bool Boolean_9
	{
		get
		{
			Item item_0_ = this.Item_0_1;
			return ((item_0_ != null) ? item_0_.Owner : null) != null;
		}
	}

	// Token: 0x17002870 RID: 10352
	// (get) Token: 0x0600ECA3 RID: 60579 RVA: 0x0021667B File Offset: 0x0021487B
	public Item Item_0
	{
		get
		{
			return this.Item_0_1.Parent.Container.ParentItem;
		}
	}

	// Token: 0x17002871 RID: 10353
	// (get) Token: 0x0600ECA4 RID: 60580 RVA: 0x00216692 File Offset: 0x00214892
	public bool Boolean_10
	{
		get
		{
			Item item_ = this.Item_0;
			return item_ != null && !item_.IsContainer;
		}
	}

	// Token: 0x17002872 RID: 10354
	// (get) Token: 0x0600ECA5 RID: 60581 RVA: 0x002166A8 File Offset: 0x002148A8
	public bool Boolean_11
	{
		get
		{
			return this.IhealthController_0 != null && !this.Boolean_1;
		}
	}

	// Token: 0x17002873 RID: 10355
	// (get) Token: 0x0600ECA6 RID: 60582 RVA: 0x002166BD File Offset: 0x002148BD
	public bool Boolean_12
	{
		get
		{
			return this.IhealthController_0 != null;
		}
	}

	// Token: 0x17002874 RID: 10356
	// (get) Token: 0x0600ECA7 RID: 60583 RVA: 0x002166C8 File Offset: 0x002148C8
	public bool Boolean_13
	{
		get
		{
			TraderControllerClass traderControllerClass = this.TraderControllerClass;
			if (traderControllerClass == null)
			{
				return false;
			}
			return traderControllerClass.SelectEvents(this.Item_0_1).Any(new Func<GEventArgs1, bool>(ContextInteractionSwitcherClass.Class2874.class2874_0.method_0));
		}
	}

	// Token: 0x17002875 RID: 10357
	// (get) Token: 0x0600ECA8 RID: 60584 RVA: 0x00216705 File Offset: 0x00214905
	public bool Boolean_14
	{
		get
		{
			return this.TraderControllerClass.HasUninterruptibleAction();
		}
	}

	// Token: 0x0600ECA9 RID: 60585 RVA: 0x005C18E8 File Offset: 0x005BFAE8
	public ContextInteractionSwitcherClass(TraderControllerClass itemController, IHealthController healthController, InsuranceCompanyClass insurance, RagFairClass ragfair, ItemUiContext uiContext, InventoryEquipment equipment)
	{
		this.TraderControllerClass = itemController;
		this.IhealthController_0 = healthController;
		this.EitemUiContextType_0 = uiContext.ContextType;
		this.InsuranceCompanyClass = insurance;
		this.RagFairClass = ragfair;
		this.ItemUiContext_0 = uiContext;
		this.InventoryEquipment_0 = equipment;
	}

	// Token: 0x0600ECAA RID: 60586 RVA: 0x005C193C File Offset: 0x005BFB3C
	public ContextInteractionSwitcherClass Init(ItemContextAbstractClass itemContext, bool examinationRequired)
	{
		return new ContextInteractionSwitcherClass(this.TraderControllerClass, this.IhealthController_0, this.InsuranceCompanyClass, this.RagFairClass, this.ItemUiContext_0, this.InventoryEquipment_0)
		{
			Item_0_1 = itemContext.Item,
			Bool_0 = examinationRequired,
			ItemContextAbstractClass = itemContext
		};
	}

	// Token: 0x0600ECAB RID: 60587 RVA: 0x005C198C File Offset: 0x005BFB8C
	public bool method_0(GClass3462 repairItemContext, Item item)
	{
		foreach (RepairableComponent repairableComponent in item.GetItemComponentsInChildren(true))
		{
			if (repairItemContext.RepairKit.CanRepair(repairableComponent.Item))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600ECAC RID: 60588 RVA: 0x005C19F0 File Offset: 0x005BFBF0
	public bool IsActive(EItemInfoButton button)
	{
		if (!this.Item_0_1.ItemInteractionButtons.Contains(button))
		{
			return false;
		}
		List<EItemInfoButton> list = new List<EItemInfoButton>
		{
			EItemInfoButton.Inspect,
			EItemInfoButton.Examine,
			EItemInfoButton.Discard
		};
		if (!this.Boolean_2 && !list.Contains(button))
		{
			return false;
		}
		switch (button)
		{
		case EItemInfoButton.Inspect:
			return this.Item_0_1 != null;
		case EItemInfoButton.Repair:
		{
			if (this.Boolean_4)
			{
				return false;
			}
			if (this.Boolean_1)
			{
				return false;
			}
			GClass3462 gclass = this.ItemContextAbstractClass as GClass3462;
			if (gclass != null && (!this.TraderControllerClass.Examined(gclass.RepairKit) || !this.method_0(gclass, this.Item_0_1)))
			{
				return false;
			}
			break;
		}
		case EItemInfoButton.Reload:
		case EItemInfoButton.Metrics:
		case EItemInfoButton.Tag:
		case EItemInfoButton.ResetTag:
			break;
		case EItemInfoButton.Load:
			return this.Boolean_6;
		case EItemInfoButton.Unload:
			return !this.Boolean_6 && !this.Boolean_7;
		case EItemInfoButton.Equip:
			return !this.Boolean_3;
		case EItemInfoButton.Unequip:
			return this.Boolean_3;
		case EItemInfoButton.Modding:
		case EItemInfoButton.EditBuild:
			if (this.Boolean_1)
			{
				return false;
			}
			break;
		case EItemInfoButton.ApplyMagPreset:
		case EItemInfoButton.LoadAmmo:
			return !this.Boolean_1 && this.ItemContextAbstractClass is GClass3458 && MagazineBuildClass.TryFindPresetSource(this.Item_0_1).Succeeded;
		case EItemInfoButton.Use:
		{
			if (!this.Boolean_12)
			{
				return false;
			}
			FoodDrinkComponent itemComponent = this.Item_0_1.GetItemComponent<FoodDrinkComponent>();
			if (itemComponent != null)
			{
				return itemComponent.MaxResource > 1f;
			}
			MedKitComponent itemComponent2 = this.Item_0_1.GetItemComponent<MedKitComponent>();
			if (itemComponent2 != null)
			{
				return itemComponent2.MaxHpResource >= 1;
			}
			break;
		}
		case EItemInfoButton.UseAll:
		{
			if (!this.Boolean_12)
			{
				return false;
			}
			FoodDrinkComponent itemComponent3 = this.Item_0_1.GetItemComponent<FoodDrinkComponent>();
			return itemComponent3 != null && itemComponent3.MaxResource >= 1f;
		}
		case EItemInfoButton.HealAll:
			if (!this.Boolean_11)
			{
				return false;
			}
			break;
		case EItemInfoButton.Install:
			return !this.Boolean_10;
		case EItemInfoButton.Uninstall:
			return this.Boolean_10;
		case EItemInfoButton.Open:
			return this.Item_0_1.CurrentAddress != null;
		case EItemInfoButton.ViewMap:
			return this.Item_0_1 is MapItemClass;
		case EItemInfoButton.UnloadAmmo:
			return this.Weapon_0 == null || (this.Boolean_7 && !this.Boolean_1);
		case EItemInfoButton.Examine:
			return this.Boolean_9 && !this.Boolean_2;
		case EItemInfoButton.CheckMagazine:
		{
			Player.PlayerInventoryController playerInventoryController = this.TraderControllerClass as Player.PlayerInventoryController;
			MagazineItemClass magazineItemClass = this.Item_0_1 as MagazineItemClass;
			return magazineItemClass != null && ((playerInventoryController != null) ? playerInventoryController.ItemInHands : null) != null && !playerInventoryController.CheckedMagazine(magazineItemClass) && playerInventoryController.ItemInHands.GetCurrentMagazine() != this.Item_0_1 && magazineItemClass.Count > 0;
		}
		case EItemInfoButton.Insure:
			if (!this.Boolean_2)
			{
				return false;
			}
			if (this.Boolean_1)
			{
				return false;
			}
			break;
		case EItemInfoButton.Uncover:
			return this.Boolean_2;
		case EItemInfoButton.Overlook:
			return this.Item_0_1.QuestItem;
		case EItemInfoButton.TurnOn:
			return this.TogglableComponent_0 != null && this.Boolean_8 && !this.TogglableComponent_0.On;
		case EItemInfoButton.TurnOff:
			return this.TogglableComponent_0 != null && this.Boolean_8 && this.TogglableComponent_0.On;
		case EItemInfoButton.Fold:
			return this.FoldableComponent_0 != null && this.FoldableComponent_0.CanBeFolded && !this.FoldableComponent_0.Folded;
		case EItemInfoButton.Unfold:
			return this.FoldableComponent_0 != null && this.FoldableComponent_0.CanBeFolded && this.FoldableComponent_0.Folded;
		case EItemInfoButton.Disassemble:
			return this.IItemOwner_0 == this.TraderControllerClass;
		case EItemInfoButton.TopUp:
			return this.Item_0_1.StackMaxSize > 1 && !this.Boolean_1;
		case EItemInfoButton.Unpack:
			return !this.Boolean_1;
		case EItemInfoButton.AddToFavorites:
			return !this.ItemUiContext_0.IsInFavoritesList(this.Item_0_1) && !this.Boolean_0;
		case EItemInfoButton.RemoveFromFavorites:
			return this.ItemUiContext_0.IsInFavoritesList(this.Item_0_1) && !this.Boolean_0;
		case EItemInfoButton.AddToWishlist:
			return GClass2067.IsAvailableForWishlist(this.Item_0_1);
		case EItemInfoButton.RemoveFromWishlist:
			return false;
		case EItemInfoButton.FilterSearch:
		case EItemInfoButton.LinkedSearch:
		case EItemInfoButton.NeededSearch:
			return this.Boolean_5;
		case EItemInfoButton.Discard:
			return this.EItemViewType_0 != EItemViewType.InventoryWithoutDiscard && this.ItemContextAbstractClass.Searched;
		case (EItemInfoButton)42:
		case (EItemInfoButton)43:
		case (EItemInfoButton)44:
			goto IL_46D;
		case EItemInfoButton.WatchProfile:
			return this.Item_0_1.GetItemComponent<DogtagComponent>() != null && this.Item_0_1.Owner is GClass3388;
		case EItemInfoButton.SetPin:
		case EItemInfoButton.SetLock:
		case EItemInfoButton.SetUnPin:
		case EItemInfoButton.SetUnLock:
		{
			if (this.Boolean_1)
			{
				return false;
			}
			InventoryController inventoryController = this.TraderControllerClass as InventoryController;
			if (inventoryController == null)
			{
				return false;
			}
			if (!InteractionsHandlerClass.IsPinLockStateAllowed(EItemPinLockState.Pinned, this.Item_0_1.Parent, inventoryController))
			{
				return false;
			}
			switch (this.Item_0_1.PinLockState)
			{
			case EItemPinLockState.Free:
				return button == EItemInfoButton.SetLock || button == EItemInfoButton.SetPin;
			case EItemPinLockState.Pinned:
				return button == EItemInfoButton.SetLock || button == EItemInfoButton.SetUnPin;
			case EItemPinLockState.Locked:
				return button == EItemInfoButton.SetUnLock || button == EItemInfoButton.SetPin;
			default:
				throw new InvalidEnumArgumentException("PinLockState", (int)this.Item_0_1.PinLockState, typeof(EItemPinLockState));
			}
			break;
		}
		case EItemInfoButton.AddOffer:
		{
			bool flag = !this.Item_0_1.IsChildOf(this.InventoryEquipment_0);
			return this.Boolean_5 && flag;
		}
		default:
			goto IL_46D;
		}
		return true;
		IL_46D:
		throw new ArgumentOutOfRangeException("button", button, null);
	}

	// Token: 0x0600ECAD RID: 60589 RVA: 0x005C1F54 File Offset: 0x005C0154
	public IResult IsInteractive(EItemInfoButton button)
	{
		switch (button)
		{
		case EItemInfoButton.Repair:
		case EItemInfoButton.Reload:
		case EItemInfoButton.Load:
		case EItemInfoButton.Unload:
		case EItemInfoButton.Equip:
		case EItemInfoButton.Unequip:
		case EItemInfoButton.Modding:
		case EItemInfoButton.ApplyMagPreset:
		case EItemInfoButton.Use:
		case EItemInfoButton.UseAll:
		case EItemInfoButton.HealAll:
		case EItemInfoButton.Install:
		case EItemInfoButton.Uninstall:
		case EItemInfoButton.UnloadAmmo:
		case EItemInfoButton.LoadAmmo:
		case EItemInfoButton.Insure:
		case EItemInfoButton.Fold:
		case EItemInfoButton.Unfold:
		case EItemInfoButton.Disassemble:
		case EItemInfoButton.TopUp:
		case EItemInfoButton.Unpack:
		case EItemInfoButton.Discard:
		{
			FailedResult result;
			if (!this.method_1(out result))
			{
				return result;
			}
			break;
		}
		}
		switch (button)
		{
		case EItemInfoButton.Reload:
		case EItemInfoButton.Load:
		case EItemInfoButton.Unload:
		{
			if (this.Weapon_0 == null || this.Item_0_1.CheckAction(null).Failed)
			{
				return new FailedResult("You can't do this to this item", 0);
			}
			if (this.Weapon_0.ReloadMode != Weapon.EReloadMode.ExternalMagazine && this.Weapon_0.ReloadMode != Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
			{
				return new FailedResult("You can't do this to weapon with internal magazine", 0);
			}
			if (this.Boolean_14)
			{
				return new FailedResult("Inventory/PlayerIsBusy", 0);
			}
			GInterface415 ginterface = this.TraderControllerClass as GInterface415;
			if (ginterface != null && ginterface.HasKnownMalfunction(this.Weapon_0))
			{
				if (this.Weapon_0.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport)
				{
					return new FailedResult("InventoryErrors/MalfunctionError", 0);
				}
				if (this.Weapon_0.MalfState.State == Weapon.EMalfunctionState.Feed)
				{
					return new FailedResult("InventoryErrors/MalfunctionError", 0);
				}
			}
			break;
		}
		case EItemInfoButton.Equip:
		{
			GClass1540 gclass;
			if (InteractionsHandlerClass.HasLockedContent(this.Item_0_1, out gclass))
			{
				return new FailedResult(gclass.GetLocalizedDescription(), 0);
			}
			break;
		}
		case EItemInfoButton.Modding:
		case EItemInfoButton.EditBuild:
			if (!Singleton<BonusController>.Instance.HasBonus(EBonusType.UnlockWeaponModification))
			{
				return new FailedResult("bonus/UnlockWeaponModification_required", 0);
			}
			if (this.Boolean_3)
			{
				ArmorHolderComponent armorHolderComponent;
				if (this.Item_0_1.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent))
				{
					return new FailedResult("You can't edit equipped armor", 0);
				}
				return new FailedResult("You can't edit equipped weapon", 0);
			}
			break;
		case EItemInfoButton.Use:
		case EItemInfoButton.UseAll:
		case EItemInfoButton.HealAll:
			if (this.IhealthController_0 == null)
			{
				return new FailedResult(string.Empty, 0);
			}
			return this.IhealthController_0.HasPartsToApply(this.Item_0_1);
		case EItemInfoButton.Install:
		case EItemInfoButton.Uninstall:
			if (this.Boolean_14)
			{
				return new FailedResult("Inventory/PlayerIsBusy", 0);
			}
			break;
		case EItemInfoButton.UnloadAmmo:
		{
			if (!this.Boolean_7 && this.Item_0_1.Parent.Container is Slot)
			{
				return new FailedResult("InventoryError/You can't unload ammo from an installed magazine", 0);
			}
			AmmoBox ammoBox = this.Item_0_1 as AmmoBox;
			bool flag = ammoBox != null && ammoBox.Cartridges.Count > 0;
			MagazineItemClass magazineItemClass;
			if ((magazineItemClass = (this.Item_0_1 as MagazineItemClass)) == null)
			{
				Weapon weapon_ = this.Weapon_0;
				magazineItemClass = ((weapon_ != null) ? weapon_.GetCurrentMagazine() : null);
			}
			MagazineItemClass magazineItemClass2 = magazineItemClass;
			bool flag2 = magazineItemClass2 != null && magazineItemClass2.Cartridges.Count > 0;
			if (!flag && !flag2)
			{
				return new FailedResult("InventoryError/You can't unload from this item", 0);
			}
			if (this.Boolean_14)
			{
				return new FailedResult("Inventory/PlayerIsBusy", 0);
			}
			break;
		}
		case EItemInfoButton.LoadAmmo:
		{
			if (this.Item_0_1.Parent.Container is Slot)
			{
				return new FailedResult("InventoryError/You can't load ammo into an installed magazine", 0);
			}
			MagazineItemClass magazineItemClass3 = this.Item_0_1 as MagazineItemClass;
			if (magazineItemClass3 == null || magazineItemClass3.Cartridges.Count >= magazineItemClass3.Cartridges.MaxCount)
			{
				return new FailedResult("InventoryError/You can't load ammo into this item", 0);
			}
			break;
		}
		case EItemInfoButton.Examine:
			if (this.Boolean_13)
			{
				return new FailedResult("Item is being examined", 0);
			}
			break;
		case EItemInfoButton.Insure:
		{
			InsuranceCompanyClass insuranceCompanyClass = this.InsuranceCompanyClass;
			if (insuranceCompanyClass != null && insuranceCompanyClass.Insured(this.Item_0_1.Id))
			{
				return new FailedResult("Item is already insured", 0);
			}
			InsuranceCompanyClass insuranceCompanyClass2 = this.InsuranceCompanyClass;
			if (insuranceCompanyClass2 == null || !insuranceCompanyClass2.ItemTypeAvailableForInsurance(this.Item_0_1))
			{
				return new FailedResult("Item is not available for insurance", 0);
			}
			break;
		}
		case EItemInfoButton.Fold:
		case EItemInfoButton.Unfold:
		{
			FoldableComponent foldableComponent;
			if (!InteractionsHandlerClass.CanFold(this.Item_0_1, out foldableComponent))
			{
				return new FailedResult("You can't fold this item", 0);
			}
			GStruct154<GClass3428> gstruct = InteractionsHandlerClass.Fold(foldableComponent, !foldableComponent.Folded, true);
			if (!gstruct.Succeeded || !gstruct.Value.CanExecute(this.TraderControllerClass))
			{
				return new FailedResult("Can't fold stock now", 0);
			}
			break;
		}
		case EItemInfoButton.Disassemble:
			if (this.Boolean_3)
			{
				return new FailedResult("You can't disassemble equipped item", 0);
			}
			break;
		case EItemInfoButton.TopUp:
		{
			InventoryController inventoryController = this.TraderControllerClass as InventoryController;
			if (inventoryController != null && this.Item_0_1.StackObjectsCount >= inventoryController.GetStackMaxSizeFor(this.Item_0_1))
			{
				return new FailedResult("InventoryError/TopUp/StackIsFull", 0);
			}
			if (!this.ItemUiContext_0.HasSourcesForTopUp(this.Item_0_1))
			{
				return new FailedResult("InventoryError/TopUp/NoSources", 0);
			}
			break;
		}
		case EItemInfoButton.AddToFavorites:
		{
			GInterface436 ginterface2 = this.ItemContextAbstractClass as GInterface436;
			if (ginterface2 == null)
			{
				return new FailedResult("InventoryError/AddToFavorites/NotFavoriteContext", 0);
			}
			InventoryController inventoryController2 = this.TraderControllerClass as InventoryController;
			if (inventoryController2 == null)
			{
				return new FailedResult("InventoryError/AddToFavorites/WrongController", 0);
			}
			string error;
			if (!ginterface2.FavoriteItems.CanAddItem(this.Item_0_1, inventoryController2.Inventory, out error))
			{
				return new FailedResult(error, 0);
			}
			break;
		}
		case EItemInfoButton.FilterSearch:
		case EItemInfoButton.LinkedSearch:
		case EItemInfoButton.NeededSearch:
		case EItemInfoButton.AddOffer:
			if (!this.Boolean_5)
			{
				return new FailedResult("You can't open flea market", 0);
			}
			if (this.RagFairClass == null)
			{
				return new FailedResult("You can't use flea market right now", 0);
			}
			if (this.RagFairClass.Disabled)
			{
				return new FailedResult(this.RagFairClass.GetFormattedStatusDescription(), 0);
			}
			if (button == EItemInfoButton.AddOffer)
			{
				if (RagFairClass.IsAddOffersTemporaryDisabled())
				{
					return new FailedResult(RagFairClass.GetAddOffersTempDisabledText(), 0);
				}
				string formattedStatusDescription = this.RagFairClass.GetFormattedStatusDescription();
				if (formattedStatusDescription != string.Empty)
				{
					return new FailedResult(formattedStatusDescription, 0);
				}
				if (this.RagFairClass.MyOffersCount >= this.RagFairClass.MaxOffersCount)
				{
					return new FailedResult("ragfair/Reached maximum amount of offers".Localized(null), 0);
				}
				string error2;
				if (!RagFairClass.CanBeSelectedAtRagfair(this.Item_0_1, this.TraderControllerClass, out error2))
				{
					return new FailedResult(error2, 0);
				}
			}
			break;
		case EItemInfoButton.Metrics:
			return new FailedResult("Not implemented yet", 0);
		case EItemInfoButton.Discard:
		{
			GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.Discard(this.Item_0_1, this.TraderControllerClass, true);
			if (!gstruct2.Succeeded)
			{
				GClass1540 gclass2 = gstruct2.Error as GClass1540;
				return new FailedResult((gclass2 != null) ? gclass2.GetLocalizedDescription() : gstruct2.Error.ToString(), 0);
			}
			break;
		}
		case EItemInfoButton.SetPin:
		case EItemInfoButton.SetLock:
		case EItemInfoButton.SetUnPin:
		case EItemInfoButton.SetUnLock:
			if (this.TraderControllerClass.SelectEvents(this.Item_0_1).Any<GEventArgs1>())
			{
				return new FailedResult("Inventory/PlayerIsBusy", 0);
			}
			if (button == EItemInfoButton.SetLock && !InteractionsHandlerClass.IsPinLockStateAllowed(EItemPinLockState.Locked, this.Item_0_1.Parent, (InventoryController)this.TraderControllerClass))
			{
				return new FailedResult("InventoryErrors/PinLock/SortingTableLock", 0);
			}
			break;
		}
		return SuccessfulResult.New;
	}

	// Token: 0x0600ECAE RID: 60590 RVA: 0x005C268C File Offset: 0x005C088C
	public bool method_1(out FailedResult result)
	{
		Error error;
		if (!InteractionsHandlerClass.CanModifyItem(this.Item_0_1, this.Item_0_1.Parent, this.TraderControllerClass, out error))
		{
			GClass1540 gclass = error as GClass1540;
			string error2 = (gclass != null) ? gclass.GetLocalizedDescription() : error.ToString();
			result = new FailedResult(error2, 0);
			return false;
		}
		result = null;
		return true;
	}

	// Token: 0x0400B3C7 RID: 46023
	[NonSerialized]
	public ItemContextAbstractClass ItemContextAbstractClass;

	// Token: 0x0400B3C8 RID: 46024
	[NonSerialized]
	public Item Item_0_1;

	// Token: 0x0400B3C9 RID: 46025
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x0400B3CA RID: 46026
	[NonSerialized]
	public IHealthController IhealthController_0;

	// Token: 0x0400B3CB RID: 46027
	[NonSerialized]
	public EItemUiContextType EitemUiContextType_0;

	// Token: 0x0400B3CC RID: 46028
	[NonSerialized]
	public InsuranceCompanyClass InsuranceCompanyClass;

	// Token: 0x0400B3CD RID: 46029
	[NonSerialized]
	public RagFairClass RagFairClass;

	// Token: 0x0400B3CE RID: 46030
	[NonSerialized]
	public ItemUiContext ItemUiContext_0;

	// Token: 0x0400B3CF RID: 46031
	[NonSerialized]
	public InventoryEquipment InventoryEquipment_0;

	// Token: 0x0400B3D0 RID: 46032
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x020034A9 RID: 13481
	[CompilerGenerated]
	[Serializable]
	public class Class2874
	{
		// Token: 0x06014C40 RID: 85056 RVA: 0x00259618 File Offset: 0x00257818
		public bool method_0(GEventArgs1 eventArgs)
		{
			return eventArgs is GEventArgs6;
		}

		// Token: 0x0401174F RID: 71503
		public static readonly ContextInteractionSwitcherClass.Class2874 class2874_0 = new ContextInteractionSwitcherClass.Class2874();

		// Token: 0x04011750 RID: 71504
		public static Func<GEventArgs1, bool> func_0;
	}
}
