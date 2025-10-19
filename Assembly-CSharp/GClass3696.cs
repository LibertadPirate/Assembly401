using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.InventoryLogic;

// Token: 0x02001CAE RID: 7342
public class GClass3696 : ExfiltrationRequirement
{
	// Token: 0x0600E093 RID: 57491 RVA: 0x00597A58 File Offset: 0x00595C58
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		if (point.Entered.Contains(player))
		{
			SecretExfiltrationPoint secretExfiltrationPoint = point as SecretExfiltrationPoint;
			if (secretExfiltrationPoint != null)
			{
				return secretExfiltrationPoint.ItemTransferred;
			}
		}
		return false;
	}

	// Token: 0x0600E094 RID: 57492 RVA: 0x00597A88 File Offset: 0x00595C88
	public override void Start(ExfiltrationPoint point)
	{
		GClass3696.Class2655 @class = new GClass3696.Class2655();
		@class.gclass3696_0 = this;
		@class.point = point;
		StashItemClass rootItem = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(new MongoID?(@class.point.Id));
		this.TraderControllerClass = new TraderControllerClass(rootItem, @class.point.Settings.Name, @class.point.Settings.Name, true, EOwnerType.ExfilPoint);
		this.TraderControllerClass.AddItemEvent += @class.method_0;
		Singleton<GameWorld>.Instance.ItemOwners.Add(this.TraderControllerClass, new GameWorld.GStruct162
		{
			Transform = @class.point.transform
		});
	}

	// Token: 0x0600E095 RID: 57493 RVA: 0x00597B3C File Offset: 0x00595D3C
	public bool TransferExitItem(Player player, Item item)
	{
		GClass3696.Class2656 @class = new GClass3696.Class2656();
		@class.player = player;
		GClass3393 gclass = ((StashItemClass)this.TraderControllerClass.RootItem).Grid.FindLocationForItem(item);
		if (gclass == null)
		{
			ExfiltrationControllerClass.Instance.LogError("Error finding transaction exit Item location", Array.Empty<object>());
			return false;
		}
		if (item != null)
		{
			@class.player.InteractingWithExfiltrationPoint.Value = true;
			@class.player.InventoryController.TryRunNetworkTransaction(InteractionsHandlerClass.Move(item, gclass, @class.player.InventoryController, true), new Callback(@class.method_0));
		}
		else
		{
			ExfiltrationControllerClass.Instance.LogError("Tried to transfer null item for exit start", Array.Empty<object>());
		}
		return @class.player.InteractingWithExfiltrationPoint.Value;
	}

	// Token: 0x0600E096 RID: 57494 RVA: 0x0020D6B3 File Offset: 0x0020B8B3
	public override void OnDestroy()
	{
		if (Singleton<GameWorld>.Instantiated)
		{
			Singleton<GameWorld>.Instance.ItemOwners.Remove(this.TraderControllerClass);
		}
	}

	// Token: 0x0400A9C0 RID: 43456
	[NonSerialized]
	public TraderControllerClass TraderControllerClass;

	// Token: 0x02003336 RID: 13110
	[CompilerGenerated]
	public class Class2655
	{
		// Token: 0x0601475C RID: 83804 RVA: 0x006EED38 File Offset: 0x006ECF38
		public void method_0(GEventArgs2 addItemEventArgs)
		{
			if (addItemEventArgs.Status != CommandStatus.Succeed || addItemEventArgs.Item.StringTemplateId != this.gclass3696_0.Id)
			{
				Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(addItemEventArgs.OwnerId);
				if (alivePlayerByProfileID != null)
				{
					this.point.OnItemTransferred(alivePlayerByProfileID);
				}
			}
		}

		// Token: 0x040111E7 RID: 70119
		public GClass3696 gclass3696_0;

		// Token: 0x040111E8 RID: 70120
		public ExfiltrationPoint point;
	}

	// Token: 0x02003337 RID: 13111
	[CompilerGenerated]
	public class Class2656
	{
		// Token: 0x0601475E RID: 83806 RVA: 0x00256406 File Offset: 0x00254606
		public void method_0(IResult error)
		{
			this.player.InteractingWithExfiltrationPoint.Value = false;
		}

		// Token: 0x040111E9 RID: 70121
		public Player player;
	}
}
