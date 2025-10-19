using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020017A4 RID: 6052
public class GClass3386 : InventoryController, Interface18, IDisposable
{
	// Token: 0x0600BF3F RID: 48959 RVA: 0x005390D8 File Offset: 0x005372D8
	public GClass3386(IPlayer player, GClass2975 profile, HandsControllerClass handsController) : base(profile, true)
	{
		this.Gclass2975_0 = profile;
		this.Iplayer_0 = player;
		this.HandsControllerClass = handsController;
		this.GameWorld_0 = Singleton<GameWorld>.Instance;
		StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(profile.ProfileId);
		stashItemClass.CurrentAddress = base.CreateItemAddress();
		this.StashGridClass = new GClass3118("TempObservedContainer", stashItemClass);
		stashItemClass.Grids[0] = this.StashGridClass;
	}

	// Token: 0x0600BF40 RID: 48960 RVA: 0x001F6D70 File Offset: 0x001F4F70
	public override bool TryFindItem(string itemId, out Item item)
	{
		return this.StashGridClass.ParentItem.TryFindItem(itemId, out item);
	}

	// Token: 0x0600BF41 RID: 48961 RVA: 0x00539150 File Offset: 0x00537350
	public override EFT.InventoryLogic.IContainer FindContainer(GClass1949 container)
	{
		if (container.ContainerId == this.StashGridClass.ID && container.ParentId == this.StashGridClass.ParentItem.Id)
		{
			return this.StashGridClass;
		}
		return base.FindContainer(container);
	}

	// Token: 0x0600BF42 RID: 48962 RVA: 0x005391D4 File Offset: 0x005373D4
	public void Execute(ICommandMessage commandMessage)
	{
		GClass2821 gclass = commandMessage as GClass2821;
		if (gclass != null)
		{
			this.method_29(gclass);
			return;
		}
		GClass2844 gclass2 = commandMessage as GClass2844;
		if (gclass2 == null)
		{
			return;
		}
		this.method_28(gclass2);
	}

	// Token: 0x0600BF43 RID: 48963 RVA: 0x00539208 File Offset: 0x00537408
	public override void OutProcess(Item item, ItemAddress from, ItemAddress to, GInterface438 operation, Callback callback)
	{
		if (operation is ThrowOperationClass)
		{
			Item itemInHands = this.HandsControllerClass.ItemInHands;
			if (((itemInHands != null) ? itemInHands.Id : null) == ((item != null) ? item.Id : null))
			{
				this.method_30(callback).HandleExceptions();
				return;
			}
		}
		base.OutProcess(item, from, to, operation, callback);
	}

	// Token: 0x0600BF44 RID: 48964 RVA: 0x00539264 File Offset: 0x00537464
	public OperationDataStruct CreateOperationFromDescriptor(BaseDescriptorClass descriptor)
	{
		if (!(descriptor is GClass1997) && !(descriptor is GClass1977) && !(descriptor is SplitDescriptorClass) && !(descriptor is GClass1987) && !(descriptor is MergeDescriptorClass) && !(descriptor is GClass1970) && !(descriptor is MoveDescriptorClass) && !(descriptor is ThrowDescriptorClass) && !(descriptor is GClass1983) && !(descriptor is GClass1969) && !(descriptor is GClass1979) && !(descriptor is GClass1982) && !(descriptor is GClass1971))
		{
			this.Logger.LogError("Observed player does not support " + descriptor.GetType().Name, Array.Empty<object>());
			return new OperationDataStruct(Error.Skip);
		}
		return descriptor.ToInventoryOperation(this.Iplayer_0);
	}

	// Token: 0x0600BF45 RID: 48965 RVA: 0x00539324 File Offset: 0x00537524
	public void ApplyDeath(GClass2806 packet)
	{
		Inventory inventory = new EFTInventoryClass
		{
			Equipment = packet.Equipment
		}.ToInventory();
		this.Gclass2975_0.ReplaceInventory(inventory);
		base.ReplaceInventory(this.Gclass2975_0.InventoryInfo);
	}

	// Token: 0x0600BF46 RID: 48966 RVA: 0x00539368 File Offset: 0x00537568
	public void method_28(GClass2844 commandMessage)
	{
		Item item = commandMessage.Item.Deserialize(null);
		this.GameWorld_0.ThrowItem(item, this.Iplayer_0, commandMessage.Position, commandMessage.Rotation, commandMessage.Velocity, commandMessage.AngularVelocity, false, true, 0f);
	}

	// Token: 0x0600BF47 RID: 48967 RVA: 0x005393B4 File Offset: 0x005375B4
	public void method_29(GClass2821 commandMessage)
	{
		GStruct156<Item> gstruct = this.FindItemById(commandMessage.MedItemID, true, true);
		if (gstruct.Failed)
		{
			return;
		}
		Item value = gstruct.Value;
		float resource = commandMessage.Resource;
		MedKitComponent itemComponent = value.GetItemComponent<MedKitComponent>();
		FoodDrinkComponent itemComponent2 = value.GetItemComponent<FoodDrinkComponent>();
		if (!resource.Negative())
		{
			if (itemComponent != null)
			{
				itemComponent.HpResource = resource;
				itemComponent.Item.RaiseRefreshEvent(false, true);
			}
			if (itemComponent2 != null)
			{
				itemComponent2.HpPercent = resource;
				itemComponent2.Item.RaiseRefreshEvent(false, true);
				return;
			}
		}
		else
		{
			ItemAddress parent = value.Parent;
			IItemOwner itemOwner = (parent != null) ? parent.GetOwner() : null;
			if (itemOwner != null)
			{
				itemOwner.RaiseEvent(new GEventArgs13(value, CommandStatus.Succeed, itemOwner));
			}
			GClass3017.RemoveItem(value);
		}
	}

	// Token: 0x0600BF48 RID: 48968 RVA: 0x00539468 File Offset: 0x00537668
	public Task method_30(Callback callback)
	{
		GClass3386.Struct882 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3386_0 = this;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3386.Struct882>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF49 RID: 48969 RVA: 0x005394B4 File Offset: 0x005376B4
	public override GStruct156<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
	{
		GStruct156<ValueTuple<Item, GameWorld.GStruct162>> gstruct = this.GameWorld_0.FindItemWithWorldData(itemId);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return gstruct.Value.Item1;
	}

	// Token: 0x0600BF4A RID: 48970 RVA: 0x001F6D84 File Offset: 0x001F4F84
	public void Dispose()
	{
	}

	// Token: 0x04009816 RID: 38934
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04009817 RID: 38935
	[NonSerialized]
	public GClass2975 Gclass2975_0;

	// Token: 0x04009818 RID: 38936
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;

	// Token: 0x04009819 RID: 38937
	[NonSerialized]
	public GameWorld GameWorld_0;

	// Token: 0x0400981A RID: 38938
	[NonSerialized]
	public StashGridClass StashGridClass;

	// Token: 0x02002FB2 RID: 12210
	[CompilerGenerated]
	public class Class2198
	{
		// Token: 0x060139AF RID: 80303 RVA: 0x0024CD23 File Offset: 0x0024AF23
		public void method_0(Item item)
		{
			this.weaponOut.Complete();
		}

		// Token: 0x040106AE RID: 67246
		public TaskCompletionSource weaponOut;
	}
}
