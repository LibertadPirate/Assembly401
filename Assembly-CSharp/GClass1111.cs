using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000A46 RID: 2630
public class GClass1111 : GInterface72
{
	// Token: 0x17000C4A RID: 3146
	// (get) Token: 0x060054E1 RID: 21729 RVA: 0x001B0C34 File Offset: 0x001AEE34
	// (set) Token: 0x060054E2 RID: 21730 RVA: 0x001B0C3C File Offset: 0x001AEE3C
	public bool IsPositionTracked { get; set; }

	// Token: 0x17000C4B RID: 3147
	// (get) Token: 0x060054E3 RID: 21731 RVA: 0x001B0C45 File Offset: 0x001AEE45
	// (set) Token: 0x060054E4 RID: 21732 RVA: 0x001B0C4D File Offset: 0x001AEE4D
	public Vector3 Position { get; set; }

	// Token: 0x060054E5 RID: 21733 RVA: 0x001B0C56 File Offset: 0x001AEE56
	public void StartTracking(Transform tracker, Vector3 positionOffset = default(Vector3))
	{
		this.Transform_0 = tracker;
		this.Vector3_0 = positionOffset;
		this.IsPositionTracked = true;
	}

	// Token: 0x060054E6 RID: 21734 RVA: 0x001B0C6D File Offset: 0x001AEE6D
	public void StopTracking()
	{
		this.IsPositionTracked = false;
		this.Transform_0 = null;
		this.Vector3_0 = Vector3.zero;
	}

	// Token: 0x060054E7 RID: 21735 RVA: 0x001B0C88 File Offset: 0x001AEE88
	public void UpdatePosition()
	{
		if (this.IsPositionTracked && this.Transform_0 != null)
		{
			this.Position = this.Transform_0.position + this.Vector3_0;
		}
	}

	// Token: 0x04004AD8 RID: 19160
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004AD9 RID: 19161
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004ADA RID: 19162
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004ADB RID: 19163
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_1;
}
