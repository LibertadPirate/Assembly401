using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001013 RID: 4115
public abstract class TransferItemsControllerAbstractClass
{
	// Token: 0x170012FD RID: 4861
	// (get) Token: 0x06007F67 RID: 32615 RVA: 0x001CCE3E File Offset: 0x001CB03E
	// (set) Token: 0x06007F68 RID: 32616 RVA: 0x001CCE46 File Offset: 0x001CB046
	public StashItemClass Stash { get; set; }

	// Token: 0x170012FE RID: 4862
	// (get) Token: 0x06007F69 RID: 32617 RVA: 0x001CCE4F File Offset: 0x001CB04F
	// (set) Token: 0x06007F6A RID: 32618 RVA: 0x001CCE57 File Offset: 0x001CB057
	public ETraderServiceType ServiceType { get; set; }

	// Token: 0x06007F6B RID: 32619 RVA: 0x001CCE60 File Offset: 0x001CB060
	public TransferItemsControllerAbstractClass(GameWorld gameWorld, bool isOfflineGame, ETraderServiceType serviceType)
	{
		this.GameWorld_0 = gameWorld;
		this.Bool_0 = isOfflineGame;
		this.ServiceType = serviceType;
	}

	// Token: 0x06007F6C RID: 32620 RVA: 0x00473FC0 File Offset: 0x004721C0
	public bool HasNonEmptyTransferContainer(string profileId)
	{
		TransferItemsControllerAbstractClass.Class1172 @class = new TransferItemsControllerAbstractClass.Class1172();
		@class.profileId = profileId;
		StashItemClass stashItemClass = this.List_0.FirstOrDefault(new Func<StashItemClass, bool>(@class.method_0));
		return stashItemClass != null && stashItemClass.Grid.Items.Any<Item>();
	}

	// Token: 0x06007F6D RID: 32621 RVA: 0x00474008 File Offset: 0x00472208
	public void InitTransferContainer(StashItemClass newContainer, string name)
	{
		string id = newContainer.Id;
		if (!this.HasNonEmptyTransferContainer(id))
		{
			this.List_0.Add(newContainer);
			TraderControllerClass key = new TraderControllerClass(newContainer, id, name, false, EOwnerType.Profile);
			this.GameWorld_0.ItemOwners.Add(key, new GameWorld.GStruct162
			{
				DoNotPerformPickUpValidation = true
			});
			return;
		}
		StashItemClass orAddTransferContainer = this.GetOrAddTransferContainer(id);
		StashGridClass grid = orAddTransferContainer.Grid;
		StashGridClass grid2 = newContainer.Grid;
		TraderControllerClass itemController = (TraderControllerClass)orAddTransferContainer.Owner;
		while (newContainer.Grid.Items.Any<Item>())
		{
			Item item = grid2.Items.First<Item>();
			LocationInGrid itemLocation = grid2.GetItemLocation(item);
			GClass3393 to = grid.CreateItemAddress(itemLocation);
			GStruct154<GClass3411> gstruct = InteractionsHandlerClass.Move(item, to, itemController, false);
			if (gstruct.Failed)
			{
				throw new Exception(gstruct.Error.ToString());
			}
		}
	}

	// Token: 0x06007F6E RID: 32622 RVA: 0x004740E4 File Offset: 0x004722E4
	public void InitPlayerStash(Player player)
	{
		StashItemClass orAddTransferContainer = this.GetOrAddTransferContainer(player.ProfileId);
		if (orAddTransferContainer.Grid.ItemCollection.Any<KeyValuePair<Item, LocationInGrid>>())
		{
			orAddTransferContainer.Grid.RemoveAll();
		}
		StashGridClass[] array = new StashGridClass[this.Stash.Grids.Length + 1];
		this.Stash.Grids.CopyTo(array, 0);
		array[array.Length - 1] = new StashGridClass(player.ProfileId, 10, 10, true, false, Array.Empty<ItemFilter>(), this.Stash, -1);
		this.Stash.Grids = array;
	}

