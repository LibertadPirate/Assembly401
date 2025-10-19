using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x020020D7 RID: 8407
public class GClass3972 : GClass3971<PlayerPoolObject>
{
	// Token: 0x06010705 RID: 67333 RVA: 0x0062C898 File Offset: 0x0062AA98
	public static Task<GClass3972> Create(IEasyAssets easyAssets, ResourceKey resourceKey, int poolSize, Transform parentTransform, PoolManagerClass.AssemblyType assemblyType, GDelegate62 yield, CancellationToken ct)
	{
		GClass3972.Struct1260 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass3972>.Create();
		@struct.easyAssets = easyAssets;
		@struct.resourceKey = resourceKey;
		@struct.poolSize = poolSize;
		@struct.parentTransform = parentTransform;
		@struct.assemblyType = assemblyType;
		@struct.yield = yield;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3972.Struct1260>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010706 RID: 67334 RVA: 0x0022B0B5 File Offset: 0x002292B5
	public GClass3972(IEasyAssets easyAssets, ResourceKey resourceKey, Transform parentTransform, PoolManagerClass.AssemblyType assemblyType) : base(easyAssets, resourceKey, parentTransform, ResourceTypeStruct.Player, assemblyType)
	{
	}

	// Token: 0x17002B72 RID: 11122
	// (get) Token: 0x06010707 RID: 67335 RVA: 0x0022B0C7 File Offset: 0x002292C7
	public override string ContainerObjectName
	{
		get
		{
			return "DEFAULT_PLAYER_" + base.ContainerObjectName;
		}
	}
}
