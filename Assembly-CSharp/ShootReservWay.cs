using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000416 RID: 1046
public class ShootReservWay : AReserveWayAction
{
	// Token: 0x17000595 RID: 1429
	// (get) Token: 0x06002205 RID: 8709 RVA: 0x0018D6C0 File Offset: 0x0018B8C0
	public override Vector3 GoTo
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000596 RID: 1430
	// (get) Token: 0x06002206 RID: 8710 RVA: 0x0018D6CD File Offset: 0x0018B8CD
	public override Vector3 LookShootTo
	{
		get
		{
			return this.vector3_0;
		}
	}

	// Token: 0x06002207 RID: 8711 RVA: 0x002FFEB4 File Offset: 0x002FE0B4
	public override ReserveWayResult ManualUpdate(BotOwner bot)
	{
		if (this.bool_0)
		{
			if (bot.PatrollingData.Status != PatrolStatus.stay)
			{
				this._cuResult = ReserveWayResult.move;
			}
			if (this.float_0 < Time.time)
			{
				float num = this.bool_1 ? this.StayPeriod : this.ShootPeriod;
				this.float_0 = Time.time + num;
				this.bool_1 = !this.bool_1;
				this._cuResult = (this.bool_1 ? ReserveWayResult.shoot : ReserveWayResult.stay);
			}
		}
		else
		{
			this._cuResult = ReserveWayResult.move;
		}
		return this._cuResult;
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x0018D6D5 File Offset: 0x0018B8D5
	public override void ComeTo(BotOwner bot)
	{
		this.vector3_0 = this.TargetToShoot.RandomElement<Transform>().position;
		this.bool_0 = true;
		this._cuResult = ReserveWayResult.stay;
	}

	// Token: 0x06002209 RID: 8713 RVA: 0x002FFF40 File Offset: 0x002FE140
	public override void AutoFix()
	{
		base.transform.localPosition = Vector3.zero;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
	}

	// Token: 0x0600220A RID: 8714 RVA: 0x002FFF8C File Offset: 0x002FE18C
	public override void RefreshData()
	{
		base.CheckWayFromParent("Walk reserv way", base.transform.position);
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
		else
		{
			Debug.LogError("ShootReservWay transform.position TargetToShoot " + base.gameObject.name + "   can find place to shoot from it");
		}
		if (this.TargetToShoot != null && this.TargetToShoot.Count >= 1)
		{
			List<Transform> list = new List<Transform>();
			foreach (Transform transform in this.TargetToShoot)
			{
				if (transform != null)
				{
					list.Add(transform);
				}
				else
				{
					Debug.LogError("TargetToShoot have zero transform " + base.gameObject.name + "   FIXED");
				}
			}
			this.TargetToShoot = list;
		}
		else
		{
			Debug.LogError("wrong zero pos TargetToShoot " + base.gameObject.name);
		}
		base.CheckPoint(base.transform.position, "Shoot reserv way ");
	}

	// Token: 0x0600220B RID: 8715 RVA: 0x0018D6FB File Offset: 0x0018B8FB
	public override void RefreshBot()
	{
		this.bool_0 = false;
		this._cuResult = ReserveWayResult.stay;
		this.float_0 = 0f;
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x003000C4 File Offset: 0x002FE2C4
	public override void DrawGizmos()
	{
		foreach (Transform transform in this.TargetToShoot)
		{
			Vector3 position = transform.position;
			Gizmos.color = new Color(0.2f, 0.8f, 0.4f, 0.9f);
			Gizmos.DrawCube(position, new Vector3(1f, 4f, 1f) * 0.2f);
			Gizmos.DrawCube(position, new Vector3(4f, 1f, 1f) * 0.2f);
			Gizmos.DrawCube(position, new Vector3(1f, 1f, 4f) * 0.2f);
			Vector3 vector = base.transform.position + Vector3.up * 1.6f;
			Gizmos.DrawCube(vector, new Vector3(1f, 1f, 1f) * 0.3f);
			Gizmos.DrawCube(base.transform.position, new Vector3(1f, 1f, 1f) * 0.4f);
			Gizmos.DrawLine(vector, position);
		}
	}

	// Token: 0x0400182C RID: 6188
	public List<Transform> TargetToShoot;

	// Token: 0x0400182D RID: 6189
	public float StayPeriod = 7f;

	// Token: 0x0400182E RID: 6190
	public float ShootPeriod = 3f;

	// Token: 0x0400182F RID: 6191
	private float float_0;

	// Token: 0x04001830 RID: 6192
	private bool bool_0;

	// Token: 0x04001831 RID: 6193
	private bool bool_1;

	// Token: 0x04001832 RID: 6194
	private Vector3 vector3_0;
}
