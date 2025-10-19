using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000291 RID: 657
public class BotGiftData : GClass429
{
	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x060011B1 RID: 4529 RVA: 0x00181727 File Offset: 0x0017F927
	// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0018172F File Offset: 0x0017F92F
	public GiftTarget GiftTarget { get; set; }

	// Token: 0x060011B3 RID: 4531 RVA: 0x002AF558 File Offset: 0x002AD758
	public BotGiftData(BotOwner owner) : base(owner)
	{
		this.BotOwner_0.ItemTaker.OnItemTaken += this.method_0;
		this.AdditionalGiftsLimit = owner.Settings.FileSettings.Mind.GIFTER_ADDITIONAL_GIFTS;
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00181738 File Offset: 0x0017F938
	public void method_0(Item itm, IPlayer pl)
	{
		this.TakenItems.Add(itm);
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x00181746 File Offset: 0x0017F946
	public void AddPlayerForBetterGift(IPlayer player)
	{
		this.BetterGiftsIdPlayer.Add(player.Id);
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x0018175A File Offset: 0x0017F95A
	public bool IsItemTaken(Item itm)
	{
		return this.TakenItems.Contains(itm);
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00181768 File Offset: 0x0017F968
	public bool HaveUngiftedPlayerNear()
	{
		return this.GiftTarget != null && this.GiftTarget.CanDoGift();
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x002AF5D4 File Offset: 0x002AD7D4
	public void UpdateGiftTarget()
	{
		if (this.GiftTarget != null)
		{
			if (!this.GiftTarget.TargetLost() && Vector3.Distance(this.BotOwner_0.GetPlayer.Position, this.GiftTarget.player.Position) <= 35f && this.GiftTarget.CanDoGift())
			{
				return;
			}
			this.GiftTarget = null;
		}
		if (this.NextCheckTime > Time.time)
		{
			return;
		}
		this.NextCheckTime = Time.time + 2f;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotOwner_0.BotsGroup.Neutrals)
		{
			if (this.IsPlayerOnDistance(keyValuePair.Value.Player, 25f))
			{
				if (!this.GifterPlayers.ContainsKey(keyValuePair.Key))
				{
					GiftTarget giftTarget = new GiftTarget(this.AdditionalGiftsLimit);
					giftTarget.player = keyValuePair.Key;
					this.GifterPlayers.Add(giftTarget.player, giftTarget);
				}
				GiftTarget giftTarget2;
				if (this.GifterPlayers.TryGetValue(keyValuePair.Key, out giftTarget2) && giftTarget2.CanDoGift() && giftTarget2.ReadyToNextGift())
				{
					this.SetGiftTarget(giftTarget2);
				}
			}
		}
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x0018177F File Offset: 0x0017F97F
	public void SetGiftTarget(GiftTarget giftTarget)
	{
		this.GiftTarget = giftTarget;
		this.GiftTarget.prevBeginGiftNodeTime = Time.time;
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x002AF72C File Offset: 0x002AD92C
	public GiftTarget GetGiftTarget(IPlayer player)
	{
		if (!this.GifterPlayers.ContainsKey(player))
		{
			GiftTarget giftTarget = new GiftTarget(this.AdditionalGiftsLimit);
			giftTarget.player = player;
			this.GifterPlayers.Add(giftTarget.player, giftTarget);
		}
		return this.GifterPlayers[player];
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x002AF778 File Offset: 0x002AD978
	public bool IsPlayerOnDistance(IPlayer player, float dist)
	{
		float num = Vector3.Distance(this.BotOwner_0.GetPlayer.Position, player.Position);
		if (num < 3f)
		{
			return this.BotOwner_0.NeutralsCheskData.CanSeeNeautral(player);
		}
		return num < dist && this.BotOwner_0.Mover.ComputePathLengthToPoint(player.Position) < dist;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00181798 File Offset: 0x0017F998
	public void Dispose()
	{
		if (this.BotOwner_0 != null && this.BotOwner_0.ItemTaker != null)
		{
			this.BotOwner_0.ItemTaker.OnItemTaken -= this.method_0;
		}
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x002AF7DC File Offset: 0x002AD9DC
	public void CalcGiftsOnStart()
	{
		List<Item> list = this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetItemsInSlots(this.Slots).ToList<Item>();
		int count = list.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			Item item = list[i];
			if (!item.IsContainer && !(item is AmmoItemClass) && !this.BotOwner_0.GiftData.IsItemTaken(item))
			{
				num++;
			}
		}
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x001817D1 File Offset: 0x0017F9D1
	public bool IsGood(IPlayer giftTargetPlayer)
	{
		return this.BetterGiftsIdPlayer.Contains(giftTargetPlayer.Id);
	}

	// Token: 0x04000E05 RID: 3589
	public const float DROP_GIFT_CLOSE = 3f;

	// Token: 0x04000E06 RID: 3590
	public const float DROP_GIFT_DISTANCE = 5f;

	// Token: 0x04000E07 RID: 3591
	[NonSerialized]
	public const float GIFT_PLAYER_DISTANCE = 25f;

	// Token: 0x04000E08 RID: 3592
	[NonSerialized]
	public const float GIFT_PLAYER_LOSE_TARGET_DISTANCE = 35f;

	// Token: 0x04000E09 RID: 3593
	[NonSerialized]
	public const float REPEAT_TRY_GIFT_PLAYER_TIME = 60f;

	// Token: 0x04000E0A RID: 3594
	[NonSerialized]
	public Vector3 PointToDrop;

	// Token: 0x04000E0B RID: 3595
	[NonSerialized]
	public float NextCheckTime;

	// Token: 0x04000E0D RID: 3597
	[NonSerialized]
	public Dictionary<IPlayer, GiftTarget> GifterPlayers = new Dictionary<IPlayer, GiftTarget>();

	// Token: 0x04000E0E RID: 3598
	[NonSerialized]
	public HashSet<int> BetterGiftsIdPlayer = new HashSet<int>();

	// Token: 0x04000E0F RID: 3599
	[NonSerialized]
	public EquipmentSlot[] Slots = new EquipmentSlot[]
	{
		EquipmentSlot.SecuredContainer
	};

	// Token: 0x04000E10 RID: 3600
	[NonSerialized]
	public int AdditionalGiftsLimit;

	// Token: 0x04000E11 RID: 3601
	[NonSerialized]
	public List<Item> TakenItems = new List<Item>();
}
