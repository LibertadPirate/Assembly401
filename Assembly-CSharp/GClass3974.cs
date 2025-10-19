using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x020020EE RID: 8430
public class GClass3974<T> : AssetPoolAbstractClass<T> where T : AssetPoolObject
{
	// Token: 0x060107A0 RID: 67488 RVA: 0x0062E130 File Offset: 0x0062C330
	public static Task Create(T originalObject, int poolSize, Transform parentTransform, TaskCompletionSource<GInterface503> completionSource, GDelegate62 yield, CancellationToken ct)
	{
		GClass3974<T>.Struct1275 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.originalObject = originalObject;
		@struct.poolSize = poolSize;
		@struct.parentTransform = parentTransform;
		@struct.completionSource = completionSource;
		@struct.yield = yield;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3974<T>.Struct1275>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060107A1 RID: 67489 RVA: 0x0022B6B9 File Offset: 0x002298B9
	public GClass3974(T originalObject, Transform parentTransform) : base(parentTransform, ResourceTypeStruct.Other, PoolManagerClass.AssemblyType.Nevermind)
	{
		this.Gparam_1 = originalObject;
	}

	// Token: 0x17002B8D RID: 11149
	// (get) Token: 0x060107A2 RID: 67490 RVA: 0x0022B6CF File Offset: 0x002298CF
	public override string PoolFullName
	{
		get
		{
			if (this.Gparam_1 == null)
			{
				PoolManagerClass.Logger.LogError("There is no OriginalObject in this pool", Array.Empty<object>());
				return string.Empty;
			}
			return this.Gparam_1.name;
		}
	}

	// Token: 0x17002B8E RID: 11150
	// (get) Token: 0x060107A3 RID: 67491 RVA: 0x0022B70E File Offset: 0x0022990E
	public override string PoolShortName
	{
		get
		{
			return this.PoolFullName + " Pool";
		}
	}

	// Token: 0x060107A4 RID: 67492 RVA: 0x0022B720 File Offset: 0x00229920
	public override GameObject GetOriginalGameObject(Transform parent)
	{
		return this.Gparam_1.gameObject;
	}

	// Token: 0x0400CAEF RID: 51951
	[NonSerialized]
	public T Gparam_1;
}
