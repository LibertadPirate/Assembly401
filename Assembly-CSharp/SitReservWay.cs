using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000417 RID: 1047
public class SitReservWay : AReserveWayAction
{
	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x0600220E RID: 8718 RVA: 0x0018D734 File Offset: 0x0018B934
	// (set) Token: 0x0600220F RID: 8719 RVA: 0x0018D73C File Offset: 0x0018B93C
	public LootableContainer Container { get; set; }

	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x06002210 RID: 8720 RVA: 0x0018D745 File Offset: 0x0018B945
	public override Vector3 GoTo
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x06002211 RID: 8721 RVA: 0x0018D752 File Offset: 0x0018B952
	public override Vector3 LookShootTo
	{
		get
		{
			return this.lookToPoint.position;
		}
	}

	// Token: 0x06002212 RID: 8722 RVA: 0x0030022C File Offset: 0x002FE42C
	public override ReserveWayResult ManualUpdate(BotOwner bot)
	{
		if (this.bool_2 && this.float_0 < Time.time)
		{
			this.bool_2 = false;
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

	// Token: 0x06002213 RID: 8723 RVA: 0x0018D75F File Offset: 0x0018B95F
	public override void SetLeaveUser(BotOwner bot)
	{
		this.method_0(bot);
	}

	// Token: 0x06002214 RID: 8724 RVA: 0x0030027C File Offset: 0x002FE47C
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
			Debug.LogError("SitReservWay point no nav mesh:" + base.gameObject.name);
		}
		if (this.lookToPoint == null)
		{
			Debug.LogError("SitReservWay point have wrong look direction " + base.gameObject.name);
		}
		base.CheckPoint(base.transform.position, "Sit reserv way ");
	}

	// Token: 0x06002215 RID: 8725 RVA: 0x0018D768 File Offset: 0x0018B968
	public override void RefreshBot()
	{
		this._cuResult = ReserveWayResult.move;
	}

	// Token: 0x06002216 RID: 8726 RVA: 0x0018D771 File Offset: 0x0018B971
	public override float TimeToUse(BotOwner owner)
	{
		return owner.Settings.FileSettings.Patrol.RESERVE_LOOT_TIME_STAY;
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x00300328 File Offset: 0x002FE528
	public override void ComeTo(BotOwner bot)
	{
		this.method_1();
		if (this.ShallLoot)
		{
			this._cuResult = ReserveWayResult.looting;
			if (this.bool_1 && this.Container.DoorState == EDoorState.Shut)
			{
				this.float_0 = Time.time + 0.2f;
				this.bool_2 = true;
				return;
			}
		}
		else
		{
			this._cuResult = ReserveWayResult.stay;
		}
	}

	// Token: 0x06002218 RID: 8728 RVA: 0x00300380 File Offset: 0x002FE580
	public override void AutoFix()
	{
		base.transform.localPosition = Vector3.zero;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
	}

	// Token: 0x06002219 RID: 8729 RVA: 0x0018D788 File Offset: 0x0018B988
	public void SetLootId(string lootableContainerId)
	{
		this.LootableContainerId = lootableContainerId;
	}

	// Token: 0x0600221A RID: 8730 RVA: 0x003003CC File Offset: 0x002FE5CC
	public override void DrawGizmos()
	{
		if (this.ShallLoot)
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

	// Token: 0x0600221B RID: 8731 RVA: 0x0018D791 File Offset: 0x0018B991
	public void method_0(BotOwner bot)
	{
		this.bool_2 = false;
	}

	// Token: 0x0600221C RID: 8732 RVA: 0x003004FC File Offset: 0x002FE6FC
	public void method_1()
	{
		if (!this.bool_0)
		{
			this.bool_0 = false;
			IEnumerable<LootableContainer> allObjects = LocationScene.GetAllObjects<LootableContainer>(false);
			if (this.LootableContainerId.Length > 0)
			{
				this.Container = allObjects.FirstOrDefault(new Func<LootableContainer, bool>(this.method_2));
				this.bool_1 = (this.Container != null);
				if (!this.bool_1 && !this.bool_3)
				{
					this.bool_3 = true;
				}
			}
		}
	}

	// Token: 0x0600221E RID: 8734 RVA: 0x0018D7A9 File Offset: 0x0018B9A9
	[CompilerGenerated]
	public bool method_2(LootableContainer x)
	{
		return x.Id == this.LootableContainerId;
	}

	// Token: 0x04001833 RID: 6195
	public Transform lookToPoint;

	// Token: 0x04001834 RID: 6196
	public bool ShallLoot = true;

	// Token: 0x04001835 RID: 6197
	public string LootableContainerId;

	// Token: 0x04001836 RID: 6198
	private bool bool_0;

	// Token: 0x04001837 RID: 6199
	private bool bool_1;

	// Token: 0x04001838 RID: 6200
	private bool bool_2;

	// Token: 0x04001839 RID: 6201
	private bool bool_3;

	// Token: 0x0400183A RID: 6202
	private float float_0;

	// Token: 0x0400183B RID: 6203
	[CompilerGenerated]
	private LootableContainer lootableContainer_0;
}
