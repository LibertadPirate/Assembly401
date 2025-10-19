using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001A43 RID: 6723
public class GClass3385 : GClass3384
{
	// Token: 0x0600CD58 RID: 52568 RVA: 0x001FF3D7 File Offset: 0x001FD5D7
	public GClass3385(Item rootItem, EPlayerSide side, string profileId, string killedProfileID, bool canBeLocalized = true, EOwnerType type = EOwnerType.Profile, MongoID firstId = default(MongoID), GClass768 containerCollectionView = null) : base(rootItem, side, profileId, "Corpse", canBeLocalized, type)
	{
		this.KilledProfileID = killedProfileID;
		this.MongoID_0 = firstId;
		this.Gclass768_0 = containerCollectionView;
		if (rootItem != null)
		{
			rootItem.CurrentAddress = base.CreateItemAddress();
		}
	}

	// Token: 0x0600CD59 RID: 52569 RVA: 0x0055D52C File Offset: 0x0055B72C
	public override void OutProcess(TraderControllerClass executor, Item item, ItemAddress from, ItemAddress to, GInterface438 operation, Callback callback)
	{
		if (this.Gclass768_0 != null)
		{
			Slot slot = from.Container as Slot;
			if (slot != null)
			{
				Weapon weapon;
				if ((weapon = (item as Weapon)) == null)
				{
					Item containedItem = slot.ContainedItem;
					weapon = (((containedItem != null) ? containedItem.GetRootItem() : null) as Weapon);
				}
				Weapon item2 = weapon;
				if (this.CanSetMod(item2, slot))
				{
					GClass3248 gclass = slot.ContainedItem as GClass3248;
					if (gclass != null)
					{
						this.Gclass768_0.RemoveBones(gclass.GetAllItemsFromCollection().Concat(new Item[]
						{
							slot.ContainedItem
						}).OfType<GClass3248>().SelectMany(new Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>>(GClass3385.Class2399.class2399_0.method_0)));
					}
					GClass768.GClass769 viewForSlot = this.Gclass768_0.GetViewForSlot(slot);
					if (viewForSlot != null)
					{
						int num = viewForSlot.Bone.childCount - 1;
						if (num >= 0)
						{
							Transform child = viewForSlot.Bone.GetChild(num);
							viewForSlot.RemoveItem();
							AssetPoolObject.ReturnToPool(child.gameObject, true);
						}
					}
				}
			}
		}
		base.OutProcess(executor, item, from, to, operation, callback);
	}

	// Token: 0x0600CD5A RID: 52570 RVA: 0x0055D638 File Offset: 0x0055B838
	public override void InProcess(TraderControllerClass executor, Item item, ItemAddress to, bool succeed, GInterface438 operation, Callback callback)
	{
		if (succeed)
		{
			if (operation is FoldOperationClass)
			{
				this.method_27(item as Weapon);
			}
			else if (this.Gclass768_0 != null)
			{
				Slot slot = to.Container as Slot;
				if (slot != null)
				{
					if (this.CanSetMod(slot.ParentItem as Weapon, slot))
					{
						GClass768.GClass769 viewForSlot = this.Gclass768_0.GetViewForSlot(slot);
						if (viewForSlot != null)
						{
							GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(item, false);
							viewForSlot.InsertItem(slot.ContainedItem, gameObject);
							this.Gclass768_0.AddChildBones(gameObject.transform);
							TransformHelperClass.SetLayersRecursively(gameObject, LayerMask.NameToLayer("Player"), new string[]
							{
								"Shells"
							});
						}
					}
					else
					{
						GStruct154<GClass3405> gstruct = InteractionsHandlerClass.Add(item, to, this, false);
						if (gstruct.Failed)
						{
							this.Logger.LogError(gstruct.Error.ToString(), Array.Empty<object>());
						}
					}
				}
			}
		}
		base.InProcess(executor, item, to, succeed, operation, callback);
	}

	// Token: 0x0600CD5B RID: 52571 RVA: 0x001FF412 File Offset: 0x001FD612
	public void method_27(Weapon item)
	{
	}

	// Token: 0x0600CD5C RID: 52572 RVA: 0x0055D730 File Offset: 0x0055B930
	public bool CanSetMod(Weapon item, EFT.InventoryLogic.IContainer container)
	{
		GClass3385.Class2400 @class = new GClass3385.Class2400();
		@class.container = container;
		return item != null && item.AllSlots.Any(new Func<Slot, bool>(@class.method_0));
	}

	// Token: 0x0400A013 RID: 40979
	[NonSerialized]
	public const string String_2 = "Corpse";

	// Token: 0x0400A014 RID: 40980
	[NonSerialized]
	public GClass768 Gclass768_0;

	// Token: 0x0400A015 RID: 40981
	public readonly string KilledProfileID;

	// Token: 0x0200316F RID: 12655
	[CompilerGenerated]
	[Serializable]
	public class Class2399
	{
		// Token: 0x0601411C RID: 82204 RVA: 0x00252140 File Offset: 0x00250340
		public IEnumerable<EFT.InventoryLogic.IContainer> method_0(GClass3248 x)
		{
			return x.Containers;
		}

		// Token: 0x04010B68 RID: 68456
		public static readonly GClass3385.Class2399 class2399_0 = new GClass3385.Class2399();

		// Token: 0x04010B69 RID: 68457
		public static Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>> func_0;
	}

	// Token: 0x02003170 RID: 12656
	[CompilerGenerated]
	public class Class2400
	{
		// Token: 0x0601411E RID: 82206 RVA: 0x00252150 File Offset: 0x00250350
		public bool method_0(Slot x)
		{
			return x == this.container;
		}

		// Token: 0x04010B6A RID: 68458
		public EFT.InventoryLogic.IContainer container;
	}
}
