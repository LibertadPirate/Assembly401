using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x02000BE6 RID: 3046
public class GClass1238 : IDisposable
{
	// Token: 0x17000D9B RID: 3483
	// (get) Token: 0x06005EBA RID: 24250 RVA: 0x001B757D File Offset: 0x001B577D
	// (set) Token: 0x06005EBB RID: 24251 RVA: 0x001B7584 File Offset: 0x001B5784
	public static GClass1238 Instance { get; set; }

	// Token: 0x14000123 RID: 291
	// (add) Token: 0x06005EBC RID: 24252 RVA: 0x003FB00C File Offset: 0x003F920C
	// (remove) Token: 0x06005EBD RID: 24253 RVA: 0x003FB040 File Offset: 0x003F9240
	public static event Action OnCullingGridCreated
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass1238.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass1238.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass1238.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass1238.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000D9C RID: 3484
	// (get) Token: 0x06005EBE RID: 24254 RVA: 0x001B758C File Offset: 0x001B578C
	public CullingGridPreProcess PreProc
	{
		get
		{
			return this.CullingGridPreProcess_0;
		}
	}

	// Token: 0x17000D9D RID: 3485
	// (get) Token: 0x06005EBF RID: 24255 RVA: 0x001B7594 File Offset: 0x001B5794
	public Bounds[] VisibilityCells
	{
		get
		{
			return this.CullingGridPreProcess_0.VisibilityCells;
		}
	}

	// Token: 0x17000D9E RID: 3486
	// (get) Token: 0x06005EC0 RID: 24256 RVA: 0x001B75A1 File Offset: 0x001B57A1
	public int GroupId
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x06005EC1 RID: 24257 RVA: 0x003FB074 File Offset: 0x003F9274
	public GClass1238(PerfectCullingAdaptiveGrid grid, CullingGridPreProcess preProc)
	{
		if (GClass1238.Instance != null)
		{
			throw new InvalidOperationException("Duplicate visibility sampler instance exists");
		}
		GClass1238.Instance = this;
		this.CullingGridPreProcess_0 = preProc;
		this.PerfectCullingAdaptiveGrid_0 = grid;
		this.Int_0 = -1;
		this.Gclass1222_0 = new VisibilityIndicesClass<ushort>(65535);
		this.method_0();
		Action action = GClass1238.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06005EC2 RID: 24258 RVA: 0x003FB0DC File Offset: 0x003F92DC
	public void method_0()
	{
		if (this.Int_0 == -1)
		{
			this.Int_0 = this.PerfectCullingAdaptiveGrid_0.GetGroupIndex(new GuidReference(this.CullingGridPreProcess_0.GetComponent<GuidComponent>()));
		}
		if (this.Gclass1251_0 == null)
		{
			this.Gclass1251_0 = this.PerfectCullingAdaptiveGrid_0.PackedData.AllocateDecompressor();
		}
	}

	// Token: 0x06005EC3 RID: 24259 RVA: 0x001B75A9 File Offset: 0x001B57A9
	public void Dispose()
	{
		GClass1238.Instance = null;
		GClass1238.action_0 = null;
		this.Gclass1222_0 = null;
		if (this.Gclass1251_0 != null)
		{
			this.Gclass1251_0.Dispose();
			this.Gclass1251_0 = null;
		}
	}

	// Token: 0x06005EC4 RID: 24260 RVA: 0x003FB134 File Offset: 0x003F9334
	public GStruct111 Query(Vector3 point)
	{
		this.method_0();
		if (this.PerfectCullingAdaptiveGrid_0.RuntimeBVH != null && this.CullingGridPreProcess_0.VisibilityCells != null)
		{
			if (this.Int_0 != -1)
			{
				if (this.PerfectCullingAdaptiveGrid_0.RuntimeBVH.QueryNearest(point, PerfectCullingCrossSceneSampler.float_3) != null && this.Gclass1251_0 != null)
				{
					this.Gclass1251_0.DecompressCullingCell(PerfectCullingCrossSceneSampler.Int32_0, this.Int_0, this.Gclass1222_0);
					return new GStruct111(point, this.CullingGridPreProcess_0.VisibilityCells, this.Gclass1222_0);
				}
				return default(GStruct111);
			}
		}
		return default(GStruct111);
	}

	// Token: 0x040053C5 RID: 21445
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1238 Gclass1238_0;

	// Token: 0x040053C6 RID: 21446
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x040053C7 RID: 21447
	[NonSerialized]
	public PerfectCullingAdaptiveGrid PerfectCullingAdaptiveGrid_0;

	// Token: 0x040053C8 RID: 21448
	[NonSerialized]
	public int Int_0;

	// Token: 0x040053C9 RID: 21449
	[NonSerialized]
	public GClass1250.GClass1251 Gclass1251_0;

	// Token: 0x040053CA RID: 21450
	[NonSerialized]
	public CullingGridPreProcess CullingGridPreProcess_0;

	// Token: 0x040053CB RID: 21451
	[NonSerialized]
	public VisibilityIndicesClass<ushort> Gclass1222_0;

	// Token: 0x020026F6 RID: 9974
	public struct Struct238
	{
		// Token: 0x06011B04 RID: 72452 RVA: 0x00238184 File Offset: 0x00236384
		public void DecompressCallback(GStruct113 cd)
		{
			this.Indices = cd.Indices;
		}

		// Token: 0x0400E2AD RID: 58029
		public VisibilityIndicesClass<ushort> Indices;
	}
}
