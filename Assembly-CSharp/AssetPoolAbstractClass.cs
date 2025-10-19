using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.Jobs;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x020020EF RID: 8431
public abstract class AssetPoolAbstractClass<T> : GInterface503, IDisposable where T : AssetPoolObject
{
	// Token: 0x17002B8F RID: 11151
	// (get) Token: 0x060107A5 RID: 67493 RVA: 0x0022B732 File Offset: 0x00229932
	// (set) Token: 0x060107A6 RID: 67494 RVA: 0x0022B73A File Offset: 0x0022993A
	public ResourceKey ResourceKey { get; set; }

	// Token: 0x17002B90 RID: 11152
	// (get) Token: 0x060107A7 RID: 67495 RVA: 0x0022B743 File Offset: 0x00229943
	// (set) Token: 0x060107A8 RID: 67496 RVA: 0x0022B74B File Offset: 0x0022994B
	public ResourceTypeStruct ResourceType { get; set; }

	// Token: 0x17002B91 RID: 11153
	// (get) Token: 0x060107A9 RID: 67497 RVA: 0x0022B754 File Offset: 0x00229954
	// (set) Token: 0x060107AA RID: 67498 RVA: 0x0022B75C File Offset: 0x0022995C
	public bool IsWillBeDestroyedByParent { get; set; }

	// Token: 0x17002B92 RID: 11154
	// (get) Token: 0x060107AB RID: 67499 RVA: 0x0022B765 File Offset: 0x00229965
	// (set) Token: 0x060107AC RID: 67500 RVA: 0x0022B76D File Offset: 0x0022996D
	public bool DontDestroy { get; set; }

	// Token: 0x17002B93 RID: 11155
	// (get) Token: 0x060107AD RID: 67501 RVA: 0x0022B776 File Offset: 0x00229976
	// (set) Token: 0x060107AE RID: 67502 RVA: 0x0022B77E File Offset: 0x0022997E
	public bool IsDisposed { get; set; }

	// Token: 0x17002B94 RID: 11156
	// (get) Token: 0x060107AF RID: 67503 RVA: 0x0022B787 File Offset: 0x00229987
	// (set) Token: 0x060107B0 RID: 67504 RVA: 0x0022B78F File Offset: 0x0022998F
	public int TotalCreatedObjectsCount { get; set; }

	// Token: 0x17002B95 RID: 11157
	// (get) Token: 0x060107B1 RID: 67505 RVA: 0x0022B798 File Offset: 0x00229998
	public int CurrentPoolSize
	{
		get
		{
			return this.Stack_0.Count;
		}
	}

	// Token: 0x17002B96 RID: 11158
	// (get) Token: 0x060107B2 RID: 67506 RVA: 0x0022B7A5 File Offset: 0x002299A5
	public int FuturePoolSize
	{
		get
		{
			return this.Stack_0.Count + this.Int_0;
		}
	}

	// Token: 0x17002B97 RID: 11159
	// (get) Token: 0x060107B3 RID: 67507
	public abstract string PoolFullName { get; }

	// Token: 0x17002B98 RID: 11160
	// (get) Token: 0x060107B4 RID: 67508
	public abstract string PoolShortName { get; }

	// Token: 0x060107B5 RID: 67509
	public abstract GameObject GetOriginalGameObject(Transform parent);

	// Token: 0x17002B99 RID: 11161
	// (get) Token: 0x060107B6 RID: 67510 RVA: 0x0022B7B9 File Offset: 0x002299B9
	// (set) Token: 0x060107B7 RID: 67511 RVA: 0x0022B7C1 File Offset: 0x002299C1
	public PoolContainerObject ParentObject { get; set; }

	// Token: 0x17002B9A RID: 11162
	// (get) Token: 0x060107B8 RID: 67512 RVA: 0x0062E1A0 File Offset: 0x0062C3A0
	public GameObject GameObject_0
	{
		get
		{
			if (this.GameObject_1 == null)
			{
				this.GameObject_1 = new GameObject("InactiveGameObject");
				this.GameObject_1.SetActive(false);
				this.GameObject_1.transform.parent = this.ParentObject.transform;
			}
			return this.GameObject_1;
		}
	}

