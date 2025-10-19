using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001428 RID: 5160
	public class HideoutAreaStashController
	{
		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x0600A59E RID: 42398 RVA: 0x001E5EC4 File Offset: 0x001E40C4
		public Dictionary<Item, PlayerModelLoader> LoadedInventoryEquipment
		{
			get
			{
				return this.InventoryEquipmentStashLoader.LoadedPlayerModels;
			}
		}

		// Token: 0x0600A59F RID: 42399 RVA: 0x004F20E4 File Offset: 0x004F02E4
		public void Init([CanBeNull] HideoutArea hideoutArea, InventoryController inventoryController, CompoundItem areaStash, float gridStep, [CanBeNull] Dictionary<string, StashItemModelSpawnPoint> spawnPoints = null, [CanBeNull] Dictionary<string, MongoID> mannequinPoses = null)
		{
			CancellationTokenSource cancellationToken = this.CancellationToken;
			if (cancellationToken != null)
			{
				cancellationToken.Cancel(false);
			}
			this.CancellationToken = new CancellationTokenSource();
			this.CancellationToken.Token.Register(new Action(this.method_0));
			this.GridStep = gridStep;
			this.Area = hideoutArea;
			this.AreaType = ((this.Area != null) ? this.Area.AreaTemplate.Type : EAreaType.NotSet);
			this.StashObjectsSpawnPoints = ((!(this.Area != null) || spawnPoints != null) ? spawnPoints : this.Area.CurrentLevel.StashObjectsSpawnPoints);
			this.InventoryController = inventoryController;
			this.AreaStash = areaStash;
			this.MannequinPoses = mannequinPoses;
			if (this.InventoryController != null)
			{
				this.InventoryController.RemoveItemEvent += this.method_5;
				this.InventoryController.AddItemEvent += this.method_4;
				Inventory inventory = this.InventoryController.Inventory;
				inventory.OnAreaStashUpdate = (Action<EAreaType, CompoundItem>)Delegate.Combine(inventory.OnAreaStashUpdate, new Action<EAreaType, CompoundItem>(this.method_1));
			}
			if (this.Area != null)
			{
				this.Area.Data.LevelUpdated.Subscribe(new Action<bool>(this.method_9));
			}
			this.UpdateStash(false).HandleExceptions();
		}

		// Token: 0x0600A5A0 RID: 42400 RVA: 0x004F2244 File Offset: 0x004F0444
		public void method_0()
		{
			if (this.InventoryController == null)
			{
				return;
			}
			this.InventoryController.RemoveItemEvent -= this.method_5;
			this.InventoryController.AddItemEvent -= this.method_4;
			Inventory inventory = this.InventoryController.Inventory;
			inventory.OnAreaStashUpdate = (Action<EAreaType, CompoundItem>)Delegate.Remove(inventory.OnAreaStashUpdate, new Action<EAreaType, CompoundItem>(this.method_1));
		}

		// Token: 0x0600A5A1 RID: 42401 RVA: 0x001E5ED1 File Offset: 0x001E40D1
		public void SetStash(CompoundItem stash)
		{
			this.AreaStash = stash;
		}

		// Token: 0x0600A5A2 RID: 42402 RVA: 0x001E5EDA File Offset: 0x001E40DA
		public void SetMannequinPoses(Dictionary<string, MongoID> mannequinPoses)
		{
			this.MannequinPoses = mannequinPoses;
		}

		// Token: 0x0600A5A3 RID: 42403 RVA: 0x004F22B4 File Offset: 0x004F04B4
		public void method_1(EAreaType areaType, CompoundItem stash)
		{
			if (areaType != this.AreaType)
			{
				return;
			}
			if (this.Area != null)
			{
				this.StashObjectsSpawnPoints = this.Area.CurrentLevel.StashObjectsSpawnPoints;
			}
			this.AreaStash = stash;
			this.UpdateStash(false).HandleExceptions();
		}

		// Token: 0x0600A5A4 RID: 42404 RVA: 0x004F2304 File Offset: 0x004F0504
		public Task UpdateStash(bool clearCache = false)
		{
			HideoutAreaStashController.Struct682 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutAreaStashController_0 = this;
			@struct.clearCache = clearCache;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreaStashController.Struct682>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A5A5 RID: 42405 RVA: 0x004F2350 File Offset: 0x004F0550
		public virtual Task<bool> ProcessSpawnOperation(Dictionary<string, StashItemModelSpawnPoint> spawnPoints, CancellationTokenSource updateCancellationToken)
		{
			HideoutAreaStashController.Struct680 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.hideoutAreaStashController_0 = this;
			@struct.spawnPoints = spawnPoints;
			@struct.updateCancellationToken = updateCancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreaStashController.Struct680>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A5A6 RID: 42406 RVA: 0x004F23A4 File Offset: 0x004F05A4
		public Task method_2(CancellationTokenSource updateCancellationToken, Item item)
		{
			HideoutAreaStashController.Struct679 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutAreaStashController_0 = this;
			@struct.updateCancellationToken = updateCancellationToken;
			@struct.item = item;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreaStashController.Struct679>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A5A7 RID: 42407 RVA: 0x001E5EE3 File Offset: 0x001E40E3
		public bool method_3(IReadOnlyDictionary<string, StashItemModelSpawnPoint> spawnPoints, EFT.InventoryLogic.IContainer container, out StashItemModelSpawnPoint spawnPoint)
		{
			if (spawnPoints.TryGetValue(container.ID, out spawnPoint))
			{
				return true;
			}
			Debug.LogWarning("old containers dict does have spawn point with id " + container.ID);
			return false;
		}

		// Token: 0x0600A5A8 RID: 42408 RVA: 0x001E5F0C File Offset: 0x001E410C
		public void method_4(GEventArgs2 addInfo)
		{
			if (addInfo.Status != CommandStatus.Succeed || this.AreaStash == null)
			{
				return;
			}
			if (!HideoutAreaStashController.IsContainerOfItemIsLocalStash(addInfo.To.Container, this.AreaStash))
			{
				return;
			}
			this.UpdateStash(true).HandleExceptions();
		}

		// Token: 0x0600A5A9 RID: 42409 RVA: 0x004F23F8 File Offset: 0x004F05F8
		public void method_5(GEventArgs3 removeInfo)
		{
			if (removeInfo.Status != CommandStatus.Succeed || this.AreaStash == null)
			{
				return;
			}
			if (!HideoutAreaStashController.IsContainerOfItemIsLocalStash(removeInfo.From.Container, this.AreaStash))
			{
				return;
			}
			InventoryController inventoryController = this.InventoryController;
			if (inventoryController != null)
			{
				Inventory inventory = inventoryController.Inventory;
				if (inventory != null)
				{
					inventory.FavoriteItemsStorage.RemoveItemFromFavorites(removeInfo.Item);
				}
			}
			this.UpdateStash(false).HandleExceptions();
		}

		// Token: 0x0600A5AA RID: 42410 RVA: 0x004F2464 File Offset: 0x004F0664
		public bool method_6(Item item, out StashItemModel itemModel)
		{
			itemModel = null;
			int itemHash = GClass928.GetItemHash(item);
			StashItemModel stashItemModel;
			if (!this.TransferredItems.TryGetValue(itemHash, out stashItemModel))
			{
				return false;
			}
			this.TransferredItems.Remove(itemHash);
			itemModel = stashItemModel;
			return true;
		}

		// Token: 0x0600A5AB RID: 42411 RVA: 0x004F24A0 File Offset: 0x004F06A0
		public Task<StashItemModel> SpawnNewItem(Item item, CancellationTokenSource updateCancellationToken)
		{
			HideoutAreaStashController.Struct681 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<StashItemModel>.Create();
			@struct.hideoutAreaStashController_0 = this;
			@struct.item = item;
			@struct.updateCancellationToken = updateCancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutAreaStashController.Struct681>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A5AC RID: 42412 RVA: 0x001E5F45 File Offset: 0x001E4145
		public void method_7(StashItemModel model)
		{
			if (model == null)
			{
				Debug.LogError("Can't despawn model");
				return;
			}
			model.Dispose();
		}

		// Token: 0x0600A5AD RID: 42413 RVA: 0x004F24F4 File Offset: 0x004F06F4
		public void PositionGameObject(StashItemModel model, LocationInGrid locationInGrid, StashItemModelSpawnPoint spawnPoint)
		{
			model.SetRotation(locationInGrid.r);
			model.transform.SetParent(spawnPoint.transform, false);
			spawnPoint.AddItem(model);
			float x = this.GridStep * (float)locationInGrid.x;
			float y = this.GridStep * (float)(-(float)locationInGrid.y);
			Vector3 localPosition = new Vector3(x, y, 0f);
			model.transform.localPosition = localPosition;
			model.gameObject.SetActive(true);
		}

		// Token: 0x0600A5AE RID: 42414 RVA: 0x004F256C File Offset: 0x004F076C
		public void method_8(GameObject itemGameObject)
		{
			ModPlacer component = itemGameObject.GetComponent<ModPlacer>();
			if (component != null)
			{
				component.enabled = false;
			}
			Animator[] componentsInChildren = itemGameObject.GetComponentsInChildren<Animator>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
		}

		// Token: 0x0600A5AF RID: 42415 RVA: 0x004F25B0 File Offset: 0x004F07B0
		public static bool IsContainerOfItemIsLocalStash(EFT.InventoryLogic.IContainer container, CompoundItem stash)
		{
			HideoutAreaStashController.Class1986 @class = new HideoutAreaStashController.Class1986();
			@class.stash = stash;
			return container.ParentItem.GetAllParentItemsAndSelf(false).Any(new Func<Item, bool>(@class.method_0));
		}

		// Token: 0x0600A5B0 RID: 42416 RVA: 0x004F25E8 File Offset: 0x004F07E8
		public LocationInGrid GetItemLocation(Item item)
		{
			GClass3393 gclass = item.CurrentAddress as GClass3393;
			if (gclass == null)
			{
				return new LocationInGrid(0, 0, ItemRotation.Vertical);
			}
			return gclass.LocationInGrid;
		}

		// Token: 0x0600A5B1 RID: 42417 RVA: 0x001E5F61 File Offset: 0x001E4161
		public void UpdateMannequinCustomization(Item equipment, GClass3682 suite)
		{
			this.InventoryEquipmentStashLoader.UpdateMannequinSuit(equipment, suite).HandleExceptions();
		}

		// Token: 0x0600A5B2 RID: 42418 RVA: 0x001E5F75 File Offset: 0x001E4175
		public void UpdateMannequinPose(Item equipment, string poseAnimationClipName)
		{
			this.InventoryEquipmentStashLoader.UpdateMannequinPose(equipment, poseAnimationClipName);
		}

		// Token: 0x0600A5B3 RID: 42419 RVA: 0x004F2614 File Offset: 0x004F0814
		public void Dispose()
		{
			foreach (KeyValuePair<Item, StashItemModel> keyValuePair in this.ItemModelDict)
			{
				Item item;
				StashItemModel stashItemModel;
				keyValuePair.Deconstruct(out item, out stashItemModel);
				stashItemModel.Dispose();
			}
			this.ItemModelDict.Clear();
			foreach (KeyValuePair<Item, StashItemModel> keyValuePair in this.ItemModelCache)
			{
				Item item;
				StashItemModel stashItemModel;
				keyValuePair.Deconstruct(out item, out stashItemModel);
				stashItemModel.Dispose();
			}
			this.ItemModelCache.Clear();
			this.InventoryEquipmentStashLoader.Dispose();
		}

		// Token: 0x0600A5B5 RID: 42421 RVA: 0x001E5FB8 File Offset: 0x001E41B8
		[CompilerGenerated]
		public void method_9(bool silent)
		{
			this.method_1(this.AreaType, this.AreaStash);
		}

		// Token: 0x0400861B RID: 34331
		[NonSerialized]
		public InventoryController InventoryController;

		// Token: 0x0400861C RID: 34332
		[NonSerialized]
		public HideoutArea Area;

		// Token: 0x0400861D RID: 34333
		[NonSerialized]
		public CompoundItem AreaStash;

		// Token: 0x0400861E RID: 34334
		[NonSerialized]
		public CancellationTokenSource CancellationToken;

		// Token: 0x0400861F RID: 34335
		[NonSerialized]
		public CancellationTokenSource UpdateCancellationToken;

		// Token: 0x04008620 RID: 34336
		[NonSerialized]
		public Dictionary<Item, StashItemModel> ItemModelDict = new Dictionary<Item, StashItemModel>();

		// Token: 0x04008621 RID: 34337
		[NonSerialized]
		public Dictionary<Item, StashItemModel> ItemModelCache = new Dictionary<Item, StashItemModel>();

		// Token: 0x04008622 RID: 34338
		[NonSerialized]
		public Dictionary<int, StashItemModel> TransferredItems = new Dictionary<int, StashItemModel>();

		// Token: 0x04008623 RID: 34339
		[NonSerialized]
		public float GridStep;

		// Token: 0x04008624 RID: 34340
		[NonSerialized]
		public GClass2453 InventoryEquipmentStashLoader = new GClass2453();

		// Token: 0x04008625 RID: 34341
		[NonSerialized]
		public EAreaType AreaType;

		// Token: 0x04008626 RID: 34342
		[NonSerialized]
		public Dictionary<string, StashItemModelSpawnPoint> StashObjectsSpawnPoints;

		// Token: 0x04008627 RID: 34343
		[NonSerialized]
		public Dictionary<string, MongoID> MannequinPoses;

		// Token: 0x02002DEC RID: 11756
		[CompilerGenerated]
		[Serializable]
		public class Class1983
		{
			// Token: 0x06013517 RID: 79127 RVA: 0x00249CD1 File Offset: 0x00247ED1
			public void method_0()
			{
			}

			// Token: 0x0400FFA6 RID: 65446
			public static readonly HideoutAreaStashController.Class1983 class1983_0 = new HideoutAreaStashController.Class1983();

			// Token: 0x0400FFA7 RID: 65447
			public static Action action_0;
		}

		// Token: 0x02002DED RID: 11757
		[CompilerGenerated]
		public class Class1984
		{
			// Token: 0x06013519 RID: 79129 RVA: 0x00249CDB File Offset: 0x00247EDB
			public void method_0()
			{
				this.updateCancellationToken.Cancel(false);
			}

			// Token: 0x0400FFA8 RID: 65448
			public CancellationTokenSource updateCancellationToken;
		}

		// Token: 0x02002DEE RID: 11758
		[CompilerGenerated]
		public class Class1985
		{
			// Token: 0x0601351B RID: 79131 RVA: 0x00249CF1 File Offset: 0x00247EF1
			public bool method_0(StashItemModelSpawnPoint p)
			{
				return p.HasItem(this.model);
			}

			// Token: 0x0400FFA9 RID: 65449
			public StashItemModel model;
		}

		// Token: 0x02002DEF RID: 11759
		[CompilerGenerated]
		public class Class1986
		{
			// Token: 0x0601351D RID: 79133 RVA: 0x00249D07 File Offset: 0x00247F07
			public bool method_0(Item parent)
			{
				return parent.Equals(this.stash);
			}

			// Token: 0x0400FFAA RID: 65450
			public CompoundItem stash;
		}
	}
}
