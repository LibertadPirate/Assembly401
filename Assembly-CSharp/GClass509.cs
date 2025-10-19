using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000425 RID: 1061
public class GClass509 : GClass429
{
	// Token: 0x060022A5 RID: 8869 RVA: 0x0018DCED File Offset: 0x0018BEED
	public GClass509(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060022A6 RID: 8870 RVA: 0x0018DCF6 File Offset: 0x0018BEF6
	public void ComeToPoint(PatrolPointContainer point)
	{
		this.PatrolPointContainer_0 = point;
	}

	// Token: 0x060022A7 RID: 8871 RVA: 0x0018DCFF File Offset: 0x0018BEFF
	public void Activate()
	{
	}

	// Token: 0x060022A8 RID: 8872 RVA: 0x0018DD01 File Offset: 0x0018BF01
	public void RefreshGoToPoint()
	{
		this.BotOwner_0.PatrollingData.GoToPoint();
	}

	// Token: 0x060022A9 RID: 8873 RVA: 0x00302C28 File Offset: 0x00300E28
	public NavMeshPathStatus GoToPoint(PatrolPointContainer point)
	{
		this.Bool_0 = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Patrol.SPRINT_BETWEEN_CACHED_POINTS);
		this.PatrolPointContainer_1 = point;
		NavMeshPathStatus result = this.BotOwner_0.GoToPoint(point.Position, true, -1f, false, true, true, false, false);
		if (this.Bool_0)
		{
			this.Bool_0 = (this.BotOwner_0.Mover.DistDestination > 50f);
		}
		return result;
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x00302CA4 File Offset: 0x00300EA4
	public void ManualUpdate()
	{
		if (this.Bool_0)
		{
			if (this.PatrolPointContainer_1 != null)
			{
				bool val = (this.PatrolPointContainer_1.Position - this.BotOwner_0.Position).sqrMagnitude > 2f;
				this.BotOwner_0.Sprint(val, true);
				return;
			}
		}
		else
		{
			this.BotOwner_0.Sprint(false, true);
		}
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x0018DD13 File Offset: 0x0018BF13
	public void Dispose()
	{
	}

	// Token: 0x040018AF RID: 6319
	[NonSerialized]
	public PatrolPointContainer PatrolPointContainer_0;

	// Token: 0x040018B0 RID: 6320
	[NonSerialized]
	public PatrolPointContainer PatrolPointContainer_1;

	// Token: 0x040018B1 RID: 6321
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x040018B2 RID: 6322
	[NonSerialized]
	public bool Bool_0;
}
