using System;
using UnityEngine;

// Token: 0x02000BE5 RID: 3045
public readonly struct GStruct111
{
	// Token: 0x06005EB5 RID: 24245 RVA: 0x003FAFC0 File Offset: 0x003F91C0
	public bool TestAABB(Bounds bounds)
	{
		if (this.IsEmpty)
		{
			return false;
		}
		int numIndices = this.NumIndices;
		for (int i = 0; i < numIndices; i++)
		{
			if (bounds.Intersects(this.VisibilityCells[(int)this.VisibilityIndices[i]]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x17000D98 RID: 3480
	// (get) Token: 0x06005EB6 RID: 24246 RVA: 0x001B752E File Offset: 0x001B572E
	public ushort[] VisibilityIndices
	{
		get
		{
			return this.Gclass1222_0.Buffer;
		}
	}

	// Token: 0x17000D99 RID: 3481
	// (get) Token: 0x06005EB7 RID: 24247 RVA: 0x001B753B File Offset: 0x001B573B
	public int NumIndices
	{
		get
		{
			return this.Gclass1222_0.Count;
		}
	}

	// Token: 0x06005EB8 RID: 24248 RVA: 0x001B754A File Offset: 0x001B574A
	public GStruct111(Vector3 observationPoint, Bounds[] visibilityCells, VisibilityIndicesClass<ushort> visibilityIndices)
	{
		this.ObservationPoint = observationPoint;
		this.VisibilityCells = visibilityCells;
		this.Gclass1222_0 = visibilityIndices;
	}

	// Token: 0x17000D9A RID: 3482
	// (get) Token: 0x06005EB9 RID: 24249 RVA: 0x001B7561 File Offset: 0x001B5761
	public bool IsEmpty
	{
		get
		{
			return this.Gclass1222_0 == null || this.Gclass1222_0.Count == 0;
		}
	}

	// Token: 0x040053C2 RID: 21442
	public readonly Vector3 ObservationPoint;

	// Token: 0x040053C3 RID: 21443
	public readonly Bounds[] VisibilityCells;

	// Token: 0x040053C4 RID: 21444
	[NonSerialized]
	public VisibilityIndicesClass<ushort> Gclass1222_0;
}
