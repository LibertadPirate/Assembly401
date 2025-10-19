using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001B3A RID: 6970
public class GClass3523 : BaseInventoryOperationClass
{
	// Token: 0x0600D389 RID: 54153 RVA: 0x00203E9B File Offset: 0x0020209B
	public GClass3523(ushort id, InventoryController controller, GClass3442 sortResult) : base(id, controller)
	{
		this.Gclass3442_0 = sortResult;
		this.InventoryController_0 = controller;
	}

	// Token: 0x0600D38A RID: 54154 RVA: 0x0056EA88 File Offset: 0x0056CC88
	public override void ExecuteInternal(Callback callback)
	{
		List<IRaiseEvents> list = new List<IRaiseEvents>();
		IResult result = SuccessfulResult.New;
		try
		{
			foreach (GClass3415 gclass in this.Gclass3442_0.SortResults)
			{
				Item item = gclass.Item;
				GStruct154<GClass3413> gstruct = item.Parent.Remove(item, false);
				if (gstruct.Failed)
				{
					result = gstruct.ToResult();
					return;
				}
				list.Add(gstruct.Value);
			}
			foreach (GClass3415 gclass2 in this.Gclass3442_0.SortResults)
			{
				Item item2 = gclass2.Item;
				GStruct154<GClass3414> gstruct2 = gclass2.Address.Add(item2, false);
				if (gstruct2.Failed)
				{
					result = gstruct2.ToResult();
					break;
				}
				list.Add(gstruct2.Value);
			}
		}
		finally
		{
			if (result.Failed)
			{
				list.RollBack<IRaiseEvents>();
			}
			list.Clear();
			callback(result);
		}
	}

	// Token: 0x0600D38B RID: 54155 RVA: 0x0056EBBC File Offset: 0x0056CDBC
	public static FlatItemsDataClass smethod_4(GClass3415 itemResult)
	{
		return new FlatItemsDataClass
		{
			_id = itemResult.Item.Id,
			_tpl = itemResult.Item.TemplateId,
			parentId = itemResult.Grid.ParentItem.Id,
			slotId = itemResult.Grid.ID,
			location = GClass1911.SaveItemLocation(itemResult.Address.LocationInGrid)
		};
	}

	// Token: 0x0600D38C RID: 54156 RVA: 0x00203EB3 File Offset: 0x002020B3
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException22(this);
	}

	// Token: 0x0600D38D RID: 54157 RVA: 0x00203EBB File Offset: 0x002020BB
	public override void Dispose()
	{
		this.Gclass3442_0.RaiseEvents(this.InventoryController_0, base.CommandStatus_0);
	}

	// Token: 0x0600D38E RID: 54158 RVA: 0x00203ED4 File Offset: 0x002020D4
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		return new GClass3523.ApplyInventoryChangesCommand
		{
			ChangedItems = this.Gclass3442_0.SortResults.Select(new Func<GClass3415, FlatItemsDataClass>(GClass3523.smethod_4))
		};
	}

	// Token: 0x0400A368 RID: 41832
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A369 RID: 41833
	[NonSerialized]
	public GClass3442 Gclass3442_0;

	// Token: 0x02003233 RID: 12851
	[Serializable]
	public class ApplyInventoryChangesCommand : GClass3471
	{
		// Token: 0x1700329F RID: 12959
		// (get) Token: 0x060143BD RID: 82877 RVA: 0x00254172 File Offset: 0x00252372
		public override bool Queued
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04010E1C RID: 69148
		[JsonProperty("Action")]
		public string Action = "ApplyInventoryChanges";

		// Token: 0x04010E1D RID: 69149
		[JsonProperty("changedItems")]
		public IEnumerable<FlatItemsDataClass> ChangedItems;
	}
}
