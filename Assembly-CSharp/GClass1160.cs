using System;
using UnityEngine;

// Token: 0x02000ABF RID: 2751
public class GClass1160
{
	// Token: 0x060058C5 RID: 22725 RVA: 0x001B36DF File Offset: 0x001B18DF
	public void SetThreshold(float threshold)
	{
		this.Float_0 = threshold;
	}

	// Token: 0x060058C6 RID: 22726 RVA: 0x001B36E8 File Offset: 0x001B18E8
	public bool IsPositionChanged(Vector3 sourcePos, Vector3 listenerPos)
	{
		int result;
		if (GClass940.IsPositionIdentical(this.Vector3_0, listenerPos, this.Float_0))
		{
			if ((result = ((!GClass940.IsPositionIdentical(this.Vector3_1, sourcePos, this.Float_0)) ? 1 : 0)) == 0)
			{
				return result != 0;
			}
		}
		else
		{
			result = 1;
		}
		this.Vector3_0 = listenerPos;
		this.Vector3_1 = sourcePos;
		return result != 0;
	}

	// Token: 0x04004D8A RID: 19850
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004D8B RID: 19851
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04004D8C RID: 19852
	[NonSerialized]
	public float Float_0 = 0.3f;
}
