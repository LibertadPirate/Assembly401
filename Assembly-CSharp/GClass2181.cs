using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001175 RID: 4469
public class GClass2181 : HashSet<MongoID>
{
	// Token: 0x06008D78 RID: 36216 RVA: 0x004A28B8 File Offset: 0x004A0AB8
	public GClass2181(List<MongoID> items)
	{
		foreach (MongoID item in items)
		{
			base.Add(item);
		}
	}

	// Token: 0x06008D79 RID: 36217 RVA: 0x004A291C File Offset: 0x004A0B1C
	public bool TryAddItemToFavorites(Item item, Inventory inventory)
	{
		string text;
		return this.CanAddItem(item, inventory, out text) && this.method_3(item);
	}

	// Token: 0x06008D7A RID: 36218 RVA: 0x004A2940 File Offset: 0x004A0B40
	public void method_0(Inventory inventory, string parentId, out int currentItemsCount, out int maxItemsCount, out string error)
	{
		currentItemsCount = 0;
		maxItemsCount = 0;
		error = null;
		EAreaType areaType;
		IEnumerable<CompoundItem> enumerable = this.method_1(inventory, parentId, out areaType);
		if (enumerable == null)
		{
			Debug.LogError("Area stash wasn't found!");
			return;
		}
		currentItemsCount = enumerable.Sum(new Func<CompoundItem, int>(this.method_4));
		maxItemsCount = GClass2181.smethod_0(areaType);
		if (currentItemsCount >= maxItemsCount)
		{
			error = this.method_2(maxItemsCount, areaType);
		}
	}

	// Token: 0x06008D7B RID: 36219 RVA: 0x004A29A4 File Offset: 0x004A0BA4
	public IEnumerable<CompoundItem> method_1(Inventory inventory, string parentId, out EAreaType areaType)
	{
		areaType = EAreaType.Vents;
		List<CompoundItem> list = null;
		using (Dictionary<EAreaType, CompoundItem>.Enumerator enumerator = inventory.HideoutAreaStashes.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass2181.Class1408 @class = new GClass2181.Class1408();
				KeyValuePair<EAreaType, CompoundItem> keyValuePair = enumerator.Current;
				EAreaType eareaType;
				CompoundItem stashItem;
				keyValuePair.Deconstruct(out eareaType, out stashItem);
				EAreaType eareaType2 = eareaType;
				@class.stashItem = stashItem;
				if (!(parentId != @class.stashItem.Id))
				{
					areaType = eareaType2;
					list = new List<CompoundItem>();
					list.AddRange(inventory.HideoutAreaStashes.Values.Where(new Func<CompoundItem, bool>(@class.method_0)));
				}
			}
		}
		return list;
	}

	// Token: 0x06008D7C RID: 36220 RVA: 0x004A2A54 File Offset: 0x004A0C54
	public string method_2(int maxItemsCount, EAreaType areaType)
	{
		string result;
		if (areaType != EAreaType.PlaceOfFame)
		{
			if (areaType - EAreaType.WeaponStand <= 1)
			{
				result = string.Format("InventoryError/AddToFavorites/NoFreeSpaceForWeapons".Localized(null), maxItemsCount);
			}
			else
			{
				result = string.Format("InventoryError/AddToFavorites/NoFreeSpaceForNonWeaponItems".Localized(null), maxItemsCount);
			}
		}
		else
		{
			result = string.Format("InventoryError/AddToFavorites/NoFreeSpaceForNonWeaponItems".Localized(null), maxItemsCount);
		}
		return result;
	}

	// Token: 0x06008D7D RID: 36221 RVA: 0x004A2AB8 File Offset: 0x004A0CB8
	public static int smethod_0(EAreaType areaType)
	{
		int result = 0;
		if (areaType != EAreaType.PlaceOfFame)
		{
			if (areaType - EAreaType.WeaponStand <= 1)
			{
				result = Singleton<BackendConfigSettingsClass>.Instance.FavoriteItemsSettings.WeaponStandMaxItemsCount;
			}
		}
		else
		{
			result = Singleton<BackendConfigSettingsClass>.Instance.FavoriteItemsSettings.PlaceOfFameMaxItemsCount;
		}
		return result;
	}

	// Token: 0x06008D7E RID: 36222 RVA: 0x001D6DA1 File Offset: 0x001D4FA1
	public bool method_3(Item item)
	{
		if (!base.Add(item.Id))
		{
			return false;
		}
		OnEventClass<Item> onFavoriteItemsChanged = this.OnFavoriteItemsChanged;
		if (onFavoriteItemsChanged != null)
		{
			onFavoriteItemsChanged.Invoke(item);
		}
		return true;
	}

	// Token: 0x06008D7F RID: 36223 RVA: 0x001D6DCB File Offset: 0x001D4FCB
	public bool RemoveItemFromFavorites(Item item)
	{
		if (!base.Remove(item.Id))
		{
			return false;
		}
		OnEventClass<Item> onFavoriteItemsChanged = this.OnFavoriteItemsChanged;
		if (onFavoriteItemsChanged != null)
		{
			onFavoriteItemsChanged.Invoke(item);
		}
		return true;
	}

	// Token: 0x06008D80 RID: 36224 RVA: 0x004A2AF8 File Offset: 0x004A0CF8
	public bool CanAddItem(Item item, Inventory inventory, out string error)
	{
		int num;
		int num2;
		this.method_0(inventory, item.Parent.Container.ParentItem.Id, out num, out num2, out error);
		return num < num2;
	}

	// Token: 0x06008D81 RID: 36225 RVA: 0x001D6DF5 File Offset: 0x001D4FF5
	[CompilerGenerated]
	public int method_4(CompoundItem stashItem)
	{
		return stashItem.GetAllItems().Count(new Func<Item, bool>(this.method_5));
	}

	// Token: 0x06008D82 RID: 36226 RVA: 0x001D6E0E File Offset: 0x001D500E
	[CompilerGenerated]
	public bool method_5(Item item)
	{
		return base.Contains(item.Id);
	}

	// Token: 0x040074B1 RID: 29873
	public readonly OnEventClass<Item> OnFavoriteItemsChanged = new OnEventClass<Item>();

	// Token: 0x02002A30 RID: 10800
	[CompilerGenerated]
	public class Class1408
	{
		// Token: 0x060128EB RID: 76011 RVA: 0x00241DFE File Offset: 0x0023FFFE
		public bool method_0(CompoundItem s)
		{
			return s.TemplateId == this.stashItem.TemplateId;
		}

		// Token: 0x0400EFEC RID: 61420
		public CompoundItem stashItem;
	}
}
