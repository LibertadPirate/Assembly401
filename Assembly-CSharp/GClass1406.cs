using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000D46 RID: 3398
public class GClass1406 : ISerializer<GClass1405>
{
	// Token: 0x060068E3 RID: 26851 RVA: 0x00428EF4 File Offset: 0x004270F4
	public GClass1405 Deserialize()
	{
		ItemFactoryClass.GStruct181 gstruct = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this._items, false, null);
		if (!gstruct.Items.ContainsKey(this._parent))
		{
			Debug.LogError("FlatItems.Items does not contains preset key " + this._parent + "!");
			return new GClass1405
			{
				Id = this._id,
				Parent = this._parent,
				Name = this._name,
				Encyclopedia = this._encyclopedia,
				ChangeWeaponName = this._changeWeaponName,
				Type = this._type
			};
		}
		Item item = gstruct.Items[this._parent];
		GClass1405 gclass = new GClass1405();
		gclass.Id = this._id;
		gclass.Parent = this._parent;
		gclass.Item = item;
		gclass.Children = item.GetAllItems().Where(new Func<Item, bool>(GClass1406.Class921.class921_0.method_0)).Select(new Func<Item, MongoID>(GClass1406.Class921.class921_0.method_1)).ToArray<MongoID>();
		gclass.Name = this._name;
		gclass.Encyclopedia = this._encyclopedia;
		gclass.ChangeWeaponName = this._changeWeaponName;
		gclass.Type = this._type;
		return gclass;
	}

	// Token: 0x060068E4 RID: 26852 RVA: 0x00429050 File Offset: 0x00427250
	public object Serialize(GClass1405 t)
	{
		this._id = t.Id;
		this._parent = t.Parent;
		this._items = Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(new Item[]
		{
			t.Item
		});
		this._parent = t.Item.Id;
		this._encyclopedia = t.Item.TemplateId;
		this._changeWeaponName = t.ChangeWeaponName;
		this._name = t.Name;
		this._type = t.Type;
		return this;
	}

	// Token: 0x04005C39 RID: 23609
	public string _id;

	// Token: 0x04005C3A RID: 23610
	public FlatItemsDataClass[] _items;

	// Token: 0x04005C3B RID: 23611
	public string _name;

	// Token: 0x04005C3C RID: 23612
	public string _parent;

	// Token: 0x04005C3D RID: 23613
	public string _encyclopedia;

	// Token: 0x04005C3E RID: 23614
	public bool _changeWeaponName;

	// Token: 0x04005C3F RID: 23615
	public NodeType _type;

	// Token: 0x0200277D RID: 10109
	[CompilerGenerated]
	[Serializable]
	public class Class921
	{
		// Token: 0x06011CAB RID: 72875 RVA: 0x00239329 File Offset: 0x00237529
		public bool method_0(Item x)
		{
			return !(x is MagazineItemClass) && !(x is AmmoItemClass);
		}

		// Token: 0x06011CAC RID: 72876 RVA: 0x00239341 File Offset: 0x00237541
		public MongoID method_1(Item x)
		{
			return x.TemplateId;
		}

		// Token: 0x0400E4F7 RID: 58615
		public static readonly GClass1406.Class921 class921_0 = new GClass1406.Class921();

		// Token: 0x0400E4F8 RID: 58616
		public static Func<Item, bool> func_0;

		// Token: 0x0400E4F9 RID: 58617
		public static Func<Item, MongoID> func_1;
	}
}
