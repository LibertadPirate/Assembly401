using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Builds;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020020BF RID: 8383
public class EquipmentBuildsStorageClass
{
	// Token: 0x17002B57 RID: 11095
	// (get) Token: 0x0601060A RID: 67082 RVA: 0x0022A52A File Offset: 0x0022872A
	public IReadOnlyDictionary<MongoID, GClass3953> EquipmentBuilds
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x17002B58 RID: 11096
	// (get) Token: 0x0601060B RID: 67083 RVA: 0x0022A532 File Offset: 0x00228732
	// (set) Token: 0x0601060C RID: 67084 RVA: 0x0022A544 File Offset: 0x00228744
	public string LastEquippedPresetName
	{
		get
		{
			return this.String_1 ?? this.method_0();
		}
		set
		{
			this.String_1 = value;
		}
	}

	// Token: 0x17002B59 RID: 11097
	// (get) Token: 0x0601060D RID: 67085 RVA: 0x0022A54D File Offset: 0x0022874D
	public bool HasCustomBuilds
	{
		get
		{
			return this.Dictionary_0.Values.Count(new Func<GClass3953, bool>(EquipmentBuildsStorageClass.Class3487.class3487_0.method_0)) > 0;
		}
	}

	// Token: 0x0601060E RID: 67086 RVA: 0x0022A581 File Offset: 0x00228781
	public EquipmentBuildsStorageClass(ISession session, Dictionary<MongoID, GClass3953> builds)
	{
		this.ISession = session;
		this.Dictionary_0 = builds;
	}

	// Token: 0x0601060F RID: 67087 RVA: 0x0062874C File Offset: 0x0062694C
	[CanBeNull]
	public GClass3953 FindCustomBuildByName(string name)
	{
		EquipmentBuildsStorageClass.Class3488 @class = new EquipmentBuildsStorageClass.Class3488();
		@class.name = name;
		return this.Dictionary_0.FirstOrDefault(new Func<KeyValuePair<MongoID, GClass3953>, bool>(@class.method_0)).Value;
	}

	// Token: 0x06010610 RID: 67088 RVA: 0x00628788 File Offset: 0x00626988
	public string method_0()
	{
		int num = 1;
		while (this.FindCustomBuildByName(string.Format("NEW PRESET {0}", num)) != null)
		{
			num++;
		}
		return string.Format("NEW PRESET {0}", num);
	}

	// Token: 0x06010611 RID: 67089 RVA: 0x006287C8 File Offset: 0x006269C8
	public void SearchBuildOnRagfair(BuildItemSearchValue buildSearch)
	{
		this.ISession.RagFair.CancellableFilters.Store();
		this.ISession.RagFair.CancellableFilters.Clear();
		this.ISession.RagFair.ExternalRagfairSearch(new GClass3943(EFilterType.BuildItems, buildSearch, true));
	}

	// Token: 0x06010612 RID: 67090 RVA: 0x00628818 File Offset: 0x00626A18
	public Task<IResult> SaveBuild(GClass3953 build)
	{
		EquipmentBuildsStorageClass.Struct1248 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.EquipmentBuildsStorageClass = this;
		@struct.build = build;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<EquipmentBuildsStorageClass.Struct1248>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010613 RID: 67091 RVA: 0x0022A597 File Offset: 0x00228797
	public void method_1(GClass3953 equipmentBuild)
	{
		Debug.Log("Added to builds [" + equipmentBuild.Name + "]");
		this.Dictionary_0[equipmentBuild.Id] = equipmentBuild;
	}

	// Token: 0x06010614 RID: 67092 RVA: 0x00628864 File Offset: 0x00626A64
	public Task<IResult> RemoveBuild(MongoID buildId)
	{
		EquipmentBuildsStorageClass.Struct1247 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.EquipmentBuildsStorageClass = this;
		@struct.buildId = buildId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<EquipmentBuildsStorageClass.Struct1247>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400C9D3 RID: 51667
	[NonSerialized]
	public const string String_0 = "NEW PRESET {0}";

	// Token: 0x0400C9D4 RID: 51668
	[NonSerialized]
	public Dictionary<MongoID, GClass3953> Dictionary_0;

	// Token: 0x0400C9D5 RID: 51669
	[NonSerialized]
	public ISession ISession;

	// Token: 0x0400C9D6 RID: 51670
	[NonSerialized]
	public string String_1;

	// Token: 0x02003824 RID: 14372
	[CompilerGenerated]
	[Serializable]
	public class Class3487
	{
		// Token: 0x060156FE RID: 87806 RVA: 0x00261494 File Offset: 0x0025F694
		public bool method_0(GClass3953 build)
		{
			return build.BuildType == EEquipmentBuildType.Custom;
		}

		// Token: 0x040122E0 RID: 74464
		public static readonly EquipmentBuildsStorageClass.Class3487 class3487_0 = new EquipmentBuildsStorageClass.Class3487();

		// Token: 0x040122E1 RID: 74465
		public static Func<GClass3953, bool> func_0;
	}

	// Token: 0x02003825 RID: 14373
	[CompilerGenerated]
	public class Class3488
	{
		// Token: 0x06015700 RID: 87808 RVA: 0x002614A7 File Offset: 0x0025F6A7
		public bool method_0(KeyValuePair<MongoID, GClass3953> x)
		{
			return x.Value.Name == this.name && x.Value.BuildType == EEquipmentBuildType.Custom;
		}

		// Token: 0x040122E2 RID: 74466
		public string name;
	}
}
