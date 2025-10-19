using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200040E RID: 1038
public struct GStruct25
{
	// Token: 0x060021C6 RID: 8646 RVA: 0x0018D44F File Offset: 0x0018B64F
	public GStruct25(Vector3 position, bool sitAtEnd, PointWithLookSides sides)
	{
		this.Position = position;
		this.SitAtEnd = sitAtEnd;
		this.HasValue = 1;
		this.LookSides = sides;
		this.HasLookSides = 0;
		this.HasLookSides = this.method_0();
	}

	// Token: 0x060021C7 RID: 8647 RVA: 0x0018D480 File Offset: 0x0018B680
	public GStruct25(Vector3 position, bool sitAtEnd)
	{
		this.Position = position;
		this.SitAtEnd = sitAtEnd;
		this.HasValue = 1;
		this.LookSides = null;
		this.HasLookSides = 0;
		this.HasLookSides = this.method_0();
	}

	// Token: 0x060021C8 RID: 8648 RVA: 0x0018D4B1 File Offset: 0x0018B6B1
	public GStruct25(Vector3 position)
	{
		this.Position = position;
		this.SitAtEnd = false;
		this.HasValue = 1;
		this.LookSides = null;
		this.HasLookSides = 0;
		this.HasLookSides = this.method_0();
	}

	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x060021C9 RID: 8649 RVA: 0x0018D4E2 File Offset: 0x0018B6E2
	public readonly bool HasValue { get; }

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x060021CA RID: 8650 RVA: 0x0018D4EA File Offset: 0x0018B6EA
	public readonly bool HasLookSides { get; }

	// Token: 0x060021CB RID: 8651 RVA: 0x0018D4F2 File Offset: 0x0018B6F2
	public bool method_0()
	{
		return this.LookSides != null && this.LookSides.Directions.Count > 0;
	}

	// Token: 0x04001800 RID: 6144
	public Vector3 Position;

	// Token: 0x04001801 RID: 6145
	public bool SitAtEnd;

	// Token: 0x04001802 RID: 6146
	public PointWithLookSides LookSides;

	// Token: 0x04001803 RID: 6147
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001804 RID: 6148
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
