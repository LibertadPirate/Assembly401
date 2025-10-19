using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;

// Token: 0x02001BB0 RID: 7088
public class GClass3568 : GClass3542
{
	// Token: 0x170024B2 RID: 9394
	// (get) Token: 0x0600D704 RID: 55044 RVA: 0x00206668 File Offset: 0x00204868
	// (set) Token: 0x0600D705 RID: 55045 RVA: 0x00206670 File Offset: 0x00204870
	public BaseSpatialAudioPortal.PortalState PortalState { get; set; }

	// Token: 0x170024B3 RID: 9395
	// (get) Token: 0x0600D706 RID: 55046 RVA: 0x00206679 File Offset: 0x00204879
	// (set) Token: 0x0600D707 RID: 55047 RVA: 0x00206681 File Offset: 0x00204881
	public float ClosureLevel { get; set; }

	// Token: 0x170024B4 RID: 9396
	// (get) Token: 0x0600D708 RID: 55048 RVA: 0x0020668A File Offset: 0x0020488A
	// (set) Token: 0x0600D709 RID: 55049 RVA: 0x00206692 File Offset: 0x00204892
	public float Depth { get; set; }

	// Token: 0x170024B5 RID: 9397
	// (get) Token: 0x0600D70A RID: 55050 RVA: 0x0020669B File Offset: 0x0020489B
	// (set) Token: 0x0600D70B RID: 55051 RVA: 0x002066A3 File Offset: 0x002048A3
	public float TraversalCost { get; set; }

	// Token: 0x170024B6 RID: 9398
	// (get) Token: 0x0600D70C RID: 55052 RVA: 0x002066AC File Offset: 0x002048AC
	// (set) Token: 0x0600D70D RID: 55053 RVA: 0x002066B4 File Offset: 0x002048B4
	public short PortalID { get; set; }

	// Token: 0x0600D70E RID: 55054 RVA: 0x002066BD File Offset: 0x002048BD
	public void Invoke(short id, BaseSpatialAudioPortal.PortalState newState, float closureLevel, float depth, float traversalCost)
	{
		this.PortalID = id;
		this.PortalState = newState;
		this.ClosureLevel = closureLevel;
		this.Depth = depth;
		this.TraversalCost = traversalCost;
		base.Invoke();
	}

	// Token: 0x0600D70F RID: 55055 RVA: 0x002066EA File Offset: 0x002048EA
	public override void Reset()
	{
		this.PortalID = -1;
		this.PortalState = BaseSpatialAudioPortal.PortalState.Open;
		this.Depth = 0f;
		this.TraversalCost = 0f;
	}

	// Token: 0x0400A56C RID: 42348
	[CompilerGenerated]
	[NonSerialized]
	public BaseSpatialAudioPortal.PortalState PortalState_0;

	// Token: 0x0400A56D RID: 42349
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400A56E RID: 42350
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400A56F RID: 42351
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400A570 RID: 42352
	[CompilerGenerated]
	[NonSerialized]
	public short Short_0;
}
