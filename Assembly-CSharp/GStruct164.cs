using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000F66 RID: 3942
public struct GStruct164 : IDisposable
{
	// Token: 0x1700122F RID: 4655
	// (get) Token: 0x06007BF8 RID: 31736 RVA: 0x001CAE6E File Offset: 0x001C906E
	// (set) Token: 0x06007BF9 RID: 31737 RVA: 0x001CAE76 File Offset: 0x001C9076
	public int PriorityCounter { readonly get; set; }

	// Token: 0x17001230 RID: 4656
	// (get) Token: 0x06007BFA RID: 31738 RVA: 0x0046950C File Offset: 0x0046770C
	public bool HasData
	{
		get
		{
			return this.InteractiveObjectsStatusPacket != null || this.UpdateExfiltrationPointPacket != null || this.LampChangeStatePacket != null || this.WindowHitPacket != null || this.LootSyncPackets.Count > 0 || this.CorpseSyncPackets.Count > 0 || this.GrenadeSyncPackets.Count > 0 || this.ArtilleryShellSyncPackets.Count > 0 || this.PlatformSyncPackets.Count > 0 || this.BorderZonePackets.Count > 0 || this.SynchronizableObjectPackets.Count > 0;
		}
	}

	// Token: 0x06007BFB RID: 31739 RVA: 0x004695B4 File Offset: 0x004677B4
	public static GStruct164 Create()
	{
		return new GStruct164
		{
			LootSyncPackets = GClass1713.LootSyncPacketsPool.Withdraw(),
			CorpseSyncPackets = GClass1713.CorpseSyncPacketsPool.Withdraw(),
			GrenadeSyncPackets = GClass1713.GrenadeSyncPacketsPool.Withdraw(),
			ArtilleryShellSyncPackets = GClass1713.ArtilleryShellSyncPacketPool.Withdraw(),
			PlatformSyncPackets = GClass1713.PlatformSyncPacketsPool.Withdraw(),
			BorderZonePackets = GClass1713.BorderZonePacketsPool.Withdraw(),
			SynchronizableObjectPackets = GClass1713.SynchronizableObjectPacketsPool.Withdraw()
		};
	}

	// Token: 0x06007BFC RID: 31740 RVA: 0x00469644 File Offset: 0x00467844
	public void Dispose()
	{
		if (this.LootSyncPackets != null)
		{
			GClass1713.LootSyncPacketsPool.Return(this.LootSyncPackets);
			this.LootSyncPackets = null;
		}
		if (this.SynchronizableObjectPackets != null)
		{
			GClass1713.SynchronizableObjectPacketsPool.Return(this.SynchronizableObjectPackets);
			this.SynchronizableObjectPackets = null;
		}
		if (this.CorpseSyncPackets != null)
		{
			GClass1713.CorpseSyncPacketsPool.Return(this.CorpseSyncPackets);
			this.CorpseSyncPackets = null;
		}
		if (this.GrenadeSyncPackets != null)
		{
			GClass1713.GrenadeSyncPacketsPool.Return(this.GrenadeSyncPackets);
			this.GrenadeSyncPackets = null;
		}
		if (this.ArtilleryShellSyncPackets != null)
		{
			GClass1713.ArtilleryShellSyncPacketPool.Return(this.ArtilleryShellSyncPackets);
			this.ArtilleryShellSyncPackets = null;
		}
		if (this.PlatformSyncPackets != null)
		{
			GClass1713.PlatformSyncPacketsPool.Return(this.PlatformSyncPackets);
			this.PlatformSyncPackets = null;
		}
		if (this.BorderZonePackets != null)
		{
			GClass1713.BorderZonePacketsPool.Return(this.BorderZonePackets);
			this.BorderZonePackets = null;
		}
	}

	// Token: 0x06007BFD RID: 31741 RVA: 0x0046972C File Offset: 0x0046792C
	public GStruct164 Clone()
	{
		GStruct164 gstruct = this;
		gstruct.LootSyncPackets = GClass1713.LootSyncPacketsPool.Withdraw();
		gstruct.LootSyncPackets.AddRange(this.LootSyncPackets);
		gstruct.CorpseSyncPackets = GClass1713.CorpseSyncPacketsPool.Withdraw();
		gstruct.CorpseSyncPackets.AddRange(this.CorpseSyncPackets);
		gstruct.GrenadeSyncPackets = GClass1713.GrenadeSyncPacketsPool.Withdraw();
		gstruct.GrenadeSyncPackets.AddRange(this.GrenadeSyncPackets);
		gstruct.ArtilleryShellSyncPackets = GClass1713.ArtilleryShellSyncPacketPool.Withdraw();
		gstruct.ArtilleryShellSyncPackets.AddRange(this.ArtilleryShellSyncPackets);
		gstruct.PlatformSyncPackets = GClass1713.PlatformSyncPacketsPool.Withdraw();
		gstruct.PlatformSyncPackets.AddRange(this.PlatformSyncPackets);
		gstruct.BorderZonePackets = GClass1713.BorderZonePacketsPool.Withdraw();
		gstruct.BorderZonePackets.AddRange(this.BorderZonePackets);
		gstruct.SynchronizableObjectPackets = GClass1713.SynchronizableObjectPacketsPool.Withdraw();
		gstruct.SynchronizableObjectPackets.AddRange(this.SynchronizableObjectPackets);
		return gstruct;
	}

	// Token: 0x0400682F RID: 26671
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04006830 RID: 26672
	public float RemoteTime;

	// Token: 0x04006831 RID: 26673
	public GStruct165? InteractiveObjectsStatusPacket;

	// Token: 0x04006832 RID: 26674
	public GStruct166? UpdateExfiltrationPointPacket;

	// Token: 0x04006833 RID: 26675
	public GStruct167? LampChangeStatePacket;

	// Token: 0x04006834 RID: 26676
	public GStruct168? WindowHitPacket;

	// Token: 0x04006835 RID: 26677
	public List<LootSyncStruct> LootSyncPackets;

	// Token: 0x04006836 RID: 26678
	public List<RagdollPacketStruct> CorpseSyncPackets;

	// Token: 0x04006837 RID: 26679
	public List<GrenadeDataPacketStruct> GrenadeSyncPackets;

	// Token: 0x04006838 RID: 26680
	public List<ArtilleryPacketStruct> ArtilleryShellSyncPackets;

	// Token: 0x04006839 RID: 26681
	public List<GStruct173> PlatformSyncPackets;

	// Token: 0x0400683A RID: 26682
	public List<GStruct174> BorderZonePackets;

	// Token: 0x0400683B RID: 26683
	public List<AirplaneDataPacketStruct> SynchronizableObjectPackets;
}
