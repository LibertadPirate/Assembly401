using System;
using System.Runtime.Serialization;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x0200119A RID: 4506
[GAttribute29]
public class GClass2211
{
	// Token: 0x06008E15 RID: 36373 RVA: 0x001D7501 File Offset: 0x001D5701
	public GClass2211()
	{
	}

	// Token: 0x06008E16 RID: 36374 RVA: 0x001D7509 File Offset: 0x001D5709
	public GClass2211(InventoryEquipment equipment)
	{
		this.Items = EFTItemSerializerClass.SerializeItem(equipment, GClass2240.Instance);
	}

	// Token: 0x06008E17 RID: 36375 RVA: 0x001D7522 File Offset: 0x001D5722
	public InventoryEquipment ToEquipment()
	{
		return this.Items.Deserialize<InventoryEquipment>(null);
	}

	// Token: 0x06008E18 RID: 36376 RVA: 0x004A3CB4 File Offset: 0x004A1EB4
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		Item item = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.Gclass1390_0, false, null).Items[this.MongoID_0];
		this.Items = EFTItemSerializerClass.SerializeItem(item, GClass2240.Instance);
	}

	// Token: 0x06008E19 RID: 36377 RVA: 0x004A3CFC File Offset: 0x004A1EFC
	[OnSerializing]
	public void method_1(StreamingContext context)
	{
		Item item = this.Items.Deserialize(null);
		this.MongoID_0 = this.Items.Id;
		this.Gclass1390_0 = Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(new Item[]
		{
			item
		});
	}

	// Token: 0x040075B9 RID: 30137
	[JsonProperty("Id")]
	public MongoID MongoID_0;

	// Token: 0x040075BA RID: 30138
	[JsonProperty("Items")]
	public FlatItemsDataClass[] Gclass1390_0;

	// Token: 0x040075BB RID: 30139
	[JsonIgnore]
	public InventoryDescriptorClass Items;
}
