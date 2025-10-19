using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Builds;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020020BE RID: 8382
public class GClass3953 : GInterface267
{
	// Token: 0x17002B51 RID: 11089
	// (get) Token: 0x060105FB RID: 67067 RVA: 0x0022A423 File Offset: 0x00228623
	public MongoID Id { get; }

	// Token: 0x17002B52 RID: 11090
	// (get) Token: 0x060105FC RID: 67068 RVA: 0x0022A42B File Offset: 0x0022862B
	// (set) Token: 0x060105FD RID: 67069 RVA: 0x0022A433 File Offset: 0x00228633
	public string Name { get; set; }

	// Token: 0x17002B53 RID: 11091
	// (get) Token: 0x060105FE RID: 67070 RVA: 0x0022A43C File Offset: 0x0022863C
	public EEquipmentBuildType BuildType { get; }

	// Token: 0x17002B54 RID: 11092
	// (get) Token: 0x060105FF RID: 67071 RVA: 0x0022A444 File Offset: 0x00228644
	// (set) Token: 0x06010600 RID: 67072 RVA: 0x0022A44C File Offset: 0x0022864C
	public float EquipmentWeight { get; set; }

	// Token: 0x17002B55 RID: 11093
	// (get) Token: 0x06010601 RID: 67073 RVA: 0x0022A455 File Offset: 0x00228655
	// (set) Token: 0x06010602 RID: 67074 RVA: 0x0022A45D File Offset: 0x0022865D
	public float EquipmentWeightElite { get; set; }

	// Token: 0x17002B56 RID: 11094
	// (get) Token: 0x06010603 RID: 67075 RVA: 0x0022A466 File Offset: 0x00228666
	// (set) Token: 0x06010604 RID: 67076 RVA: 0x0022A46E File Offset: 0x0022866E
	public InventoryEquipment Equipment
	{
		get
		{
			return this.InventoryEquipment_0;
		}
		set
		{
			this.InventoryEquipment_0 = value;
			this.EquipmentWeight = this.InventoryEquipment_0.GetEquipmentWeight();
			this.EquipmentWeightElite = this.InventoryEquipment_0.GetEquipmentWeightEliteSkill();
		}
	}

	// Token: 0x06010605 RID: 67077 RVA: 0x0022A499 File Offset: 0x00228699
	public GClass3953(MongoID id, string name, InventoryEquipment equipment, EEquipmentBuildType buildType = EEquipmentBuildType.Custom) : this(id, name, buildType)
	{
		this.Equipment = equipment.CloneItem(null);
	}

	// Token: 0x06010606 RID: 67078 RVA: 0x0022A4B2 File Offset: 0x002286B2
	[JsonConstructor]
	public GClass3953([JsonProperty("Id")] MongoID id, [JsonProperty("Name")] string name, [JsonProperty("Root")] MongoID rootItem, [JsonProperty("Items")] FlatItemsDataClass[] items, [JsonProperty("BuildType")] EEquipmentBuildType buildType) : this(id, name, buildType)
	{
		this.Equipment = (InventoryEquipment)Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(items, false, null).Items[rootItem];
	}

	// Token: 0x06010607 RID: 67079 RVA: 0x0022A4E7 File Offset: 0x002286E7
	public GClass3953(MongoID id, string name, EEquipmentBuildType buildType)
	{
		this.Id = id;
		this.Name = name;
		this.BuildType = buildType;
	}

	// Token: 0x06010608 RID: 67080 RVA: 0x0022A504 File Offset: 0x00228704
	public GClass3953(string name, InventoryEquipment equipment)
	{
		this.Name = name;
		this.Equipment = equipment;
		this.BuildType = 2;
	}

	// Token: 0x06010609 RID: 67081 RVA: 0x0022A521 File Offset: 0x00228721
	public void ChangeName(string newName)
	{
		this.Name = newName;
	}

	// Token: 0x0400C9CD RID: 51661
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400C9CE RID: 51662
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400C9CF RID: 51663
	[CompilerGenerated]
	[NonSerialized]
	public EEquipmentBuildType EequipmentBuildType_0;

	// Token: 0x0400C9D0 RID: 51664
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400C9D1 RID: 51665
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400C9D2 RID: 51666
	[NonSerialized]
	public InventoryEquipment InventoryEquipment_0;
}
