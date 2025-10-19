using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;

namespace EFT.Interactive
{
	// Token: 0x02001CAD RID: 7341
	public class TransferItemRequirement : ExfiltrationRequirement
	{
		// Token: 0x0600E08D RID: 57485 RVA: 0x0020D679 File Offset: 0x0020B879
		public override bool Met(Player player, ExfiltrationPoint point)
		{
			return point.QueuedPlayers.Contains(player.ProfileId);
		}

		// Token: 0x0600E08E RID: 57486 RVA: 0x00597764 File Offset: 0x00595964
		public override void Start(ExfiltrationPoint point)
		{
			TransferItemRequirement.Class2652 @class = new TransferItemRequirement.Class2652();
			@class.transferItemRequirement_0 = this;
			@class.point = point;
			StashItemClass rootItem = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(new MongoID?(@class.point.Id));
			this.ItemController = new TraderControllerClass(rootItem, @class.point.Settings.Name, @class.point.Settings.Name, true, EOwnerType.ExfilPoint);
			this.ItemController.AddItemEvent += @class.method_0;
			Singleton<GameWorld>.Instance.ItemOwners.Add(this.ItemController, new GameWorld.GStruct162
			{
				Transform = @class.point.transform
			});
		}

		// Token: 0x0600E08F RID: 57487 RVA: 0x00597818 File Offset: 0x00595A18
		public override string GetLocalizedTip(string profileId)
		{
			TransferItemRequirement.Class2653 @class = new TransferItemRequirement.Class2653();
			@class.profileId = profileId;
			IPlayer player = Singleton<GameWorld>.Instance.RegisteredPlayers.FirstOrDefault(new Func<IPlayer, bool>(@class.method_0));
			if (player == null)
			{
				return base.GetLocalizedTip(@class.profileId);
			}
			MarkOfUnknownItemClass markOfUnknown;
			player.HasMarkOfUnknown(out markOfUnknown);
			int exfiltrationPrice = player.Profile.GetExfiltrationPrice(this.Count, markOfUnknown);
			if (exfiltrationPrice == this.Count)
			{
				return base.GetLocalizedTip(@class.profileId);
			}
			string str = " <color=#7F7F7F>(<s>" + this.Count.ToString() + "</s>)</color>";
			string arg = (exfiltrationPrice < this.Count) ? "#8DD502" : "red";
			string str2 = string.Format(" <color={0}>({1})</color>", arg, exfiltrationPrice);
			return (string.Format(this.RequirementTip.Localized(null), (this.Id + " ShortName").Localized(null)) + str2 + str) ?? "";
		}

		// Token: 0x0600E090 RID: 57488 RVA: 0x00597910 File Offset: 0x00595B10
		public bool TransferExitItem(Player player, Item item)
		{
			TransferItemRequirement.Class2654 @class = new TransferItemRequirement.Class2654();
			@class.player = player;
			GClass3393 gclass = ((StashItemClass)this.ItemController.RootItem).Grid.FindLocationForItem(item);
			if (gclass == null)
			{
				ExfiltrationControllerClass.Instance.LogError("Error finding location", Array.Empty<object>());
				return false;
			}
			MarkOfUnknownItemClass markOfUnknown;
			@class.player.HasMarkOfUnknown(out markOfUnknown);
			int exfiltrationPrice = @class.player.Profile.GetExfiltrationPrice(this.Count, markOfUnknown);
			if (item.StackObjectsCount == exfiltrationPrice)
			{
				@class.player.InteractingWithExfiltrationPoint.Value = true;
				@class.player.InventoryController.TryRunNetworkTransaction(InteractionsHandlerClass.Move(item, gclass, @class.player.InventoryController, true), new Callback(@class.method_0));
			}
			else if (item.StackObjectsCount > exfiltrationPrice)
			{
				@class.player.InteractingWithExfiltrationPoint.Value = true;
				@class.player.InventoryController.TryRunNetworkTransaction(InteractionsHandlerClass.SplitExact(item, exfiltrationPrice, gclass, @class.player.InventoryController, @class.player.InventoryController, true), new Callback(@class.method_1));
			}
			else
			{
				ExfiltrationControllerClass.Instance.LogError("Not enough money for the transaction", Array.Empty<object>());
			}
			return @class.player.InteractingWithExfiltrationPoint.Value;
		}

		// Token: 0x0600E091 RID: 57489 RVA: 0x0020D68C File Offset: 0x0020B88C
		public override void OnDestroy()
		{
			if (Singleton<GameWorld>.Instantiated)
			{
				Singleton<GameWorld>.Instance.ItemOwners.Remove(this.ItemController);
			}
		}

		// Token: 0x0400A9BF RID: 43455
		[NonSerialized]
		public TraderControllerClass ItemController;

		// Token: 0x02003333 RID: 13107
		[CompilerGenerated]
		public class Class2652
		{
			// Token: 0x06014755 RID: 83797 RVA: 0x006EECDC File Offset: 0x006ECEDC
			public void method_0(GEventArgs2 addItemEventArgs)
			{
				if (addItemEventArgs.Status != CommandStatus.Succeed || addItemEventArgs.Item.StringTemplateId != this.transferItemRequirement_0.Id)
				{
					Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(addItemEventArgs.OwnerId);
					if (alivePlayerByProfileID != null)
					{
						this.point.OnItemTransferred(alivePlayerByProfileID);
					}
				}
			}

			// Token: 0x040111E3 RID: 70115
			public TransferItemRequirement transferItemRequirement_0;

			// Token: 0x040111E4 RID: 70116
			public ExfiltrationPoint point;
		}

		// Token: 0x02003334 RID: 13108
		[CompilerGenerated]
		public class Class2653
		{
			// Token: 0x06014757 RID: 83799 RVA: 0x002563B5 File Offset: 0x002545B5
			public bool method_0(IPlayer x)
			{
				return x.ProfileId == this.profileId;
			}

			// Token: 0x040111E5 RID: 70117
			public string profileId;
		}

		// Token: 0x02003335 RID: 13109
		[CompilerGenerated]
		public class Class2654
		{
			// Token: 0x06014759 RID: 83801 RVA: 0x002563D0 File Offset: 0x002545D0
			public void method_0(IResult error)
			{
				this.player.InteractingWithExfiltrationPoint.Value = false;
			}

			// Token: 0x0601475A RID: 83802 RVA: 0x002563E3 File Offset: 0x002545E3
			public void method_1(IResult error)
			{
				this.player.InteractingWithExfiltrationPoint.Value = false;
			}

			// Token: 0x040111E6 RID: 70118
			public Player player;
		}
	}
}
