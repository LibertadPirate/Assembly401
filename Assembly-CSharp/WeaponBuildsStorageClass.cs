using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.HandBook;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020020C1 RID: 8385
public class WeaponBuildsStorageClass
{
	// Token: 0x17002B5D RID: 11101
	// (get) Token: 0x0601061F RID: 67103 RVA: 0x0022A65E File Offset: 0x0022885E
	public Dictionary<MongoID, WeaponBuildClass> Dictionary_0 { get; }

	// Token: 0x17002B5E RID: 11102
	[CanBeNull]
	public WeaponBuildClass this[MongoID id]
	{
		get
		{
			return this.Dictionary_0[id];
		}
	}

	// Token: 0x06010621 RID: 67105 RVA: 0x006289B4 File Offset: 0x00626BB4
	[CanBeNull]
	public WeaponBuildClass FindByName(string name)
	{
		WeaponBuildsStorageClass.Class3491 @class = new WeaponBuildsStorageClass.Class3491();
		@class.name = name;
		return this.Dictionary_0.FirstOrDefault(new Func<KeyValuePair<MongoID, WeaponBuildClass>, bool>(@class.method_0)).Value;
	}

	// Token: 0x06010622 RID: 67106 RVA: 0x006289F0 File Offset: 0x00626BF0
	public WeaponBuildsStorageClass(ISession session, Dictionary<MongoID, WeaponBuildClass> builds)
	{
		this.ISession = session;
		this.HandbookClass = Singleton<HandbookClass>.Instance;
		this.Dictionary_0 = builds;
		foreach (KeyValuePair<MongoID, WeaponBuildClass> keyValuePair in this.Dictionary_0)
		{
			this.method_4(keyValuePair.Value);
		}
	}

	// Token: 0x06010623 RID: 67107 RVA: 0x00628A6C File Offset: 0x00626C6C
	public void AddItemPresets(GClass1405[] itemPresets)
	{
		foreach (WeaponBuildClass weaponBuildClass in itemPresets.Select(new Func<GClass1405, WeaponBuildClass>(this.method_0)))
		{
			if (!this.Dictionary_0.ContainsKey(weaponBuildClass.Id))
			{
				this.Dictionary_0.Add(weaponBuildClass.Id, weaponBuildClass);
			}
		}
		foreach (KeyValuePair<MongoID, WeaponBuildClass> keyValuePair in this.Dictionary_0)
		{
			MongoID mongoID;
			WeaponBuildClass weaponBuildClass2;
			keyValuePair.Deconstruct(out mongoID, out weaponBuildClass2);
			WeaponBuildClass build = weaponBuildClass2;
			this.method_4(build);
		}
	}

	// Token: 0x06010624 RID: 67108 RVA: 0x00628B38 File Offset: 0x00626D38
	[CanBeNull]
	public WeaponBuildClass FindBuild(Item item)
	{
		GClass3248 gclass = item as GClass3248;
		if (gclass == null)
		{
			return null;
		}
		List<string> list = gclass.GetAllItemsFromCollection().Where(new Func<Item, bool>(WeaponBuildsStorageClass.Class3490.class3490_0.method_0)).Select(new Func<Item, string>(WeaponBuildsStorageClass.Class3490.class3490_0.method_1)).ToList<string>();
		list.Add(item.StringTemplateId);
		foreach (WeaponBuildClass weaponBuildClass in this.Dictionary_0.Values)
		{
			if (weaponBuildClass.IncludedItems.SequenceEqual(list))
			{
				return weaponBuildClass;
			}
		}
		return null;
	}

	// Token: 0x06010625 RID: 67109 RVA: 0x00628C10 File Offset: 0x00626E10
	public WeaponBuildClass method_0(GClass1405 preset)
	{
		return new WeaponBuildClass(new MongoID(this.ISession.Profile), string.Empty, preset.Item.ShortName.Localized(null) + " " + preset.BuildName, preset.Item.CloneItemWithSameId<Item>(), true);
	}

	// Token: 0x06010626 RID: 67110 RVA: 0x00628C64 File Offset: 0x00626E64
	[CanBeNull]
	public EntityNodeClass method_1(WeaponBuildClass build)
	{
		EntityNodeClass entityNodeClass = this.HandbookClass[build.Item.TemplateId];
		if (entityNodeClass == null)
		{
			Debug.LogErrorFormat("Found parent from build is null: {0}, name: {1}", new object[]
			{
				build.Item.TemplateId,
				build.Item.ShortName.Localized(null)
			});
			return null;
		}
		return new EntityNodeClass
		{
			Data = new HandbookData
			{
				Name = build.HandbookName,
				Item = build.Item,
				Id = build.Id,
				Type = ENodeType.Item,
				ParentId = entityNodeClass.Data.Id,
				FromBuild = true
			},
			Count = 1,
			Depth = entityNodeClass.Depth + 1
		};
	}

