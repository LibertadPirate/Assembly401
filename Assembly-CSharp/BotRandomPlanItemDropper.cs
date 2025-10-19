using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200044F RID: 1103
public class BotRandomPlanItemDropper : GClass429
{
	// Token: 0x060023D6 RID: 9174 RVA: 0x0018ECD3 File Offset: 0x0018CED3
	public BotRandomPlanItemDropper(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023D7 RID: 9175 RVA: 0x0018ECE7 File Offset: 0x0018CEE7
	public static BotRandomPlanItemDropper Create(BotOwner owner)
	{
		if (owner.Profile.Info.Settings.Role == WildSpawnType.bossSanitar)
		{
			return new GClass527(owner);
		}
		return new BotRandomPlanItemDropper(owner);
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x0018ED0F File Offset: 0x0018CF0F
	public void Activate()
	{
		if (this.BotOwner_0.Settings.FileSettings.Patrol.DO_RANDOM_DROP_ITEM)
		{
			this.BotOwner_0.PeacefulActions.OnStartPeacefulMove += this.method_0;
		}
	}

	// Token: 0x060023D9 RID: 9177 RVA: 0x0018ED49 File Offset: 0x0018CF49
	public void Dispose()
	{
		if (this.BotOwner_0.PeacefulActions != null)
		{
			this.BotOwner_0.PeacefulActions.OnStartPeacefulMove -= this.method_0;
		}
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x00306B00 File Offset: 0x00304D00
	public void method_0(GClass413 obj)
	{
		if (Time.time - this.ActivateTime < 60f)
		{
			return;
		}
		if (this.NextTimePossible > Time.time)
		{
			return;
		}
		this.NextTimePossible = Time.time + 10f;
		if (GClass856.IsTrue100(160f))
		{
			Item item = this.FindItemToDropToBot();
			if (item != null)
			{
				this.BotOwner_0.ItemDropper.SetItemToDropNext(item);
				this.BotOwner_0.ItemDropper.TryDoDrop();
			}
		}
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x00306B78 File Offset: 0x00304D78
	public virtual Item FindItemToDropToBot()
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] secureSlots = BotMedecine.secureSlots;
		this.CacheItemsList.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<Item>(secureSlots, this.CacheItemsList, null, null);
		this.CacheItemsList.Shuffle<Item>();
		foreach (Item item in this.CacheItemsList)
		{
			if (item is ArmoredEquipmentItemClass)
			{
				IEnumerable<Item> allItems = item.GetAllItems();
				bool flag = false;
				using (IEnumerator<Item> enumerator2 = allItems.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						NightVisionComponent nightVisionComponent;
						if (enumerator2.Current.TryGetItemComponent<NightVisionComponent>(out nightVisionComponent))
						{
							flag = true;
							break;
						}
					}
					goto IL_B0;
				}
				goto IL_9E;
				IL_B0:
				if (flag)
				{
					continue;
				}
			}
			IL_9E:
			if (!(item is NightVisionItemClass) && !(item is AmmoItemClass))
			{
				return item;
			}
		}
		return null;
	}

	// Token: 0x0400195D RID: 6493
	[NonSerialized]
	public float ActivateTime;

	// Token: 0x0400195E RID: 6494
	[NonSerialized]
	public float NextTimePossible;

	// Token: 0x0400195F RID: 6495
	[NonSerialized]
	public const float NO_DROP_SEC_FROM_START = 60f;

	// Token: 0x04001960 RID: 6496
	[NonSerialized]
	public const float CHANCE_TO_DROP = 160f;

	// Token: 0x04001961 RID: 6497
	[NonSerialized]
	public List<Item> CacheItemsList = new List<Item>();
}
