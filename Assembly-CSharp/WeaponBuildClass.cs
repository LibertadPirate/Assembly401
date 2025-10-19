using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020020C0 RID: 8384
public class WeaponBuildClass
{
	// Token: 0x17002B5A RID: 11098
	// (get) Token: 0x06010615 RID: 67093 RVA: 0x0022A5C5 File Offset: 0x002287C5
	// (set) Token: 0x06010616 RID: 67094 RVA: 0x0022A5CD File Offset: 0x002287CD
	public MongoID Id { get; set; }

	// Token: 0x17002B5B RID: 11099
	// (get) Token: 0x06010617 RID: 67095 RVA: 0x0022A5D6 File Offset: 0x002287D6
	// (set) Token: 0x06010618 RID: 67096 RVA: 0x006288B0 File Offset: 0x00626AB0
	public Item Item
	{
		get
		{
			return this.Item_0;
		}
		set
		{
			this.Item_0 = value;
			GClass3248 gclass = this.Item as GClass3248;
			if (gclass == null)
			{
				return;
			}
			List<string> list = gclass.GetAllItemsFromCollection().Where(new Func<Item, bool>(WeaponBuildClass.Class3489.class3489_0.method_0)).Select(new Func<Item, string>(WeaponBuildClass.Class3489.class3489_0.method_1)).ToList<string>();
			list.Add(this.Item.TemplateId);
			this.IncludedItems = list;
		}
	}

	// Token: 0x17002B5C RID: 11100
	// (get) Token: 0x06010619 RID: 67097 RVA: 0x0022A5DE File Offset: 0x002287DE
	// (set) Token: 0x0601061A RID: 67098 RVA: 0x0022A5E6 File Offset: 0x002287E6
	public IReadOnlyCollection<string> IncludedItems { get; set; }

	// Token: 0x0601061B RID: 67099 RVA: 0x0022A5EF File Offset: 0x002287EF
	public WeaponBuildClass(MongoID id, string itemIconName, string handbookName, Item item, bool fromPreset) : this(id, itemIconName, handbookName, fromPreset)
	{
		this.Item = item.CloneItemWithSameId<Item>();
	}

	// Token: 0x0601061C RID: 67100 RVA: 0x0022A609 File Offset: 0x00228809
	[JsonConstructor]
	public WeaponBuildClass([JsonProperty("Id")] MongoID id, [JsonProperty("Name")] string name, [JsonProperty("Root")] MongoID rootItem, [JsonProperty("Items")] FlatItemsDataClass[] items) : this(id, name, name, false)
	{
		this.Item = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(items, false, null).Items[rootItem];
	}

	// Token: 0x0601061D RID: 67101 RVA: 0x0022A639 File Offset: 0x00228839
	public WeaponBuildClass(MongoID id, string itemIconName, string handbookName, bool fromPreset)
	{
		this.Id = id;
		this.ItemIconName = itemIconName;
		this.HandbookName = handbookName;
		this.FromPreset = fromPreset;
	}

	// Token: 0x0601061E RID: 67102 RVA: 0x00628948 File Offset: 0x00626B48
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", new object[]
		{
			"Id",
			this.Id,
			"ItemIconName",
			this.ItemIconName,
			"Item",
			this.Item,
			"FromPreset",
			this.FromPreset
		});
	}

	// Token: 0x0400C9D7 RID: 51671
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400C9D8 RID: 51672
	public readonly string ItemIconName;

	// Token: 0x0400C9D9 RID: 51673
	public readonly string HandbookName;

	// Token: 0x0400C9DA RID: 51674
	public readonly bool FromPreset;

	// Token: 0x0400C9DB RID: 51675
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400C9DC RID: 51676
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyCollection<string> IreadOnlyCollection_0;

	// Token: 0x02003828 RID: 14376
	[CompilerGenerated]
	[Serializable]
	public class Class3489
	{
		// Token: 0x06015707 RID: 87815 RVA: 0x00261503 File Offset: 0x0025F703
		public bool method_0(Item x)
		{
			return x is Mod && !(x is MagazineItemClass);
		}

		// Token: 0x06015708 RID: 87816 RVA: 0x0026151B File Offset: 0x0025F71B
		public string method_1(Item x)
		{
			return x.StringTemplateId;
		}

		// Token: 0x040122ED RID: 74477
		public static readonly WeaponBuildClass.Class3489 class3489_0 = new WeaponBuildClass.Class3489();

		// Token: 0x040122EE RID: 74478
		public static Func<Item, bool> func_0;

		// Token: 0x040122EF RID: 74479
		public static Func<Item, string> func_1;
	}
}
