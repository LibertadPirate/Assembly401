using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000468 RID: 1128
public class GClass578
{
	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x060024E5 RID: 9445 RVA: 0x0018F620 File Offset: 0x0018D820
	public float EndTime { get; }

	// Token: 0x170005F7 RID: 1527
	// (get) Token: 0x060024E6 RID: 9446 RVA: 0x0018F628 File Offset: 0x0018D828
	public Vector3 Position { get; }

	// Token: 0x170005F8 RID: 1528
	// (get) Token: 0x060024E7 RID: 9447 RVA: 0x0018F630 File Offset: 0x0018D830
	public float Radius { get; }

	// Token: 0x170005F9 RID: 1529
	// (get) Token: 0x060024E8 RID: 9448 RVA: 0x0018F638 File Offset: 0x0018D838
	public float Duration { get; }

	// Token: 0x170005FA RID: 1530
	// (get) Token: 0x060024E9 RID: 9449 RVA: 0x0018F640 File Offset: 0x0018D840
	public float StartTime { get; }

	// Token: 0x060024EA RID: 9450 RVA: 0x0018F648 File Offset: 0x0018D848
	public GClass578(Vector3 pos, float duration, float rad)
	{
		this.Duration = duration;
		this.Position = pos;
		this.StartTime = Time.time;
		this.EndTime = Time.time + duration;
		this.Radius = rad;
		this.Float_0 = rad * rad;
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x0030B5C8 File Offset: 0x003097C8
	public bool IsInRadius(Vector3 pos)
	{
		return (pos - this.Position).sqrMagnitude < this.Float_0;
	}

	// Token: 0x04001A1E RID: 6686
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001A1F RID: 6687
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001A20 RID: 6688
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001A21 RID: 6689
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001A22 RID: 6690
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001A23 RID: 6691
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;
}
