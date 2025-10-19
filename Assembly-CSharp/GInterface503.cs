using System;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x020020EC RID: 8428
public interface GInterface503 : IDisposable
{
	// Token: 0x0601078D RID: 67469
	void Push(AssetPoolObject poolObject);

	// Token: 0x17002B82 RID: 11138
	// (get) Token: 0x0601078E RID: 67470
	ResourceKey ResourceKey { get; }

	// Token: 0x0601078F RID: 67471
	GameObject PopOrCreate(bool poolShouldNotBeEmpty = false);

	// Token: 0x17002B83 RID: 11139
	// (get) Token: 0x06010790 RID: 67472
	bool IsDisposed { get; }

	// Token: 0x17002B84 RID: 11140
	// (get) Token: 0x06010791 RID: 67473
	PoolContainerObject ParentObject { get; }

	// Token: 0x06010792 RID: 67474
	Task ExpandPool(int objectsCoun, GDelegate62 yield, CancellationToken cancellationToken = default(CancellationToken), string reason = "");

	// Token: 0x17002B85 RID: 11141
	// (get) Token: 0x06010793 RID: 67475
	int CurrentPoolSize { get; }

	// Token: 0x17002B86 RID: 11142
	// (get) Token: 0x06010794 RID: 67476
	int FuturePoolSize { get; }

	// Token: 0x17002B87 RID: 11143
	// (get) Token: 0x06010795 RID: 67477
	int TotalCreatedObjectsCount { get; }

	// Token: 0x17002B88 RID: 11144
	// (get) Token: 0x06010796 RID: 67478
	string PoolShortName { get; }

	// Token: 0x17002B89 RID: 11145
	// (get) Token: 0x06010797 RID: 67479
	ResourceTypeStruct ResourceType { get; }

	// Token: 0x06010798 RID: 67480
	void QuickDispose();

	// Token: 0x06010799 RID: 67481
	void ReturnPoolObjects();

	// Token: 0x17002B8A RID: 11146
	// (get) Token: 0x0601079A RID: 67482
	bool IsWillBeDestroyedByParent { get; }
}
