using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200041A RID: 1050
public class WalkReservWay : AReserveWayAction
{
	// Token: 0x1700059C RID: 1436
	// (get) Token: 0x06002229 RID: 8745 RVA: 0x0018D81F File Offset: 0x0018BA1F
	public override Vector3 GoTo
	{
		get
		{
			return this.vector3_0;
		}
	}

	// Token: 0x1700059D RID: 1437
	// (get) Token: 0x0600222A RID: 8746 RVA: 0x0018D827 File Offset: 0x0018BA27
	public override Vector3 LookShootTo
	{
		get
		{
			return Vector3.right;
		}
	}

	// Token: 0x0600222B RID: 8747 RVA: 0x0018D82E File Offset: 0x0018BA2E
	public void method_0()
	{
		this._cuResult = ReserveWayResult.stay;
		this.float_0 = Time.time + 15f;
	}

	// Token: 0x0600222C RID: 8748 RVA: 0x0030091C File Offset: 0x002FEB1C
	public override ReserveWayResult ManualUpdate(BotOwner bot)
	{
		if (this.float_1 < Time.time)
		{
			ReserveWayResult cuResult = this._cuResult;
			if (cuResult != ReserveWayResult.stay)
			{
				if (cuResult == ReserveWayResult.move)
				{
					if (bot.Mover.IsComeTo(0.4f, false, null))
					{
						this.method_0();
					}
				}
			}
			else if (this.float_0 < Time.time)
			{
				this.vector3_0 = this.PositionsToWalk.RandomElement<Vector3>();
				this.float_0 = Time.time + 15f;
				this._cuResult = ReserveWayResult.move;
			}
			this.float_1 = Time.time + 0.2f;
		}
		return this._cuResult;
	}

	// Token: 0x0600222D RID: 8749 RVA: 0x003009B0 File Offset: 0x002FEBB0
	public override void RefreshData()
	{
		this.PositionsToWalk = new List<Vector3>();
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(transform.position, out navMeshHit, 1f, -1))
			{
				this.PositionsToWalk.Add(navMeshHit.position);
			}
			base.CheckPoint(transform.position, "Sit reserv way ");
		}
		if (this.PositionsToWalk.Count <= 0)
		{
			Debug.LogError("wrong way at WalkReservWay have hot enought points " + base.gameObject.name);
			return;
		}
		foreach (Vector3 from in this.PositionsToWalk)
		{
			base.CheckWayFromParent("Walk reserv way", from);
		}
	}

	// Token: 0x0600222E RID: 8750 RVA: 0x0018D848 File Offset: 0x0018BA48
	public override void RefreshBot()
	{
		this._cuResult = ReserveWayResult.stay;
		this.float_0 = 0f;
	}

	// Token: 0x0600222F RID: 8751 RVA: 0x00300ABC File Offset: 0x002FECBC
	public override void DrawGizmos()
	{
		Gizmos.color = new Color(0.8f, 0.1f, 0f, 6.9f);
		Vector3 vector = Vector3.up * 0.2f;
		for (int i = 0; i < this.PositionsToWalk.Count - 1; i++)
		{
			Vector3 vector2 = this.PositionsToWalk[i];
			Vector3 vector3 = this.PositionsToWalk[i + 1];
			Gizmos.DrawCube(vector2, Vector3.one * 0.2f);
			Gizmos.DrawLine(vector2 + vector, vector + vector3);
			if (i == this.PositionsToWalk.Count - 2)
			{
				Gizmos.DrawCube(vector3, Vector3.one * 0.2f);
			}
		}
	}

	// Token: 0x06002230 RID: 8752 RVA: 0x0018D85C File Offset: 0x0018BA5C
	public override void ComeTo(BotOwner bot)
	{
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x0018D85E File Offset: 0x0018BA5E
	public override void AutoFix()
	{
		Debug.LogError("Walk reserv way have no auto fix. Make it by yourself");
	}

	// Token: 0x04001848 RID: 6216
	public List<Vector3> PositionsToWalk = new List<Vector3>();

	// Token: 0x04001849 RID: 6217
	private float float_0;

	// Token: 0x0400184A RID: 6218
	private float float_1;

	// Token: 0x0400184B RID: 6219
	private Vector3 vector3_0;
}
