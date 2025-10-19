using System;
using System.Collections.Generic;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x0200024C RID: 588
public class PlantedMineAIInfo
{
	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06000E84 RID: 3716 RVA: 0x0017F684 File Offset: 0x0017D884
	public bool IsActive
	{
		get
		{
			return this.Throwweap != null && this.Throwweap.IsActive;
		}
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06000E85 RID: 3717 RVA: 0x0017F6A1 File Offset: 0x0017D8A1
	// (set) Token: 0x06000E86 RID: 3718 RVA: 0x0017F6A9 File Offset: 0x0017D8A9
	public Vector3 Pos { get; set; }

	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06000E87 RID: 3719 RVA: 0x0017F6B2 File Offset: 0x0017D8B2
	public TripwireSynchronizableObject MineObject
	{
		get
		{
			return this.Throwweap;
		}
	}

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0017F6BA File Offset: 0x0017D8BA
	public int Id
	{
		get
		{
			return this.Id_1;
		}
	}

	// Token: 0x14000015 RID: 21
	// (add) Token: 0x06000E89 RID: 3721 RVA: 0x002A236C File Offset: 0x002A056C
	// (remove) Token: 0x06000E8A RID: 3722 RVA: 0x002A23A4 File Offset: 0x002A05A4
	public event Action<PlantedMineAIInfo> OnDisposed;

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x06000E8B RID: 3723 RVA: 0x0017F6C2 File Offset: 0x0017D8C2
	public bool IsDeactivatingProcess
	{
		get
		{
			if (this.IsDeactivating && this.DeacitvatingTimeEnd < Time.time)
			{
				this.IsDeactivating = false;
			}
			return this.IsDeactivating;
		}
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x002A23DC File Offset: 0x002A05DC
	public PlantedMineAIInfo(TripwireSynchronizableObject throwweap, Vector3 pos)
	{
		this.Id_1 = PlantedMineAIInfo.NextId++;
		this.Throwweap = throwweap;
		this.Pos = pos;
		if (this.Throwweap != null)
		{
			this.Throwweap.OnDestroyed += this.method_0;
		}
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x002A2454 File Offset: 0x002A0654
	public void Init(List<NavGraphVoxelSimple> allNearVoxeles)
	{
		this.ConnectedVoxeles = allNearVoxeles;
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.ConnectedVoxeles)
		{
			navGraphVoxelSimple.AddMine(this);
		}
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0017F6E6 File Offset: 0x0017D8E6
	public void SetDeactivate(int botId)
	{
		this.DeacitvatingBotId = botId;
		this.DeacitvatingTimeEnd = Time.time + 0.3f;
		this.IsDeactivating = true;
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0017F707 File Offset: 0x0017D907
	public bool CanTakeToDeactivate(int botId)
	{
		return !this.IsDisposed && this.Throwweap.TripwireState == ETripwireState.Wait && (!this.IsDeactivatingProcess || botId == this.DeacitvatingBotId);
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x0017F736 File Offset: 0x0017D936
	public void method_0(TripwireSynchronizableObject obj)
	{
		this.Dispose();
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x002A24B0 File Offset: 0x002A06B0
	public void Dispose()
	{
		this.IsDisposed = true;
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.ConnectedVoxeles)
		{
			navGraphVoxelSimple.RemoveMine(this);
		}
		if (this.Throwweap != null)
		{
			this.Throwweap.OnDestroyed -= this.method_0;
		}
		Action<PlantedMineAIInfo> onDisposed = this.OnDisposed;
		if (onDisposed != null)
		{
			onDisposed(this);
		}
		this.OnDisposed = null;
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0017F73E File Offset: 0x0017D93E
	public void Deativate()
	{
		this.Dispose();
	}

	// Token: 0x04000C63 RID: 3171
	[NonSerialized]
	public TripwireSynchronizableObject Throwweap;

	// Token: 0x04000C64 RID: 3172
	[NonSerialized]
	public List<NavGraphVoxelSimple> ConnectedVoxeles = new List<NavGraphVoxelSimple>();

	// Token: 0x04000C65 RID: 3173
	[NonSerialized]
	public int Id_1;

	// Token: 0x04000C66 RID: 3174
	[NonSerialized]
	public static int NextId;

	// Token: 0x04000C67 RID: 3175
	[NonSerialized]
	public bool IsDisposed;

	// Token: 0x04000C69 RID: 3177
	[NonSerialized]
	public int DeacitvatingBotId = -1;

	// Token: 0x04000C6A RID: 3178
	[NonSerialized]
	public float DeacitvatingTimeEnd = -1f;

	// Token: 0x04000C6B RID: 3179
	[NonSerialized]
	public bool IsDeactivating;
}
