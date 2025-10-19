using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x020020ED RID: 8429
public class GClass3971<T> : AssetPoolAbstractClass<T> where T : AssetPoolObject
{
	// Token: 0x0601079B RID: 67483 RVA: 0x0062E01C File Offset: 0x0062C21C
	public static Task Create(IEasyAssets easyAssets, ResourceKey resourceKey, int poolSize, Transform parentTransform, ResourceTypeStruct resourceType, PoolManagerClass.AssemblyType assemblyType, CancellationToken ct, TaskCompletionSource<GInterface503> completionSource, GDelegate62 yield)
	{
		GClass3971<T>.Struct1274 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.easyAssets = easyAssets;
		@struct.resourceKey = resourceKey;
		@struct.poolSize = poolSize;
		@struct.parentTransform = parentTransform;
		@struct.resourceType = resourceType;
		@struct.assemblyType = assemblyType;
		@struct.ct = ct;
		@struct.completionSource = completionSource;
		@struct.yield = yield;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3971<T>.Struct1274>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0601079C RID: 67484 RVA: 0x0062E0A4 File Offset: 0x0062C2A4
	public GClass3971(IEasyAssets easyAssets, ResourceKey resourceKey, Transform parentTransform, ResourceTypeStruct resourceType, PoolManagerClass.AssemblyType assemblyType) : base(parentTransform, resourceType, assemblyType)
	{
		this.IEasyAssets = easyAssets;
		base.ResourceKey = resourceKey;
		this.JobYieldClass.Name = this.PoolShortName + this.JobYieldClass.Name;
		this.JobYieldClass_1.Name = this.PoolShortName + this.JobYieldClass_1.Name;
		this.JobYieldClass_2.Name = this.PoolShortName + this.JobYieldClass_2.Name;
	}

	// Token: 0x17002B8B RID: 11147
	// (get) Token: 0x0601079D RID: 67485 RVA: 0x0022B669 File Offset: 0x00229869
	public override string PoolFullName
	{
		get
		{
			return base.ResourceKey.ToString();
		}
	}

	// Token: 0x17002B8C RID: 11148
	// (get) Token: 0x0601079E RID: 67486 RVA: 0x0022B676 File Offset: 0x00229876
	public override string PoolShortName
	{
		get
		{
			if (this.String_0 == null)
			{
				this.String_0 = (Path.GetFileName(base.ResourceKey.path) ?? string.Empty);
			}
			return this.String_0;
		}
	}

	// Token: 0x0601079F RID: 67487 RVA: 0x0022B6A5 File Offset: 0x002298A5
	public override GameObject GetOriginalGameObject(Transform parent)
	{
		return this.IEasyAssets.InstantiateAsset(base.ResourceKey, parent);
	}

	// Token: 0x0400CAED RID: 51949
	[NonSerialized]
	public IEasyAssets IEasyAssets;

	// Token: 0x0400CAEE RID: 51950
	[NonSerialized]
	public string String_0;
}
