using System;
using UnityEngine;

// Token: 0x02000426 RID: 1062
public class PatrolPointContainer
{
	// Token: 0x170005AF RID: 1455
	// (get) Token: 0x060022AC RID: 8876 RVA: 0x0018DD15 File Offset: 0x0018BF15
	public AReserveWayAction ActionData
	{
		get
		{
			return this.TargetPoint.ActionData;
		}
	}

	// Token: 0x170005B0 RID: 1456
	// (get) Token: 0x060022AD RID: 8877 RVA: 0x0018DD22 File Offset: 0x0018BF22
	public Vector3 Position
	{
		get
		{
			return this.TargetPoint.Position;
		}
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x0018DD2F File Offset: 0x0018BF2F
	public PatrolPoint GetSubPoint(int index)
	{
		return this.TargetPoint.GetSubPoint(index);
	}

	// Token: 0x170005B1 RID: 1457
	// (get) Token: 0x060022AF RID: 8879 RVA: 0x0018DD3D File Offset: 0x0018BF3D
	public int Id
	{
		get
		{
			return this.TargetPoint.Id;
		}
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x0018DD4A File Offset: 0x0018BF4A
	public PatrolPointContainer(PatrolPoint TargetPoint)
	{
		this.TargetPoint = TargetPoint;
	}

	// Token: 0x040018B3 RID: 6323
	public PatrolPoint TargetPoint;
}
