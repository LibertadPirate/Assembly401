using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200044B RID: 1099
public class BotItemDropper : GClass429
{
	// Token: 0x14000047 RID: 71
	// (add) Token: 0x060023AA RID: 9130 RVA: 0x00305E34 File Offset: 0x00304034
	// (remove) Token: 0x060023AB RID: 9131 RVA: 0x00305E6C File Offset: 0x0030406C
	public event Action<Item> OnItemDrop;

	// Token: 0x060023AC RID: 9132 RVA: 0x0018EAB4 File Offset: 0x0018CCB4
	public BotItemDropper(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023AD RID: 9133 RVA: 0x00305EA4 File Offset: 0x003040A4
	public void Activate()
	{
		string items_TO_DROP = this.BotOwner_0.Settings.FileSettings.Patrol.ITEMS_TO_DROP;
		if (items_TO_DROP == null)
		{
			return;
		}
		foreach (string item in items_TO_DROP.Split(',', StringSplitOptions.None))
		{
			this.PossibleItemsTIdsToDrop.Add(item);
		}
	}

	// Token: 0x060023AE RID: 9134 RVA: 0x00305EFC File Offset: 0x003040FC
	public void RefreshItemToDrop()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_DROP_ITEMS)
		{
			this.ItemToDropNext = null;
			return;
		}
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] secureSlots = BotMedecine.secureSlots;
		this.ItemsListCache.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<Item>(secureSlots, this.ItemsListCache, null, null);
		if (this.ItemsListCache.Count > 0)
		{
			this.ItemsToDropCache.Clear();
			foreach (Item item in this.ItemsListCache)
			{
				if (this.PossibleItemsTIdsToDrop.Contains(item.TemplateId))
				{
					this.ItemsToDropCache.Add(item);
				}
			}
			this.ItemToDropNext = this.ItemsToDropCache.RandomElement<Item>();
			return;
		}
		this.ItemToDropNext = null;
	}

	// Token: 0x060023AF RID: 9135 RVA: 0x0018EADE File Offset: 0x0018CCDE
	public void SetItemToDropNext(Item item)
	{
		this.ItemToDropNext = item;
	}

	// Token: 0x060023B0 RID: 9136 RVA: 0x00305FF4 File Offset: 0x003041F4
	public void SetItemToDropNext(string itemId)
	{
		this.ItemsListCache.Clear();
		Item item = this.BotOwner_0.GetPlayer.InventoryController.FindItem<Item>(itemId);
		Debug.LogError(string.Format("SetItemToDropNext:{0}  itemId:{1}", item, itemId));
		this.ItemToDropNext = item;
	}

	// Token: 0x060023B1 RID: 9137 RVA: 0x0030603C File Offset: 0x0030423C
	public void TryDoDrop()
	{
		if (this.NextTimeDrop > Time.time)
		{
			return;
		}
		if (this.ItemToDropNext == null)
		{
			return;
		}
		Item itemToDropNext = this.ItemToDropNext;
		this.ItemToDropNext = null;
		Action<Item> onItemDrop = this.OnItemDrop;
		if (onItemDrop != null)
		{
			onItemDrop(itemToDropNext);
		}
		this.NextTimeDrop = Time.time + 3f;
		this.BotOwner_0.GetPlayer.InventoryController.ThrowItem(itemToDropNext, false, new Callback(this.method_0));
	}

	// Token: 0x060023B2 RID: 9138 RVA: 0x0018EAE7 File Offset: 0x0018CCE7
	[CompilerGenerated]
	public void method_0(IResult result)
	{
		this.BotOwner_0.Medecine.RefreshCurMeds();
	}

	// Token: 0x0400193B RID: 6459
	[NonSerialized]
	public const float POSSIBLE_DROP_ITEM_PERIOD_SEC = 3f;

	// Token: 0x0400193C RID: 6460
	[NonSerialized]
	public List<Item> ItemsListCache = new List<Item>();

	// Token: 0x0400193D RID: 6461
	[NonSerialized]
	public Item ItemToDropNext;

	// Token: 0x0400193E RID: 6462
	[NonSerialized]
	public float NextTimeDrop;

	// Token: 0x0400193F RID: 6463
	[NonSerialized]
	public HashSet<string> PossibleItemsTIdsToDrop = new HashSet<string>();

	// Token: 0x04001940 RID: 6464
	[NonSerialized]
	public List<Item> ItemsToDropCache = new List<Item>();
}
