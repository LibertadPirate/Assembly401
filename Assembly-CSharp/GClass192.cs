using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using JsonType;
using UnityEngine;

// Token: 0x02000146 RID: 326
public class GClass192 : GClass177<GClass26>
{
	// Token: 0x0600088F RID: 2191 RVA: 0x0017B0AD File Offset: 0x001792AD
	public GClass192(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0028850C File Offset: 0x0028670C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (Time.time > this.Float_3 + 5f && !this.BotOwner_0.GiftData.GiftTarget.TargetLost())
		{
			this.BotOwner_0.Gesture.TryGestus(EInteraction.ComeWithMeGesture, false);
			this.BotOwner_0.Mover.Stop();
			this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.GiftData.GiftTarget.player.Position + BotOwner.STAY_HEIGHT);
		}
		else
		{
			this.Float_4 = Time.time + 2.4f;
			this.BotOwner_0.Gesture.TryGestus(EInteraction.ThereGesture, false);
			this.BotOwner_0.Steering.LookToPoint(this.Vector3_0);
		}
		if (Time.time > this.Float_4)
		{
			this.method_0();
		}
		if (this.BotOwner_0.GiftData.IsPlayerOnDistance(this.BotOwner_0.GiftData.GiftTarget.player, 5f) && this.Float_2 < Time.time)
		{
			this.method_1();
		}
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x0017B0D1 File Offset: 0x001792D1
	public void method_0()
	{
		this.Float_4 = float.MaxValue;
		this.Float_2 = Time.time + 5f;
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x00288628 File Offset: 0x00286828
	public void method_1()
	{
		if (!this.BotOwner_0.GiftData.GiftTarget.CanDoGift())
		{
			return;
		}
		List<Item> list = this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetItemsInSlots(this.EquipmentSlot_0).ToList<Item>();
		if (this.BotOwner_0.GiftData.IsGood(this.BotOwner_0.GiftData.GiftTarget.player))
		{
			List<Item> list2 = list.Where(new Func<Item, bool>(GClass192.Class114.class114_0.method_0)).ToList<Item>();
			if (list2.Count > 0)
			{
				list = list2;
			}
			else
			{
				list2 = list.Where(new Func<Item, bool>(GClass192.Class114.class114_0.method_1)).ToList<Item>();
				if (list2.Count > 0)
				{
					list = list2;
				}
			}
		}
		int count = list.Count;
		int num = UnityEngine.Random.Range(0, count);
		for (int i = 0; i < count; i++)
		{
			Item item = list[(num + i) % count];
			if (!(item is AmmoItemClass) && !this.BotOwner_0.GiftData.IsItemTaken(item) && !item.IsContainer)
			{
				this.Vector3_0 = this.BotOwner_0.Position + this.BotOwner_0.LookDirection - Vector3.up;
				this.BotOwner_0.ItemDropper.SetItemToDropNext(item);
				this.BotOwner_0.ItemDropper.OnItemDrop += this.method_2;
				IL_184:
				this.Float_2 = Time.time + 5f;
				this.BotOwner_0.ItemDropper.TryDoDrop();
				this.Float_3 = Time.time;
				return;
			}
		}
		goto IL_184;
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x0017B0EF File Offset: 0x001792EF
	public void method_2(Item item)
	{
		this.BotOwner_0.GiftData.GiftTarget.MarkGifted();
		this.BotOwner_0.ItemDropper.OnItemDrop -= this.method_2;
	}

	// Token: 0x04000781 RID: 1921
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x04000782 RID: 1922
	[NonSerialized]
	public const float Float_1 = 2.4f;

	// Token: 0x04000783 RID: 1923
	[NonSerialized]
	public EquipmentSlot[] EquipmentSlot_0 = new EquipmentSlot[]
	{
		EquipmentSlot.SecuredContainer
	};

	// Token: 0x04000784 RID: 1924
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000785 RID: 1925
	[NonSerialized]
	public float Float_3;

	// Token: 0x04000786 RID: 1926
	[NonSerialized]
	public float Float_4 = float.MaxValue;

	// Token: 0x04000787 RID: 1927
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0200221D RID: 8733
	[CompilerGenerated]
	[Serializable]
	public class Class114
	{
		// Token: 0x06010D7D RID: 68989 RVA: 0x0022F1D3 File Offset: 0x0022D3D3
		public bool method_0(Item x)
		{
			return x.Template.Rarity == ELootRarity.Superrare;
		}

		// Token: 0x06010D7E RID: 68990 RVA: 0x0022F1E3 File Offset: 0x0022D3E3
		public bool method_1(Item x)
		{
			return x.Template.Rarity == ELootRarity.Rare;
		}

		// Token: 0x0400CFFC RID: 53244
		public static readonly GClass192.Class114 class114_0 = new GClass192.Class114();

		// Token: 0x0400CFFD RID: 53245
		public static Func<Item, bool> func_0;

		// Token: 0x0400CFFE RID: 53246
		public static Func<Item, bool> func_1;
	}
}
