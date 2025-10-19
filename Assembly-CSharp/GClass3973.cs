using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x020020D8 RID: 8408
public class GClass3973 : GClass3971<PlayerZombiePoolObject>
{
	// Token: 0x06010708 RID: 67336 RVA: 0x0062C910 File Offset: 0x0062AB10
	public static Task<GClass3973> Create(IEasyAssets easyAssets, ResourceKey resourceKey, int poolSize, Transform parentTransform, PoolManagerClass.AssemblyType assemblyType, GDelegate62 yield, CancellationToken ct)
	{
		GClass3973.Struct1261 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass3973>.Create();
		@struct.easyAssets = easyAssets;
		@struct.resourceKey = resourceKey;
		@struct.poolSize = poolSize;
		@struct.parentTransform = parentTransform;
		@struct.assemblyType = assemblyType;
		@struct.yield = yield;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3973.Struct1261>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010709 RID: 67337 RVA: 0x0022B0D9 File Offset: 0x002292D9
	public GClass3973(IEasyAssets easyAssets, ResourceKey resourceKey, Transform parentTransform, PoolManagerClass.AssemblyType assemblyType) : base(easyAssets, resourceKey, parentTransform, ResourceTypeStruct.Player, assemblyType)
	{
	}

	// Token: 0x17002B73 RID: 11123
	// (get) Token: 0x0601070A RID: 67338 RVA: 0x0022B0EB File Offset: 0x002292EB
	public override string ContainerObjectName
	{
		get
		{
			return "DEFAULT_PLAYER_ZOMBIE_" + base.ContainerObjectName;
		}
	}
}
