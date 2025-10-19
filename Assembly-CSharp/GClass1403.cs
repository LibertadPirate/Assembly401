using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02000D43 RID: 3395
public class GClass1403 : ISerializer<LootItemPositionClass>, ISerializer<GClass1402>
{
	// Token: 0x060068D7 RID: 26839 RVA: 0x00428C5C File Offset: 0x00426E5C
	public LootItemPositionClass Deserialize()
	{
		LootItemPositionClass lootItemPositionClass;
		if (this.Customization != null)
		{
			lootItemPositionClass = new GClass1402
			{
				Customization = this.Customization,
				Side = this.Side,
				Bones = ClassTransformSync.ToUnity(this.Bones),
				ProfileID = this.CorpseProfileID,
				IsZombieCorpse = this.IsZombieCorpse
			};
		}
		else
		{
			lootItemPositionClass = new LootItemPositionClass();
		}
		lootItemPositionClass.Item = ((this.Items != null) ? Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.Items, false, null).Items[this.Root] : null);
		lootItemPositionClass.Id = this.Id;
		lootItemPositionClass.Position = this.Position.ToUnityVector3();
		lootItemPositionClass.Rotation = this.Rotation.ToUnityVector3();
		lootItemPositionClass.IsContainer = this.IsContainer;
		lootItemPositionClass.ValidProfiles = this.ValidProfiles;
		lootItemPositionClass.useGravity = this.useGravity;
		lootItemPositionClass.randomRotation = this.randomRotation;
		lootItemPositionClass.Shift = this.Shift;
		return lootItemPositionClass;
	}

	// Token: 0x060068D8 RID: 26840 RVA: 0x001BDD02 File Offset: 0x001BBF02
	public object Serialize(GClass1402 t)
	{
		((ISerializer<LootItemPositionClass>)this).Serialize(t);
		this.Customization = t.Customization;
		this.Side = t.Side;
		this.CorpseProfileID = t.ProfileID;
		this.Bones = ClassTransformSync.FromUnity(t.Bones);
		return this;
	}

	// Token: 0x060068D9 RID: 26841 RVA: 0x00428D64 File Offset: 0x00426F64
	public object Serialize_1(LootItemPositionClass t)
	{
		this.Id = t.Id;
		this.Position = t.Position;
		this.Rotation = t.Rotation;
		this.Root = t.Item.Id;
		this.Items = Singleton<ItemFactoryClass>.Instance.TreeToFlatItems(new Item[]
		{
			t.Item
		});
		this.IsContainer = t.IsContainer;
		this.ValidProfiles = t.ValidProfiles;
		this.useGravity = t.useGravity;
		this.randomRotation = t.randomRotation;
		this.Shift = t.Shift;
		return this;
	}

	// Token: 0x060068DA RID: 26842 RVA: 0x001BDD42 File Offset: 0x001BBF42
	public GClass1402 Deserialize_1()
	{
		return ((ISerializer<GClass1402>)this).Deserialize();
	}

	// Token: 0x04005C21 RID: 23585
	public string Id;

	// Token: 0x04005C22 RID: 23586
	public ClassVector3 Position;

	// Token: 0x04005C23 RID: 23587
	public ClassVector3 Rotation;

	// Token: 0x04005C24 RID: 23588
	public FlatItemsDataClass[] Items;

	// Token: 0x04005C25 RID: 23589
	public string Root;

	// Token: 0x04005C26 RID: 23590
	public bool IsContainer;

	// Token: 0x04005C27 RID: 23591
	public MongoID[] ValidProfiles;

	// Token: 0x04005C28 RID: 23592
	public bool useGravity;

	// Token: 0x04005C29 RID: 23593
	public bool randomRotation;

	// Token: 0x04005C2A RID: 23594
	public GClass2197 Customization;

	// Token: 0x04005C2B RID: 23595
	public EPlayerSide Side;

	// Token: 0x04005C2C RID: 23596
	public ClassTransformSync[] Bones;

	// Token: 0x04005C2D RID: 23597
	public string CorpseProfileID;

	// Token: 0x04005C2E RID: 23598
	public bool IsZombieCorpse;

	// Token: 0x04005C2F RID: 23599
	public ClassVector3 Shift = new ClassVector3();
}
