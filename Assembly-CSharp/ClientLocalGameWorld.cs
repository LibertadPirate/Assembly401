using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x02000774 RID: 1908
public class ClientLocalGameWorld : ClientGameWorld
{
	// Token: 0x06003F83 RID: 16259 RVA: 0x001A1E30 File Offset: 0x001A0030
	public override void Awake()
	{
		this.SpeedLimitsEnabled = true;
		base.Awake();
	}

	// Token: 0x06003F84 RID: 16260 RVA: 0x001A1E3F File Offset: 0x001A003F
	public override bool IsLocalGame()
	{
		return true;
	}

	// Token: 0x06003F85 RID: 16261 RVA: 0x001A1E42 File Offset: 0x001A0042
	public override void PlayerTick(float dt)
	{
		base.PlayerTick(dt);
		this.vmethod_1(dt);
	}

	// Token: 0x06003F86 RID: 16262 RVA: 0x001A1E52 File Offset: 0x001A0052
	public virtual void vmethod_1(float dt)
	{
		base.ClientSynchronizableObjectLogicProcessor.RemoveNonActiveAndStaticObjects();
		base.ClientSynchronizableObjectLogicProcessor.ManualUpdate(dt);
	}

	// Token: 0x06003F87 RID: 16263 RVA: 0x001A1E6B File Offset: 0x001A006B
	public override Task InitLevel(ItemFactoryClass itemFactory, ObjectsFactoryDataClass config, bool loadBundlesAndCreatePools = true, List<ResourceKey> resources = null, IProgress<LoadingProgressStruct> progress = null, CancellationToken ct = default(CancellationToken))
	{
		base.TriggersEmitter = new GClass3594();
		return base.InitLevel(itemFactory, config, loadBundlesAndCreatePools, resources, progress, ct);
	}
}
