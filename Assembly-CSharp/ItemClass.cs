using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;

// Token: 0x020020B9 RID: 8377
public class ItemClass : IUpdatable<ItemClass>
{
	// Token: 0x17002B4D RID: 11085
	// (get) Token: 0x060105CC RID: 67020 RVA: 0x0022A157 File Offset: 0x00228357
	// (set) Token: 0x060105CD RID: 67021 RVA: 0x0022A15F File Offset: 0x0022835F
	public ItemClass Parent { get; set; }

	// Token: 0x060105CE RID: 67022 RVA: 0x00627E84 File Offset: 0x00626084
	public ItemClass(Item item)
	{
		this.Id = item.Id;
		this.TemplateId = item.TemplateId;
		this.Name = item.Name;
		this.ShortName = item.ShortName;
		this.Item = item;
		this.Type = item.GetType();
	}

	// Token: 0x060105CF RID: 67023 RVA: 0x0022A168 File Offset: 0x00228368
	public void SetParent(ItemClass parent)
	{
		this.Parent = parent;
	}

	// Token: 0x060105D0 RID: 67024 RVA: 0x00627EEC File Offset: 0x006260EC
	public static ItemClass FindOrCreate(Item item)
	{
		ItemClass itemClass = new ItemClass(item);
		ItemClass itemClass2;
		if (!InsuranceCompanyClass.AllInsuredItemsTemplates.TryGetValue(item.Id, out itemClass2))
		{
			InsuranceCompanyClass.AllInsuredItemsTemplates[item.Id] = itemClass;
			return itemClass;
		}
		itemClass2.UpdateFromAnotherItem(itemClass);
		return itemClass2;
	}

	// Token: 0x060105D1 RID: 67025 RVA: 0x0022A171 File Offset: 0x00228371
	public bool Compare(ItemClass other)
	{
		return this.Id == other.Id;
	}

	// Token: 0x060105D2 RID: 67026 RVA: 0x0022A184 File Offset: 0x00228384
	public void UpdateFromAnotherItem(ItemClass other)
	{
		this.TemplateId = other.TemplateId;
		this.Name = other.Name;
		this.ShortName = other.ShortName;
		this.Item = other.Item;
		this.Type = other.Type;
	}

	// Token: 0x0400C99F RID: 51615
	public readonly string Id;

	// Token: 0x0400C9A0 RID: 51616
	public string TemplateId;

	// Token: 0x0400C9A1 RID: 51617
	public string Name;

	// Token: 0x0400C9A2 RID: 51618
	public string ShortName;

	// Token: 0x0400C9A3 RID: 51619
	public Item Item;

	// Token: 0x0400C9A4 RID: 51620
	public readonly GClass1630<ItemClass> ChildrenToInsure = new GClass1630<ItemClass>();

	// Token: 0x0400C9A5 RID: 51621
	[CompilerGenerated]
	[NonSerialized]
	public ItemClass ItemClass;

	// Token: 0x0400C9A6 RID: 51622
	public string InsurerId;

	// Token: 0x0400C9A7 RID: 51623
	public Type Type;
}
