using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000415 RID: 1045
public class DropItemReservWay : AReserveWayAction
{
	// Token: 0x17000593 RID: 1427
	// (get) Token: 0x060021FB RID: 8699 RVA: 0x0018D646 File Offset: 0x0018B846
	public override Vector3 GoTo
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000594 RID: 1428
	// (get) Token: 0x060021FC RID: 8700 RVA: 0x0018D653 File Offset: 0x0018B853
	public override Vector3 LookShootTo
	{
		get
		{
			return this.lookToPoint.position;
		}
	}

	// Token: 0x060021FD RID: 8701 RVA: 0x002FFC60 File Offset: 0x002FDE60
	public override ReserveWayResult ManualUpdate(BotOwner bot)
	{
		if (this.bool_1 && this.float_0 < Time.time)
		{
			this.bool_1 = false;
			bot.ItemDropper.RefreshItemToDrop();
			bot.ItemDropper.TryDoDrop();
		}
		if (bot.PatrollingData.Status == PatrolStatus.stay)
		{
			this._cuResult = ReserveWayResult.stay;
		}
		else
		{
			this._cuResult = ReserveWayResult.move;
		}
		return this._cuResult;
	}

	// Token: 0x060021FE RID: 8702 RVA: 0x002FFCC4 File Offset: 0x002FDEC4
	public override void RefreshData()
	{
		base.CheckWayFromParent("Drop item reserv way", base.transform.position);
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
		this.lookToPoint == null;
		base.CheckPoint(base.transform.position, "Drop item reserv way ");
	}

	// Token: 0x060021FF RID: 8703 RVA: 0x0018D660 File Offset: 0x0018B860
	public override void RefreshBot()
	{
		this._cuResult = ReserveWayResult.move;
	}

	// Token: 0x06002200 RID: 8704 RVA: 0x0018D669 File Offset: 0x0018B869
	public override float TimeToUse(BotOwner owner)
	{
		return owner.Settings.FileSettings.Patrol.RESERVE_LOOT_TIME_STAY;
	}

	// Token: 0x06002201 RID: 8705 RVA: 0x0018D680 File Offset: 0x0018B880
	public override void ComeTo(BotOwner bot)
	{
		if (this.bool_0)
		{
			this._cuResult = ReserveWayResult.drop;
			this.float_0 = Time.time + 0.3f;
			this.bool_1 = true;
			return;
		}
		this._cuResult = ReserveWayResult.stay;
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x002FFD38 File Offset: 0x002FDF38
	public override void AutoFix()
	{
		base.transform.localPosition = Vector3.zero;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
	}

	// Token: 0x06002203 RID: 8707 RVA: 0x002FFD84 File Offset: 0x002FDF84
	public override void DrawGizmos()
	{
		if (this.bool_0)
		{
			Gizmos.color = new Color(0.5f, 0.1f, 0.7f, 0.9f);
		}
		else
		{
			Gizmos.color = new Color(0.5f, 0.1f, 0.4f, 0.9f);
		}
		Gizmos.DrawCube(this.lookToPoint.position, new Vector3(1f, 4f, 1f) * 0.2f);
		Gizmos.DrawCube(this.lookToPoint.position, new Vector3(1f, 1f, 4f) * 0.2f);
		Vector3 vector = base.transform.position + Vector3.up * 1.6f;
		Gizmos.DrawCube(vector, new Vector3(1f, 1f, 1f) * 0.3f);
		Gizmos.DrawCube(base.transform.position, new Vector3(1f, 1f, 1f) * 0.4f);
		Gizmos.DrawLine(vector, this.lookToPoint.position);
	}

	// Token: 0x04001828 RID: 6184
	public Transform lookToPoint;

	// Token: 0x04001829 RID: 6185
	private readonly bool bool_0 = true;

	// Token: 0x0400182A RID: 6186
	private bool bool_1;

	// Token: 0x0400182B RID: 6187
	private float float_0;
}
