using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200020F RID: 527
public class AIMinesPositionsHolder : MonoBehaviour
{
	// Token: 0x1700034A RID: 842
	// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0017DFE4 File Offset: 0x0017C1E4
	public List<AIMinePoint> MinesSimple
	{
		get
		{
			return this.list_0;
		}
	}

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0017DFEC File Offset: 0x0017C1EC
	public List<AIMinePoint> MinesForRewarm
	{
		get
		{
			return this.list_1;
		}
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x00299DD4 File Offset: 0x00297FD4
	public void InGameRestore(AICoversData data)
	{
		this.list_0 = new List<AIMinePoint>();
		this.list_1 = new List<AIMinePoint>();
		if (this.Mines != null)
		{
			foreach (AIMinePoint aiminePoint in this.Mines)
			{
				aiminePoint.Restore(data.AICorePointsHolder);
				if (aiminePoint.IsForPrewarm)
				{
					this.list_1.Add(aiminePoint);
				}
				else
				{
					this.list_0.Add(aiminePoint);
				}
			}
		}
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0017DFF4 File Offset: 0x0017C1F4
	public void SetMines(List<AIMinePoint> minePoints)
	{
		this.Mines = minePoints;
	}

	// Token: 0x04000B00 RID: 2816
	public List<AIMinePoint> Mines;

	// Token: 0x04000B01 RID: 2817
	private List<AIMinePoint> list_0 = new List<AIMinePoint>();

	// Token: 0x04000B02 RID: 2818
	private List<AIMinePoint> list_1 = new List<AIMinePoint>();
}
