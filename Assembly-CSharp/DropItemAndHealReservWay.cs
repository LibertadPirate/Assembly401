using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000414 RID: 1044
public class DropItemAndHealReservWay : AReserveWayAction
{
	// Token: 0x17000591 RID: 1425
	// (get) Token: 0x060021F1 RID: 8689 RVA: 0x0018D5E0 File Offset: 0x0018B7E0
	public override Vector3 GoTo
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x060021F2 RID: 8690 RVA: 0x0018D5ED File Offset: 0x0018B7ED
	public override Vector3 LookShootTo
	{
		get
		{
			return this.lookToPoint.position;
		}
	}

	// Token: 0x060021F3 RID: 8691 RVA: 0x002FF9E4 File Offset: 0x002FDBE4
	public override ReserveWayResult ManualUpdate(BotOwner bot)
	{
		if (this.bool_0)
		{
			if (this.bool_1)
			{
				if (this.float_0 < Time.time)
				{
					this.bool_0 = false;
					bot.Medecine.SurgicalKit.SetRandomPartToHeal();
					bot.Medecine.SurgicalKit.ApplyToCurrentPart(null);
				}
			}
			else if (this.float_0 < Time.time)
			{
				this.float_0 = Time.time + 3f;
				bot.ItemDropper.RefreshItemToDrop();
				bot.ItemDropper.TryDoDrop();
				this.bool_1 = true;
			}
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

	// Token: 0x060021F4 RID: 8692 RVA: 0x002FFA98 File Offset: 0x002FDC98
	public override void RefreshData()
	{
		base.CheckWayFromParent("Drop item and heal reserv way", base.transform.position);
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
		this.lookToPoint == null;
		base.CheckPoint(base.transform.position, "Drop item reserv way ");
	}

	// Token: 0x060021F5 RID: 8693 RVA: 0x0018D5FA File Offset: 0x0018B7FA
	public override void RefreshBot()
	{
		this._cuResult = ReserveWayResult.move;
	}

	// Token: 0x060021F6 RID: 8694 RVA: 0x0018D603 File Offset: 0x0018B803
	public override float TimeToUse(BotOwner owner)
	{
		return this.STAY_PERIOD;
	}

	// Token: 0x060021F7 RID: 8695 RVA: 0x0018D60B File Offset: 0x0018B80B
	public override void ComeTo(BotOwner bot)
	{
		this._cuResult = ReserveWayResult.drop;
		this.float_0 = Time.time + 0.3f;
		this.bool_0 = true;
		this.bool_1 = false;
	}

	// Token: 0x060021F8 RID: 8696 RVA: 0x002FFB0C File Offset: 0x002FDD0C
	public override void AutoFix()
	{
		base.transform.localPosition = Vector3.zero;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
	}

	// Token: 0x060021F9 RID: 8697 RVA: 0x002FFB58 File Offset: 0x002FDD58
	public override void DrawGizmos()
	{
		Gizmos.color = new Color(0.5f, 0.1f, 0.7f, 0.9f);
		Gizmos.DrawCube(this.lookToPoint.position, new Vector3(1f, 4f, 1f) * 0.2f);
		Gizmos.DrawCube(this.lookToPoint.position, new Vector3(1f, 1f, 4f) * 0.2f);
		Vector3 vector = base.transform.position + Vector3.up * 1.6f;
		Gizmos.DrawCube(vector, new Vector3(1f, 1f, 1f) * 0.3f);
		Gizmos.DrawCube(base.transform.position, new Vector3(1f, 1f, 1f) * 0.4f);
		Gizmos.DrawLine(vector, this.lookToPoint.position);
	}

	// Token: 0x04001823 RID: 6179
	public Transform lookToPoint;

	// Token: 0x04001824 RID: 6180
	public float STAY_PERIOD = 35f;

	// Token: 0x04001825 RID: 6181
	private bool bool_0;

	// Token: 0x04001826 RID: 6182
	private bool bool_1;

	// Token: 0x04001827 RID: 6183
	private float float_0;
}