	// Token: 0x06010627 RID: 67111 RVA: 0x00628D38 File Offset: 0x00626F38
	public Task<IResult> SaveBuild(WeaponBuildClass build)
	{
		WeaponBuildsStorageClass.Struct1250 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.WeaponBuildsStorageClass = this;
		@struct.build = build;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WeaponBuildsStorageClass.Struct1250>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010628 RID: 67112 RVA: 0x00628D84 File Offset: 0x00626F84
	public void method_2(WeaponBuildClass weaponBuild)
	{
		Debug.Log("Added to builds [" + weaponBuild.HandbookName + "]");
		if (this.Dictionary_0.ContainsKey(weaponBuild.Id))
		{
			this.method_3(weaponBuild.Id);
		}
		this.Dictionary_0[weaponBuild.Id] = weaponBuild;
		this.method_4(weaponBuild);
	}

	// Token: 0x06010629 RID: 67113 RVA: 0x00628DE4 File Offset: 0x00626FE4
	public Task<IResult> RemoveBuild(MongoID buildId)
	{
		WeaponBuildsStorageClass.Struct1249 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.WeaponBuildsStorageClass = this;
		@struct.buildId = buildId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WeaponBuildsStorageClass.Struct1249>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0601062A RID: 67114 RVA: 0x00628E30 File Offset: 0x00627030
	public void method_3(MongoID buildId)
	{
		EntityNodeClass entityNodeClass = this.HandbookClass.WeaponNodesWithParent[buildId];
		if (entityNodeClass == null)
		{
			Debug.LogError(string.Format("Node not found: {0}", buildId));
			return;
		}
		EntityNodeClass entityNodeClass2 = this.HandbookClass.WeaponNodesWithParent[entityNodeClass.Data.ParentId];
		if (entityNodeClass2 == null)
		{
			Debug.LogError("Found node is null for [" + entityNodeClass.Data.ParentId + "]");
			return;
		}
		if (!entityNodeClass2.RemoveChildren(entityNodeClass))
		{
			Debug.LogError("Found in children node is null for [" + entityNodeClass.Data.Id + "]");
			return;
		}
		entityNodeClass2.UpdateViewedStatusRecursively();
		Singleton<ItemFactoryClass>.Instance.RemoveCachedItemName(this.Dictionary_0[buildId].ItemIconName);
		this.HandbookClass.WeaponNodesWithParent.RemoveVirtual(entityNodeClass.Data.Id);
	}

	// Token: 0x0601062B RID: 67115 RVA: 0x00628F14 File Offset: 0x00627114
	public void method_4(WeaponBuildClass build)
	{
		EntityNodeClass entityNodeClass = this.method_1(build);
		if (entityNodeClass == null)
		{
			Debug.LogError("Node from build is null");
			return;
		}
		this.HandbookClass.WeaponNodesWithParent.AddVirtual(entityNodeClass.Data.Id, entityNodeClass);
		EntityNodeClass entityNodeClass2 = this.HandbookClass.WeaponNodesWithParent[entityNodeClass.Data.ParentId];
		if (entityNodeClass2 == null)
		{
			return;
		}
		entityNodeClass.Parent = entityNodeClass2;
		entityNodeClass.New = false;
		entityNodeClass2.ReplaceChildren(entityNodeClass);
	}

	// Token: 0x0400C9DD RID: 51677
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<MongoID, WeaponBuildClass> Dictionary_0_1;

	// Token: 0x0400C9DE RID: 51678
	[NonSerialized]
	public ISession ISession;

	// Token: 0x0400C9DF RID: 51679
	[NonSerialized]
	public HandbookClass HandbookClass;

	// Token: 0x02003829 RID: 14377
	[CompilerGenerated]
	[Serializable]
	public class Class3490
	{
		// Token: 0x0601570B RID: 87819 RVA: 0x00261537 File Offset: 0x0025F737
		public bool method_0(Item x)
		{
			return x is Mod && !(x is MagazineItemClass);
		}

		// Token: 0x0601570C RID: 87820 RVA: 0x0026154F File Offset: 0x0025F74F
		public string method_1(Item x)
		{
			return x.StringTemplateId;
		}

		// Token: 0x040122F0 RID: 74480
		public static readonly WeaponBuildsStorageClass.Class3490 class3490_0 = new WeaponBuildsStorageClass.Class3490();

		// Token: 0x040122F1 RID: 74481
		public static Func<Item, bool> func_0;

		// Token: 0x040122F2 RID: 74482
		public static Func<Item, string> func_1;
	}

	// Token: 0x0200382A RID: 14378
	[CompilerGenerated]
	public class Class3491
	{
		// Token: 0x0601570E RID: 87822 RVA: 0x0026155F File Offset: 0x0025F75F
		public bool method_0(KeyValuePair<MongoID, WeaponBuildClass> x)
		{
			return x.Value.HandbookName == this.name;
		}

		// Token: 0x040122F3 RID: 74483
		public string name;
	}
}
