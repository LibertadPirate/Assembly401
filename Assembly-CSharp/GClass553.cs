using System;
using EFT;
using UnityEngine;

// Token: 0x020003F6 RID: 1014
public class GClass553 : GInterface9, IPositionPoint
{
	// Token: 0x17000581 RID: 1409
	// (get) Token: 0x06002124 RID: 8484 RVA: 0x0018CEC2 File Offset: 0x0018B0C2
	public Vector3 Position
	{
		get
		{
			return this.IaicorePointLink_0.Position;
		}
	}

	// Token: 0x06002125 RID: 8485 RVA: 0x0018CECF File Offset: 0x0018B0CF
	public GClass553(IAICorePointLink point)
	{
		this.IaicorePointLink_0 = point;
	}

	// Token: 0x06002126 RID: 8486 RVA: 0x002FB750 File Offset: 0x002F9950
	public bool IsSame(GInterface9 point)
	{
		GClass553 gclass = point as GClass553;
		return (gclass != null && gclass.IaicorePointLink_0 == this.IaicorePointLink_0) || (double)(this.Position - point.Position).sqrMagnitude < 0.04;
	}

	// Token: 0x06002127 RID: 8487 RVA: 0x0018CEDE File Offset: 0x0018B0DE
	public void BotCome(BotOwner owner)
	{
	}

	// Token: 0x04001791 RID: 6033
	[NonSerialized]
	public IAICorePointLink IaicorePointLink_0;
}
