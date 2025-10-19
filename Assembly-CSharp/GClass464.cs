using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002C3 RID: 707
public class GClass464 : BotReload
{
	// Token: 0x060013D0 RID: 5072 RVA: 0x001830B4 File Offset: 0x001812B4
	public GClass464(BotOwner owner, Weapon weapon) : base(owner, weapon)
	{
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x002B9FD0 File Offset: 0x002B81D0
	public void method_4(MagazineItemClass foundMag, List<AmmoItemClass> ammoList)
	{
		if (!this.Bool_0 && ammoList != null && ammoList.Count > 0)
		{
			AmmoItemClass ammoItemClass = ammoList[0];
			this.Int_0 = ammoItemClass.StackMaxSize;
			if (this.Int_0 == 1)
			{
				CompoundItem container = (CompoundItem)this.BotOwner_0.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.SecuredContainer).ContainedItem;
				foreach (AmmoItemClass ammoItemClass2 in ammoList)
				{
					if (!container.Contains(ammoItemClass2))
					{
						this.Dictionary_0.Add(ammoItemClass2.CurrentAddress, ammoItemClass2);
					}
				}
			}
			this.Bool_0 = true;
		}
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x002BA0A0 File Offset: 0x002B82A0
	public override bool CanReload(bool withCheckByPeriod, out MagazineItemClass foundMag, out List<AmmoItemClass> ammoForInternalReload)
	{
		GClass464.Class199 @class = new GClass464.Class199();
		@class.gclass464_0 = this;
		foundMag = null;
		ammoForInternalReload = null;
		if (!base.CanReloadPreCheck(withCheckByPeriod, out @class.currentMagazine))
		{
			return false;
		}
		Weapon item = base.ShootController.Item;
		if (item.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport || (item.ReloadMode == Weapon.EReloadMode.InternalMagazine && @class.currentMagazine == null))
		{
			MagazineItemClass magazineForReload = base.GetMagazineForReload(item);
			if (magazineForReload != null)
			{
				foundMag = magazineForReload;
				this.NextReloadTime = Time.time + 0.5f;
				return base.ShootController.CanStartReload();
			}
			if (@class.currentMagazine == null)
			{
				this.BotOwner_0.WeaponManager.Selector.TryChangeWeapon(false);
				this.NextReloadTime = Time.time + 0.5f;
				return false;
			}
		}
		BotReload.PreallocatedAmmoList.Clear();
		if (!this.BotOwner_0.WeaponManager.InIdleState())
		{
			this.NextReloadTime = Time.time + 0.5f;
			return false;
		}
		this.Player.InventoryController.GetReachableItemsOfTypeNonAlloc<AmmoItemClass>(BotReload.PreallocatedAmmoList, new Predicate<AmmoItemClass>(@class.method_0));
		if (BotReload.PreallocatedAmmoList.Count > 0)
		{
			ammoForInternalReload = BotReload.PreallocatedAmmoList.ToList<AmmoItemClass>();
			this.method_4(foundMag, ammoForInternalReload);
			this.NextReloadTime = Time.time + 0.5f;
			return base.ShootController.CanStartReload();
		}
		this.BotOwner_0.WeaponManager.Selector.TryChangeWeaponCauseNoAmmo();
		this.NextReloadTime = Time.time + 0.5f;
		return false;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x001830D4 File Offset: 0x001812D4
	public override void AddAmmoToPockets(string templateId, int targetCount)
	{
		if (this.Int_0 == 1)
		{
			this.method_5(templateId, targetCount);
			return;
		}
		base.AddAmmoToPockets(templateId, targetCount);
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x002BA20C File Offset: 0x002B840C
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		if (this.Float_1 + 1.3f < Time.time && (this.BotOwner_0.Memory.GoalEnemy == null || !this.BotOwner_0.Memory.GoalEnemy.HaveSeen))
		{
			this.Float_1 = Time.time;
			if (this.Weapon.ChamberAmmoCount < this.Weapon.GetMaxMagazineCount())
			{
				this.Reload();
			}
		}
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x002BA284 File Offset: 0x002B8484
	public void method_5(string templateId, int targetCount)
	{
		GClass464.Class198 @class = new GClass464.Class198();
		@class.templateId = templateId;
		if (!this.Player.HealthController.IsAlive)
		{
			return;
		}
		InventoryController inventoryController = this.Player.InventoryController;
		Item containedItem = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.SecuredContainer).ContainedItem;
		if (containedItem == null)
		{
			return;
		}
		this.Dictionary_1.Clear();
		foreach (KeyValuePair<ItemAddress, Item> keyValuePair in this.Dictionary_0)
		{
			ItemAddress itemAddress;
			Item item;
			keyValuePair.Deconstruct(out itemAddress, out item);
			ItemAddress itemAddress2 = itemAddress;
			if (!object.Equals(item.CurrentAddress, itemAddress2))
			{
				IEnumerable<Item> allItems = containedItem.GetAllItems();
				Func<Item, bool> predicate;
				if ((predicate = @class.func_0) == null)
				{
					predicate = (@class.func_0 = new Func<Item, bool>(@class.method_0));
				}
				Item item2 = allItems.FirstOrDefault(predicate);
				GStruct154<GClass3411> value = InteractionsHandlerClass.Move(item2, itemAddress2, inventoryController, true);
				this.Dictionary_1[itemAddress2] = item2;
				inventoryController.TryRunNetworkTransaction(value, null);
			}
		}
		foreach (KeyValuePair<ItemAddress, Item> keyValuePair in this.Dictionary_1)
		{
			ItemAddress itemAddress;
			Item item;
			keyValuePair.Deconstruct(out itemAddress, out item);
			ItemAddress key = itemAddress;
			Item value2 = item;
			this.Dictionary_0[key] = value2;
		}
	}

	// Token: 0x04000F3C RID: 3900
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000F3D RID: 3901
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000F3E RID: 3902
	[NonSerialized]
	public Dictionary<ItemAddress, Item> Dictionary_0 = new Dictionary<ItemAddress, Item>();

	// Token: 0x04000F3F RID: 3903
	[NonSerialized]
	public Dictionary<ItemAddress, Item> Dictionary_1 = new Dictionary<ItemAddress, Item>();

	// Token: 0x04000F40 RID: 3904
	[NonSerialized]
	public const float Float_0 = 1.3f;

	// Token: 0x04000F41 RID: 3905
	[NonSerialized]
	public float Float_1;

	// Token: 0x02002280 RID: 8832
	[CompilerGenerated]
	public class Class198
	{
		// Token: 0x06010E6B RID: 69227 RVA: 0x0022FE18 File Offset: 0x0022E018
		public bool method_0(Item x)
		{
			return x.TemplateId == this.templateId;
		}

		// Token: 0x0400D0ED RID: 53485
		public string templateId;

		// Token: 0x0400D0EE RID: 53486
		public Func<Item, bool> func_0;
	}

	// Token: 0x02002281 RID: 8833
	[CompilerGenerated]
	public class Class199
	{
		// Token: 0x06010E6D RID: 69229 RVA: 0x006455F8 File Offset: 0x006437F8
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.gclass464_0.Player.InventoryController.Examined(ammo) && ammo.CheckAction(null).Succeeded && this.currentMagazine.CheckCompatibility(ammo);
		}

		// Token: 0x0400D0EF RID: 53487
		public GClass464 gclass464_0;

		// Token: 0x0400D0F0 RID: 53488
		public MagazineItemClass currentMagazine;
	}
}