	// Token: 0x17002B9B RID: 11163
	// (get) Token: 0x060107B9 RID: 67513 RVA: 0x0022B7CA File Offset: 0x002299CA
	public bool Boolean_0
	{
		get
		{
			return GClass3975.IsGameObjectActiveInPool(typeof(T));
		}
	}

	// Token: 0x060107BA RID: 67514 RVA: 0x0062E1F8 File Offset: 0x0062C3F8
	public Task method_0(JobYieldClass jobYield)
	{
		AssetPoolAbstractClass<T>.Struct1281 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.jobYield = jobYield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1281>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107BB RID: 67515 RVA: 0x0062E244 File Offset: 0x0062C444
	public Task method_1(JobYieldClass jobYield)
	{
		AssetPoolAbstractClass<T>.Struct1282 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.jobYield = jobYield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1282>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107BC RID: 67516 RVA: 0x0062E290 File Offset: 0x0062C490
	public Task method_2(GameObject gameObject, JobYieldClass yield)
	{
		AssetPoolAbstractClass<T>.Struct1276 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.gameObject = gameObject;
		@struct.yield = yield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1276>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107BD RID: 67517 RVA: 0x0062E2E4 File Offset: 0x0062C4E4
	public void method_3()
	{
		if (!this.Bool_3)
		{
			if (this.JobYieldClass.IsInProgress)
			{
				PoolManagerClass.Logger.LogWarnFields(new object[]
				{
					"Initial stage is still in progress. Perform force finish.",
					this.PoolShortName
				});
				this.JobYieldClass.ForceFinish();
				return;
			}
			PoolManagerClass.Logger.LogWarnFields(new object[]
			{
				"Initial stage is not run yet. Perform initialization.",
				this.PoolShortName
			});
			this.method_0(this.JobYieldClass.WithPriority(EJobPriority.Immediate)).HandleExceptions(this.PoolShortName);
		}
	}

	// Token: 0x17002B9C RID: 11164
	// (get) Token: 0x060107BE RID: 67518 RVA: 0x0022B7DB File Offset: 0x002299DB
	public virtual string ContainerObjectName
	{
		get
		{
			return this.PoolShortName;
		}
	}

	// Token: 0x060107BF RID: 67519 RVA: 0x0062E374 File Offset: 0x0062C574
	public Task ExpandPool(int objectsCount, GDelegate62 yield, CancellationToken cancellationToken = default(CancellationToken), string reason = "")
	{
		AssetPoolAbstractClass<T>.Struct1279 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.objectsCount = objectsCount;
		@struct.yield = yield;
		@struct.cancellationToken = cancellationToken;
		@struct.reason = reason;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1279>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107C0 RID: 67520 RVA: 0x0062E3D8 File Offset: 0x0062C5D8
	public Task method_4(int objectsCount, Transform parentTransform, GDelegate62 yield, CancellationToken cancellationToken)
	{
		AssetPoolAbstractClass<T>.Struct1280 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.objectsCount = objectsCount;
		@struct.yield = yield;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1280>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107C1 RID: 67521 RVA: 0x0062E434 File Offset: 0x0062C634
	public AssetPoolAbstractClass(Transform parentTransform, ResourceTypeStruct resourceType, PoolManagerClass.AssemblyType assemblyType)
	{
		this.Transform_0 = parentTransform;
		this.ResourceType = resourceType;
		this.AssemblyType_0 = assemblyType;
		this.Stack_0 = new Stack<T>();
		this.JobYieldClass = new JobYieldClass("_initialStageJob");
		this.JobYieldClass_1 = new JobYieldClass("_createPoolObjectJob");
		this.JobYieldClass_2 = new JobYieldClass("_createPoolObjectJobImmediate").WithPriority(EJobPriority.Immediate);
	}

	// Token: 0x060107C2 RID: 67522 RVA: 0x0062E4A0 File Offset: 0x0062C6A0
	public Task method_5(JobYieldClass jobYield)
	{
		AssetPoolAbstractClass<T>.Struct1277 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.jobYield = jobYield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1277>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107C3 RID: 67523 RVA: 0x0062E4EC File Offset: 0x0062C6EC
	public Task method_6(JobYieldClass jobYield)
	{
		AssetPoolAbstractClass<T>.Struct1278 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3970_0 = this;
		@struct.jobYield = jobYield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AssetPoolAbstractClass<T>.Struct1278>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107C4 RID: 67524 RVA: 0x0062E538 File Offset: 0x0062C738
	public void method_7(T poolObject)
	{
		if (this.Boolean_0)
		{
			poolObject.SetOriginalComponentsEnabled(false);
			poolObject.transform.position = AssetPoolAbstractClass<T>.Vector3_0;
		}
		else
		{
			poolObject.gameObject.SetActive(false);
		}
		if (this.Stack_0.Contains(poolObject))
		{
			PoolManagerClass.Logger.ErrorObjectIsAlreadyInPool<T>(poolObject);
			return;
		}
		this.Stack_0.Push(poolObject);
		this.ParentObject.AddToContainer(poolObject);
		if (this.Int_0 > 0)
		{
			this.Int_0--;
		}
	}

	// Token: 0x060107C5 RID: 67525 RVA: 0x0062E5D0 File Offset: 0x0062C7D0
	public GameObject PopOrCreate(bool poolShouldNotBeEmpty = false)
	{
		if (poolShouldNotBeEmpty)
		{
			this.Int_2 = Mathf.Max(0, this.Int_2 - 1);
		}
		if (this.Stack_0.Count - this.Int_2 > 0)
		{
			T t = this.Stack_0.Pop();
			this.ParentObject.RemoveFromContainer(t);
			if (this.Boolean_0)
			{
				t.SetOriginalComponentsEnabled(true);
			}
			t.OnGetFromPool();
			t.gameObject.transform.position = Vector3.down * 1000f;
			return t.gameObject;
		}
		if (poolShouldNotBeEmpty)
		{
			PoolManagerClass.Logger.LogErrorFields(new object[]
			{
				"Fail to create object. Preventing stack overflow.",
				this.PoolShortName
			});
			return null;
		}
		bool flag = false;
		this.Int_2++;
		if (this.JobYieldClass_1.IsInProgress)
		{
			PoolManagerClass.Logger.LogWarnFields(new object[]
			{
				"Get from empty pool. Force finishing current create pool object job.",
				this.PoolShortName,
				"QueuedExpandCount",
				this.Int_0
			});
			if (!this.JobYieldClass_1.ForceFinish())
			{
				PoolManagerClass.Logger.LogErrorFields(new object[]
				{
					"Fail to force finish current current create pool object job.",
					this.PoolShortName
				});
				this.JobYieldClass_1.End();
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			PoolManagerClass.Logger.LogWarnFields(new object[]
			{
				"Get from empty pool. Perform immediate creation.",
				this.PoolShortName,
				"QueuedExpandCount",
				this.Int_0
			});
			this.method_5(this.JobYieldClass_2).HandleExceptions(this.PoolShortName);
		}
		GameObject gameObject = this.PopOrCreate(true);
		gameObject.transform.position = Vector3.down * 1000f;
		return gameObject;
	}

	// Token: 0x060107C6 RID: 67526 RVA: 0x0062E7A4 File Offset: 0x0062C9A4
	public void ReturnPoolObjects()
	{
		foreach (T t in this.Stack_0)
		{
			AssetPoolObject.ReturnToPool(t, true);
		}
	}

	// Token: 0x060107C7 RID: 67527 RVA: 0x0062E7FC File Offset: 0x0062C9FC
	public void Dispose()
	{
		this.method_8();
		while (this.Stack_0.Count > 0)
		{
			T t = this.Stack_0.Pop();
			if (null != t)
			{
				t.Destroy<T>(this);
			}
			else
			{
				PoolManagerClass.Logger.LogError("<b>[{0}]</b> has already destroyed object", new object[]
				{
					this
				});
			}
		}
		UnityEngine.Object.DestroyImmediate(this.ParentObject.gameObject);
	}

	// Token: 0x060107C8 RID: 67528 RVA: 0x0022B7E3 File Offset: 0x002299E3
	public void QuickDispose()
	{
		this.method_8();
		this.IsWillBeDestroyedByParent = true;
	}

	// Token: 0x060107C9 RID: 67529 RVA: 0x0062E870 File Offset: 0x0062CA70
	public void method_8()
	{
		if (this.IsDisposed)
		{
			throw new ObjectDisposedException("AssetsPool");
		}
		PoolManagerClass.Logger.LogInfoFields(new object[]
		{
			"Pool dispose",
			this.PoolShortName
		});
		this.Int_0 = 0;
		this.IsDisposed = true;
		if (this.JobYieldClass.IsInProgress)
		{
			PoolManagerClass.Logger.LogWarnFields(new object[]
			{
				"Disposing: Initial stage is still in progress. Cancel.",
				this.PoolShortName
			});
			this.JobYieldClass.Cancel(false);
		}
		if (this.JobYieldClass_1.IsInProgress)
		{
			PoolManagerClass.Logger.LogWarnFields(new object[]
			{
				"Disposing: Creating pool object is still in progress. Cancel.",
				this.PoolShortName
			});
			this.JobYieldClass_1.Cancel(false);
		}
	}

	// Token: 0x060107CA RID: 67530 RVA: 0x0022B7F2 File Offset: 0x002299F2
	public override string ToString()
	{
		return this.PoolShortName;
	}

	// Token: 0x060107CB RID: 67531 RVA: 0x0022B7FA File Offset: 0x002299FA
	public void Push(AssetPoolObject poolObject)
	{
		this.method_7((T)((object)poolObject));
	}

	// Token: 0x0400CAF0 RID: 51952
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400CAF1 RID: 51953
	[CompilerGenerated]
	[NonSerialized]
	public ResourceKey ResourceKey_0;

	// Token: 0x0400CAF2 RID: 51954
	[CompilerGenerated]
	[NonSerialized]
	public ResourceTypeStruct ResourceTypeStruct;

	// Token: 0x0400CAF3 RID: 51955
	[NonSerialized]
	public PoolManagerClass.AssemblyType AssemblyType_0;

	// Token: 0x0400CAF4 RID: 51956
	[NonSerialized]
	public Stack<T> Stack_0;

	// Token: 0x0400CAF5 RID: 51957
	[NonSerialized]
	public GameObject GameObject_0_1;

	// Token: 0x0400CAF6 RID: 51958
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400CAF7 RID: 51959
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CAF8 RID: 51960
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CAF9 RID: 51961
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400CAFA RID: 51962
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CAFB RID: 51963
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400CAFC RID: 51964
	[CompilerGenerated]
	[NonSerialized]
	public PoolContainerObject PoolContainerObject_0;

	// Token: 0x0400CAFD RID: 51965
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400CAFE RID: 51966
	[NonSerialized]
	public JobYieldClass JobYieldClass;

	// Token: 0x0400CAFF RID: 51967
	[NonSerialized]
	public JobYieldClass JobYieldClass_1;

	// Token: 0x0400CB00 RID: 51968
	[NonSerialized]
	public JobYieldClass JobYieldClass_2;

	// Token: 0x0400CB01 RID: 51969
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400CB02 RID: 51970
	[NonSerialized]
	public int Int_2;

	// Token: 0x0400CB03 RID: 51971
	[NonSerialized]
	public GameObject GameObject_1;

	// Token: 0x0400CB04 RID: 51972
	[NonSerialized]
	public static Vector3 Vector3_0 = new Vector3(0f, -9999f, 0f);
}