	// Token: 0x06007F6F RID: 32623 RVA: 0x00474174 File Offset: 0x00472374
	public StashItemClass GetOrAddTransferContainer(string profileId)
	{
		TransferItemsControllerAbstractClass.Class1173 @class = new TransferItemsControllerAbstractClass.Class1173();
		@class.profileId = profileId;
		StashItemClass stashItemClass = this.List_0.FirstOrDefault(new Func<StashItemClass, bool>(@class.method_0));
		if (stashItemClass != null)
		{
			XYCellSizeStruct xycellSizeStruct = this.method_0(@class.profileId);
			if (stashItemClass.Grid.GridWidth != xycellSizeStruct.X || stashItemClass.Grid.GridHeight != xycellSizeStruct.Y)
			{
				stashItemClass.Grid.ClampSize(xycellSizeStruct.X, xycellSizeStruct.Y, true);
			}
			return stashItemClass;
		}
		StashItemClass stashItemClass2 = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(@class.profileId);
		string id = stashItemClass2.Grid.ID;
		XYCellSizeStruct xycellSizeStruct2 = this.method_0(@class.profileId);
		StashGridClass stashGridClass = new StashGridClass(id, xycellSizeStruct2.X, xycellSizeStruct2.Y, false, false, Array.Empty<ItemFilter>(), stashItemClass2, -1);
		stashItemClass2.Grids = new StashGridClass[]
		{
			stashGridClass
		};
		TraderControllerClass key = new TraderControllerClass(stashItemClass2, "656f0f98d80a697f855d34b1", "BTR", false, EOwnerType.Profile);
		this.GameWorld_0.ItemOwners.Add(key, new GameWorld.GStruct162
		{
			DoNotPerformPickUpValidation = true
		});
		this.List_0.Add(stashItemClass2);
		return stashItemClass2;
	}

	// Token: 0x06007F70 RID: 32624 RVA: 0x0047429C File Offset: 0x0047249C
	public XYCellSizeStruct method_0(string profileId)
	{
		Player alivePlayerByProfileID = this.GameWorld_0.GetAlivePlayerByProfileID(profileId);
		if (alivePlayerByProfileID == null)
		{
			Debug.LogError("Cant find player with id " + profileId);
			return new XYCellSizeStruct(0, 0);
		}
		Vector3 gridSize = this.GetGridSize(alivePlayerByProfileID.Profile);
		return new XYCellSizeStruct((int)gridSize.x, (int)gridSize.y);
	}

	// Token: 0x06007F71 RID: 32625 RVA: 0x004742F8 File Offset: 0x004724F8
	public void InitItemControllerServer(MongoID traderId, string name)
	{
		this.Stash = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(new MongoID?(traderId));
		this.Stash.Grids = Array.Empty<StashGridClass>();
		this.TraderControllerClass = new TraderControllerClass(this.Stash, name + " Extraction Controller", name, false, EOwnerType.Profile);
		this.GameWorld_0.ItemOwners.Add(this.TraderControllerClass, new GameWorld.GStruct162
		{
			DoNotPerformPickUpValidation = true
		});
	}

