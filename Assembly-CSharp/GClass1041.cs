using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020009E5 RID: 2533
public class GClass1041
{
	// Token: 0x060052B7 RID: 21175 RVA: 0x003D5CF8 File Offset: 0x003D3EF8
	public void DisposeBody()
	{
		if (this.WeaponPrefab_0 != null)
		{
			AssetPoolObject.ReturnToPool(this.WeaponPrefab_0.gameObject, true);
			this.WeaponPrefab_0 = null;
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].Release();
		}
		this.List_0.Clear();
		this.HashSet_0.Clear();
		if (this.PlayerBody_0 != null)
		{
			this.PlayerBody_0.Dispose();
			UnityEngine.Object.DestroyImmediate(this.PlayerBody_0.gameObject);
			this.PlayerBody_0 = null;
		}
	}

	// Token: 0x060052B8 RID: 21176 RVA: 0x003D5D98 File Offset: 0x003D3F98
	public Task<PlayerBody> Show(GClass932 playerIconRequest)
	{
		GClass1041.Struct190 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<PlayerBody>.Create();
		@struct.gclass1041_0 = this;
		@struct.playerIconRequest = playerIconRequest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1041.Struct190>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060052B9 RID: 21177 RVA: 0x003D5DE4 File Offset: 0x003D3FE4
	public Task method_0(InventoryEquipment equipment)
	{
		GClass1041.Struct189 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1041_0 = this;
		@struct.equipment = equipment;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1041.Struct189>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060052BA RID: 21178 RVA: 0x003D5E30 File Offset: 0x003D4030
	public void method_1()
	{
		this.MenuPlayerPoser_0 = this.IEasyAssets.InstantiateAsset("assets/content/commonprefabs/menuplayer.bundle");
		this.GameObject_0 = this.MenuPlayerPoser_0.gameObject;
		this.PlayerBody_0 = this.GameObject_0.GetComponent<PlayerBody>();
		this.Animator_0 = this.MenuPlayerPoser_0.GetComponent<Animator>();
		UnityEngine.Object.DestroyImmediate(this.MenuPlayerPoser_0.GetComponent<CharacterController>());
	}

	// Token: 0x060052BB RID: 21179 RVA: 0x003D5E98 File Offset: 0x003D4098
	public Item method_2(InventoryEquipment equipment)
	{
		List<Slot> list = new List<Slot>();
		list.Add(equipment.GetSlot(EquipmentSlot.FirstPrimaryWeapon));
		list.Add(equipment.GetSlot(EquipmentSlot.SecondPrimaryWeapon));
		list.Add(equipment.GetSlot(EquipmentSlot.Holster));
		list.Add(equipment.GetSlot(EquipmentSlot.Scabbard));
		return list.Select(new Func<Slot, Item>(GClass1041.Class737.class737_0.method_2)).FirstOrDefault(new Func<Item, bool>(GClass1041.Class737.class737_0.method_3));
	}

	// Token: 0x060052BD RID: 21181 RVA: 0x001AF27A File Offset: 0x001AD47A
	[CompilerGenerated]
	public ResourceKey method_3(MongoID x)
	{
		return this.CustomizationSolverClass.GetBundle(x);
	}

	// Token: 0x060052BE RID: 21182 RVA: 0x001AF288 File Offset: 0x001AD488
	[CompilerGenerated]
	public bool method_4(ResourceKey x)
	{
		return x != null && !this.HashSet_0.Contains(x.path);
	}

	// Token: 0x060052BF RID: 21183 RVA: 0x001AF2A9 File Offset: 0x001AD4A9
	[CompilerGenerated]
	public string method_5(KeyValuePair<EBodyModelPart, MongoID> x)
	{
		ResourceKey watchPrefab = this.CustomizationSolverClass.GetWatchBundle(x.Value).WatchPrefab;
		if (watchPrefab == null)
		{
			return null;
		}
		return watchPrefab.path;
	}

	// Token: 0x060052C0 RID: 21184 RVA: 0x001AF2CD File Offset: 0x001AD4CD
	[CompilerGenerated]
	public bool method_6(string x)
	{
		return !string.IsNullOrEmpty(x) && !this.HashSet_0.Contains(x);
	}

	// Token: 0x060052C1 RID: 21185 RVA: 0x001AF2E8 File Offset: 0x001AD4E8
	[CompilerGenerated]
	public bool method_7(string x)
	{
		return !string.IsNullOrEmpty(x) && !this.HashSet_0.Contains(x);
	}

	// Token: 0x0400492E RID: 18734
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x0400492F RID: 18735
	[NonSerialized]
	public const int Int_1 = 0;

	// Token: 0x04004930 RID: 18736
	[NonSerialized]
	public const int Int_2 = 1;

	// Token: 0x04004931 RID: 18737
	[NonSerialized]
	public const int Int_3 = 2;

	// Token: 0x04004932 RID: 18738
	[NonSerialized]
	public const int Int_4 = 3;

	// Token: 0x04004933 RID: 18739
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_0;

	// Token: 0x04004934 RID: 18740
	[NonSerialized]
	public IAnimator Ianimator_0;

	// Token: 0x04004935 RID: 18741
	[NonSerialized]
	public IViewFilter IViewFilter;

	// Token: 0x04004936 RID: 18742
	[NonSerialized]
	public MenuPlayerPoser MenuPlayerPoser_0;

	// Token: 0x04004937 RID: 18743
	[NonSerialized]
	public PlayerBody PlayerBody_0;

	// Token: 0x04004938 RID: 18744
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04004939 RID: 18745
	[NonSerialized]
	public CustomizationSolverClass CustomizationSolverClass;

	// Token: 0x0400493A RID: 18746
	[NonSerialized]
	public IEasyAssets IEasyAssets;

	// Token: 0x0400493B RID: 18747
	[NonSerialized]
	public GClass2197 Gclass2197_0;

	// Token: 0x0400493C RID: 18748
	[NonSerialized]
	public PoolManagerClass PoolManagerClass;

	// Token: 0x0400493D RID: 18749
	[NonSerialized]
	public Animator Animator_0;

	// Token: 0x0400493E RID: 18750
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x0400493F RID: 18751
	[NonSerialized]
	public List<DependencyGraphClass<IEasyBundle>.GClass1661> List_0 = new List<DependencyGraphClass<IEasyBundle>.GClass1661>();

	// Token: 0x02002638 RID: 9784
	[CompilerGenerated]
	[Serializable]
	public class Class737
	{
		// Token: 0x060118F5 RID: 71925 RVA: 0x00236BDB File Offset: 0x00234DDB
		public string method_0(ResourceKey x)
		{
			return x.path;
		}

		// Token: 0x060118F6 RID: 71926 RVA: 0x00236BE3 File Offset: 0x00234DE3
		public string method_1(Item x)
		{
			return x.Prefab.path;
		}

		// Token: 0x060118F7 RID: 71927 RVA: 0x00236BF0 File Offset: 0x00234DF0
		public Item method_2(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x060118F8 RID: 71928 RVA: 0x00236BF8 File Offset: 0x00234DF8
		public bool method_3(Item x)
		{
			return x != null;
		}

		// Token: 0x0400DFB9 RID: 57273
		public static readonly GClass1041.Class737 class737_0 = new GClass1041.Class737();

		// Token: 0x0400DFBA RID: 57274
		public static Func<ResourceKey, string> func_0;

		// Token: 0x0400DFBB RID: 57275
		public static Func<Item, string> func_1;

		// Token: 0x0400DFBC RID: 57276
		public static Func<Slot, Item> func_2;

		// Token: 0x0400DFBD RID: 57277
		public static Func<Item, bool> func_3;
	}
}
