using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200044C RID: 1100
public class BotItemTaker : GClass429
{
	// Token: 0x14000048 RID: 72
	// (add) Token: 0x060023B3 RID: 9139 RVA: 0x003060B4 File Offset: 0x003042B4
	// (remove) Token: 0x060023B4 RID: 9140 RVA: 0x003060EC File Offset: 0x003042EC
	public event Action<Item, IPlayer> OnItemTaken;

	// Token: 0x170005C5 RID: 1477
	// (get) Token: 0x060023B5 RID: 9141 RVA: 0x0018EAF9 File Offset: 0x0018CCF9
	public BotGlobalsMindSettings BotGlobalsMindSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Mind;
		}
	}

	// Token: 0x060023B6 RID: 9142 RVA: 0x0018EB10 File Offset: 0x0018CD10
	public BotItemTaker(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023B7 RID: 9143 RVA: 0x00306124 File Offset: 0x00304324
	public void Activate()
	{
		if (this.BotGlobalsMindSettings_0.CAN_TAKE_ITEMS)
		{
			this.CanPickUpMeds = true;
			this.CanPickUpWeapons = true;
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance != null)
			{
				GameWorld gameWorld = instance;
				gameWorld.OnThrowItem = (BotEventHandler.GDelegate15)Delegate.Combine(gameWorld.OnThrowItem, new BotEventHandler.GDelegate15(this.method_12));
				GameWorld gameWorld2 = instance;
				gameWorld2.OnTakeItem = (BotEventHandler.GDelegate16)Delegate.Combine(gameWorld2.OnTakeItem, new BotEventHandler.GDelegate16(this.method_3));
			}
		}
	}

	// Token: 0x060023B8 RID: 9144 RVA: 0x0018EB2F File Offset: 0x0018CD2F
	public bool HaveItemToTake()
	{
		return this.BotGlobalsMindSettings_0.CAN_TAKE_ITEMS && this.ItemToTake != null && this.ThrownItems.Contains(this.ItemToTake);
	}

	// Token: 0x060023B9 RID: 9145 RVA: 0x003061A0 File Offset: 0x003043A0
	public void ManualUpdate()
	{
		if (!this.HaveItemToTake())
		{
			this.RefreshClosestItems();
			return;
		}
		if (this.IsCome)
		{
			this.method_4();
			return;
		}
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.method_6(this.ItemToTake.transform.position);
	}

	// Token: 0x060023BA RID: 9146 RVA: 0x003061F4 File Offset: 0x003043F4
	public void RefreshClosestItems()
	{
		if (this.NextRefreshTime < Time.time)
		{
			this.NextRefreshTime = Time.time + 2f;
			this.IsCome = false;
			float num = float.MaxValue;
			LootItem itemToTake = null;
			foreach (LootItem lootItem in this.ThrownItems)
			{
				if (!lootItem.IsPhysicsOn && this.method_8(lootItem.transform.position) && this.method_11(lootItem) && !this.method_2(lootItem))
				{
					float sqrMagnitude = (lootItem.transform.position - this.BotOwner_0.Position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						itemToTake = lootItem;
					}
				}
			}
			this.ItemToTake = itemToTake;
			if (this.ItemToTake != null && this.method_0(this.ItemToTake.Item) == null)
			{
				this.ItemToTake = null;
				this.NextRefreshTime = Time.time + 60f;
			}
		}
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x00306310 File Offset: 0x00304510
	public ItemAddress method_0(Item item)
	{
		InventoryController inventoryController = this.BotOwner_0.GetPlayer.InventoryController;
		ItemAddress itemAddress = inventoryController.FindSlotToPickUp(item);
		if (itemAddress == null && !(item is Weapon))
		{
			itemAddress = inventoryController.FindGridToPickUp(item);
		}
		return itemAddress;
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x0030634C File Offset: 0x0030454C
	public void method_1(Player owner, IRaiseEvents possibleAction, Item rootItem, IPlayer lootItemLastOwner)
	{
		BotItemTaker.Class264 @class = new BotItemTaker.Class264();
		@class.possibleAction = possibleAction;
		@class.lootItemLastOwner = lootItemLastOwner;
		@class.owner = owner;
		@class.rootItem = rootItem;
		@class.botItemTaker_0 = this;
		@class.owner.CurrentManagedState.Pickup(true, new Action(@class.method_0));
	}

	// Token: 0x060023BD RID: 9149 RVA: 0x003063A0 File Offset: 0x003045A0
	public bool method_2(LootItem throwedItem)
	{
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner.Id != this.BotOwner_0.Id && botOwner.ItemTaker.ItemToTake == throwedItem)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060023BE RID: 9150 RVA: 0x0018EB61 File Offset: 0x0018CD61
	public void method_3(LootItem item)
	{
		this.PreThrownItems.Remove(item);
		this.ThrownItems.Remove(item);
		this.RefreshClosestItems();
	}

	// Token: 0x060023BF RID: 9151 RVA: 0x00306404 File Offset: 0x00304604
	public void method_4()
	{
		if (this.TimeToTake < Time.time)
		{
			this.method_5(this.ItemToTake);
			return;
		}
		Vector3 vector = this.ItemToTake.transform.position - this.BotOwner_0.Position;
		if (GClass369.SDistHorizontal(vector) > 0.0225f)
		{
			vector = GClass855.NormalizeFastSelf(vector);
			if (vector.y > 0f)
			{
				vector.y = -0.01f;
				vector = GClass855.NormalizeFastSelf(vector);
			}
			this.BotOwner_0.Steering.LookToDirection(vector);
		}
	}

	// Token: 0x060023C0 RID: 9152 RVA: 0x0018EB83 File Offset: 0x0018CD83
	public void method_5(LootItem itemToTake)
	{
		if (this.NextTimeToTake < Time.time)
		{
			this.method_9(itemToTake);
			this.NextTimeToTake = Time.time + 2f;
		}
	}

	// Token: 0x060023C1 RID: 9153 RVA: 0x00306494 File Offset: 0x00304694
	public void method_6(Vector3 position)
	{
		if (Time.time > this.PrevDirUpdateTime + 2f)
		{
			this.Dir = position - this.BotOwner_0.Position;
			this.PrevDirUpdateTime = Time.time;
		}
		float sqrMagnitude = this.Dir.sqrMagnitude;
		this.IsCome = (sqrMagnitude < 2.25f);
		if (this.IsCome)
		{
			this.TimeToTake = Time.time + 1.5f;
			return;
		}
		Vector3 a = GClass855.NormalizeFastSelf(this.Dir);
		Vector3 vector = position - a * 1f;
		if (this.BotOwner_0.GoToPoint(vector, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
		{
			this.method_7(this.ItemToTake);
			return;
		}
		if (!this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			this.method_7(this.ItemToTake);
			return;
		}
		if (this.BotOwner_0.Mover.TargetPoint != null && (this.BotOwner_0.Mover.TargetPoint.Value - vector).magnitude > 0.75f)
		{
			this.method_7(this.ItemToTake);
		}
	}

	// Token: 0x060023C2 RID: 9154 RVA: 0x0018EBAA File Offset: 0x0018CDAA
	public void method_7(LootItem item)
	{
		this.ThrownItems.Remove(item);
		this.ItemToTake = null;
	}

	// Token: 0x060023C3 RID: 9155 RVA: 0x003065C4 File Offset: 0x003047C4
	public bool method_8(Vector3 transformPosition)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		return NavMesh.CalculatePath(this.BotOwner_0.Position, transformPosition, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete;
	}

	// Token: 0x060023C4 RID: 9156 RVA: 0x003065F8 File Offset: 0x003047F8
	public void method_9(LootItem item)
	{
		Item rootItem = item.ItemOwner.RootItem;
		Player getPlayer = this.BotOwner_0.GetPlayer;
		InventoryController inventoryController = getPlayer.InventoryController;
		if (this.method_0(this.ItemToTake.Item) == null)
		{
			this.ItemToTake = null;
			return;
		}
		IPlayer lastOwner = item.LastOwner;
		if (rootItem is InventoryEquipment)
		{
			this.ItemToTake = null;
			return;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Patrol.PICKUP_ITEMS_TO_BACKPACK_OR_CONTAINER)
		{
			GStruct154<GInterface424> gstruct = InteractionsHandlerClass.QuickFindAppropriatePlace(item.Item, inventoryController, inventoryController.Inventory.Equipment.ToEnumerable<InventoryEquipment>(), InteractionsHandlerClass.EMoveItemOrder.PickUp, true);
			if (gstruct.Succeeded)
			{
				this.method_1(getPlayer, gstruct.Value, rootItem, lastOwner);
			}
			return;
		}
		if (this.method_10(EquipmentSlot.Backpack, item))
		{
			return;
		}
		this.method_10(EquipmentSlot.SecuredContainer, item);
	}

	// Token: 0x060023C5 RID: 9157 RVA: 0x003066C4 File Offset: 0x003048C4
	public bool method_10(EquipmentSlot slot, LootItem item)
	{
		Item rootItem = item.ItemOwner.RootItem;
		Player getPlayer = this.BotOwner_0.GetPlayer;
		InventoryController inventoryController = getPlayer.InventoryController;
		IPlayer lastOwner = item.LastOwner;
		SearchableItemItemClass searchableItemItemClass = this.BotOwner_0.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(slot).ContainedItem as SearchableItemItemClass;
		if (searchableItemItemClass == null)
		{
			return false;
		}
		StashGridClass stashGridClass = searchableItemItemClass.Grids.FirstOrDefault<StashGridClass>();
		if (stashGridClass == null)
		{
			return false;
		}
		GClass3393 gclass = stashGridClass.FindLocationForItem(item.Item);
		if (gclass != null)
		{
			GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(item.Item, gclass, inventoryController, true);
			this.method_1(getPlayer, gstruct.Value, rootItem, lastOwner);
			return true;
		}
		return false;
	}

	// Token: 0x060023C6 RID: 9158 RVA: 0x00306774 File Offset: 0x00304974
	public bool method_11(LootItem thrownItem)
	{
		InventoryController inventoryController = this.BotOwner_0.GetPlayer.InventoryController;
		return InteractionsHandlerClass.QuickFindAppropriatePlace(thrownItem.Item, inventoryController, inventoryController.Inventory.Equipment.ToEnumerable<InventoryEquipment>(), InteractionsHandlerClass.EMoveItemOrder.PickUp, true).Succeeded;
	}

	// Token: 0x060023C7 RID: 9159 RVA: 0x003067BC File Offset: 0x003049BC
	public void method_12(LootItem item)
	{
		BotItemTaker.Class265 @class = new BotItemTaker.Class265();
		@class.botItemTaker_0 = this;
		@class.item = item;
		if (@class.item.LastOwner == this.BotOwner_0.GetPlayer)
		{
			return;
		}
		if (!this.CanPickUpMeds && !this.CanPickUpWeapons && !this.BotOwner_0.Settings.FileSettings.Mind.CAN_TAKE_ANY_ITEM)
		{
			return;
		}
		bool flag = @class.item.Item is MedsItemClass;
		bool flag2 = @class.item.Item is Weapon;
		if ((!flag || !this.CanPickUpMeds) && (!flag2 || !this.CanPickUpWeapons) && !this.BotOwner_0.Settings.FileSettings.Mind.CAN_TAKE_ANY_ITEM)
		{
			return;
		}
		this.PreThrownItems.Add(@class.item);
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 1f, new Action(@class.method_0));
	}

	// Token: 0x060023C8 RID: 9160 RVA: 0x003068B8 File Offset: 0x00304AB8
	public void Dispose()
	{
		GameWorld instance = Singleton<GameWorld>.Instance;
		this.ItemToTake = null;
		if (instance != null)
		{
			GameWorld gameWorld = instance;
			gameWorld.OnThrowItem = (BotEventHandler.GDelegate15)Delegate.Remove(gameWorld.OnThrowItem, new BotEventHandler.GDelegate15(this.method_12));
			GameWorld gameWorld2 = instance;
			gameWorld2.OnTakeItem = (BotEventHandler.GDelegate16)Delegate.Remove(gameWorld2.OnTakeItem, new BotEventHandler.GDelegate16(this.method_3));
		}
	}

	// Token: 0x04001942 RID: 6466
	[NonSerialized]
	public const float DIST_TO_TAKE = 1.5f;

	// Token: 0x04001943 RID: 6467
	[NonSerialized]
	public const float LOOK_PERIOD = 1.5f;

	// Token: 0x04001944 RID: 6468
	[NonSerialized]
	public const float PERIOD_REFRESH_IF_NO_PLACE = 60f;

	// Token: 0x04001945 RID: 6469
	[NonSerialized]
	public const float SDIST_TO_TAKE = 2.25f;

	// Token: 0x04001946 RID: 6470
	[NonSerialized]
	public HashSet<LootItem> ThrownItems = new HashSet<LootItem>();

	// Token: 0x04001947 RID: 6471
	[NonSerialized]
	public HashSet<LootItem> PreThrownItems = new HashSet<LootItem>();

	// Token: 0x04001948 RID: 6472
	[NonSerialized]
	public LootItem ItemToTake;

	// Token: 0x04001949 RID: 6473
	[NonSerialized]
	public bool IsCome;

	// Token: 0x0400194A RID: 6474
	[NonSerialized]
	public float TimeToTake;

	// Token: 0x0400194B RID: 6475
	[NonSerialized]
	public float NextTimeToTake;

	// Token: 0x0400194C RID: 6476
	[NonSerialized]
	public float NextRefreshTime;

	// Token: 0x0400194D RID: 6477
	[NonSerialized]
	public bool CanPickUpMeds;

	// Token: 0x0400194E RID: 6478
	[NonSerialized]
	public bool CanPickUpWeapons;

	// Token: 0x0400194F RID: 6479
	[NonSerialized]
	public Vector3 Dir;

	// Token: 0x04001950 RID: 6480
	[NonSerialized]
	public float PrevDirUpdateTime;

	// Token: 0x04001951 RID: 6481
	[NonSerialized]
	public const float DIR_UPDATE_PERIOD = 2f;

	// Token: 0x020022D0 RID: 8912
	[CompilerGenerated]
	public class Class264
	{
		// Token: 0x06010F20 RID: 69408 RVA: 0x00646854 File Offset: 0x00644A54
		public void method_0()
		{
			if (this.possibleAction is GClass3411 && this.lootItemLastOwner != null && this.lootItemLastOwner.ProfileId != this.owner.ProfileId)
			{
				MagazineItemClass magazineItemClass = this.rootItem as MagazineItemClass;
				if (magazineItemClass != null)
				{
					this.owner.InventoryController.StrictCheckMagazine(magazineItemClass, false, 0, false, true);
				}
				GClass3248 gclass = this.rootItem as GClass3248;
				if (gclass != null)
				{
					foreach (MagazineItemClass magazine in gclass.GetAllItemsFromCollection().OfType<MagazineItemClass>())
					{
						this.owner.InventoryController.StrictCheckMagazine(magazine, false, 0, false, true);
					}
				}
				this.botItemTaker_0.BotOwner_0.AITaskManager.RegisterDelayedTask(this.botItemTaker_0.BotOwner_0, 0.5f, new Action(this.botItemTaker_0.BotOwner_0.Medecine.RefreshCurMeds));
				TraderControllerClass inventoryController = this.owner.InventoryController;
				IRaiseEvents operationResult = this.possibleAction;
				Callback callback;
				if ((callback = this.callback_0) == null)
				{
					callback = (this.callback_0 = new Callback(this.method_1));
				}
				inventoryController.RunNetworkTransaction(operationResult, callback);
			}
		}

		// Token: 0x06010F21 RID: 69409 RVA: 0x0064699C File Offset: 0x00644B9C
		public void method_1(IResult result)
		{
			if (result.Succeed)
			{
				this.owner.UpdateInteractionCast();
				Action<Item, IPlayer> onItemTaken = this.botItemTaker_0.OnItemTaken;
				if (onItemTaken != null)
				{
					onItemTaken(this.rootItem, this.lootItemLastOwner);
				}
			}
			this.owner.CurrentManagedState.Pickup(false, null);
		}

		// Token: 0x0400D1BB RID: 53691
		public IRaiseEvents possibleAction;

		// Token: 0x0400D1BC RID: 53692
		public IPlayer lootItemLastOwner;

		// Token: 0x0400D1BD RID: 53693
		public Player owner;

		// Token: 0x0400D1BE RID: 53694
		public Item rootItem;

		// Token: 0x0400D1BF RID: 53695
		public BotItemTaker botItemTaker_0;

		// Token: 0x0400D1C0 RID: 53696
		public Callback callback_0;
	}

	// Token: 0x020022D1 RID: 8913
	[CompilerGenerated]
	public class Class265
	{
		// Token: 0x06010F23 RID: 69411 RVA: 0x006469F0 File Offset: 0x00644BF0
		public void method_0()
		{
			if (this.botItemTaker_0.PreThrownItems.Contains(this.item))
			{
				this.botItemTaker_0.PreThrownItems.Remove(this.item);
				if ((this.item.transform.position - this.botItemTaker_0.BotOwner_0.Position).magnitude < this.botItemTaker_0.BotGlobalsMindSettings_0.THROW_DIST_TO_SEE)
				{
					this.botItemTaker_0.ThrownItems.Add(this.item);
				}
			}
		}

		// Token: 0x0400D1C1 RID: 53697
		public BotItemTaker botItemTaker_0;

		// Token: 0x0400D1C2 RID: 53698
		public LootItem item;
	}
}