	// Token: 0x06007F72 RID: 32626 RVA: 0x00474374 File Offset: 0x00472574
	public void MoveItemsFromTempStashToTransferStash(Player player)
	{
		TransferItemsControllerAbstractClass.Class1174 @class = new TransferItemsControllerAbstractClass.Class1174();
		@class.player = player;
		if (!this.Bool_0)
		{
			return;
		}
		StashItemClass stashItemClass = this.List_0.FirstOrDefault(new Func<StashItemClass, bool>(@class.method_0));
		StashGridClass stashGridClass = this.Stash.Grids.FirstOrDefault(new Func<StashGridClass, bool>(@class.method_1));
		if (stashItemClass != null && stashGridClass != null)
		{
			foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in stashItemClass.Grids[0].ItemCollection.ToList<KeyValuePair<Item, LocationInGrid>>())
			{
				Item item;
				LocationInGrid locationInGrid;
				keyValuePair.Deconstruct(out item, out locationInGrid);
				Item item2 = item;
				GClass3393 to = stashGridClass.FindLocationForItem(item2);
				InteractionsHandlerClass.Move(item2, to, this.TraderControllerClass, false);
			}
			return;
		}
		Debug.LogError(string.Format("tempGrid is null: {0} transferGrid is null: {1}", stashItemClass == null, stashGridClass == null));
	}

	// Token: 0x06007F73 RID: 32627 RVA: 0x0047446C File Offset: 0x0047266C
	public bool method_1(string profileId, out StashItemClass playerContainer)
	{
		TransferItemsControllerAbstractClass.Class1175 @class = new TransferItemsControllerAbstractClass.Class1175();
		@class.profileId = profileId;
		playerContainer = this.List_0.FirstOrDefault(new Func<StashItemClass, bool>(@class.method_0));
		if (playerContainer == null)
		{
			Debug.LogError("playerGrid is null for profile: " + @class.profileId);
			return false;
		}
		return true;
	}

	// Token: 0x06007F74 RID: 32628 RVA: 0x004744BC File Offset: 0x004726BC
	public int method_2(StashItemClass stashContainer, ETraderServiceType traderServiceType, float deliveryPrice, float modDeliveryCost)
	{
		StashGridClass grid = stashContainer.Grid;
		int num = 0;
		GClass3120 itemCollection = grid.ItemCollection;
		if (itemCollection.IsNullOrEmpty<KeyValuePair<Item, LocationInGrid>>())
		{
			return num;
		}
		HandbookClass instance = Singleton<HandbookClass>.Instance;
		this.List_1.Clear();
		IEnumerable<Item> allItemsFromGridItemCollectionNonAlloc = grid.ItemCollection.GetAllItemsFromGridItemCollectionNonAlloc(this.List_1);
		int num2 = 0;
		foreach (KeyValuePair<Item, LocationInGrid> keyValuePair in itemCollection)
		{
			Item item;
			LocationInGrid locationInGrid;
			keyValuePair.Deconstruct(out item, out locationInGrid);
			XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
			num2 += xycellSizeStruct.X * xycellSizeStruct.Y;
		}
		foreach (Item item2 in allItemsFromGridItemCollectionNonAlloc)
		{
			double basePrice = instance.GetBasePrice(item2.TemplateId);
			if (basePrice != 0.0)
			{
				double num3 = basePrice * (double)item2.StackObjectsCount;
				num += (int)num3;
			}
		}
		int basePrice2 = (int)(deliveryPrice * (float)num2 + (float)num * modDeliveryCost);
		return this.CalculateServicePrice(stashContainer.Id, traderServiceType, basePrice2);
	}

	// Token: 0x06007F75 RID: 32629
	public abstract Vector3 GetGridSize(Profile profile);

	// Token: 0x06007F76 RID: 32630
	public abstract int GetGridItemsPrice(StashItemClass stashContainer);

	// Token: 0x06007F77 RID: 32631
	public abstract double GetDeliveryPriceForProfile(string profileId);

	// Token: 0x06007F78 RID: 32632
	public abstract int CalculateServicePrice(string profileId, ETraderServiceType serviceType, int basePrice);

	// Token: 0x04006BCF RID: 27599
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x04006BD0 RID: 27600
	[NonSerialized]
	public List<StashItemClass> List_0 = new List<StashItemClass>();

	// Token: 0x04006BD1 RID: 27601
	[NonSerialized]
	public List<Item> List_1 = new List<Item>();

	// Token: 0x04006BD2 RID: 27602
	[CompilerGenerated]
	[NonSerialized]
	public StashItemClass StashItemClass;

	// Token: 0x04006BD3 RID: 27603
	[CompilerGenerated]
	[NonSerialized]
	public ETraderServiceType EtraderServiceType_0;

	// Token: 0x04006BD4 RID: 27604
	public Action OnCautionState;

	// Token: 0x04006BD5 RID: 27605
	[NonSerialized]
	public GameWorld GameWorld_0;

	// Token: 0x04006BD6 RID: 27606
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0200295B RID: 10587
	[CompilerGenerated]
	public class Class1172
	{
		// Token: 0x06012293 RID: 74387 RVA: 0x0023D849 File Offset: 0x0023BA49
		public bool method_0(StashItemClass container)
		{
			return container.Id == this.profileId;
		}

		// Token: 0x0400ECE7 RID: 60647
		public string profileId;
	}

	// Token: 0x0200295C RID: 10588
	[CompilerGenerated]
	public class Class1173
	{
		// Token: 0x06012295 RID: 74389 RVA: 0x0023D864 File Offset: 0x0023BA64
		public bool method_0(StashItemClass container)
		{
			return container.Id == this.profileId;
		}

		// Token: 0x0400ECE8 RID: 60648
		public string profileId;
	}

	// Token: 0x0200295D RID: 10589
	[CompilerGenerated]
	public class Class1174
	{
		// Token: 0x06012297 RID: 74391 RVA: 0x0023D87F File Offset: 0x0023BA7F
		public bool method_0(StashItemClass grid)
		{
			return grid.Id == this.player.ProfileId;
		}

		// Token: 0x06012298 RID: 74392 RVA: 0x0023D897 File Offset: 0x0023BA97
		public bool method_1(StashGridClass grid)
		{
			return grid.ID == this.player.ProfileId;
		}

		// Token: 0x0400ECE9 RID: 60649
		public Player player;
	}

	// Token: 0x0200295E RID: 10590
	[CompilerGenerated]
	public class Class1175
	{
		// Token: 0x0601229A RID: 74394 RVA: 0x0023D8B7 File Offset: 0x0023BAB7
		public bool method_0(StashItemClass grid)
		{
			return grid.Id == this.profileId;
		}

		// Token: 0x0400ECEA RID: 60650
		public string profileId;
	}
}
