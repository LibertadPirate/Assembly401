using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003D9 RID: 985
public class BotGoToPointData : GClass429
{
	// Token: 0x17000541 RID: 1345
	// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x0018C019 File Offset: 0x0018A219
	// (set) Token: 0x06001FC9 RID: 8137 RVA: 0x0018C021 File Offset: 0x0018A221
	public Vector3 Point { get; set; }

	// Token: 0x06001FCA RID: 8138 RVA: 0x0018C02A File Offset: 0x0018A22A
	public BotGoToPointData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001FCB RID: 8139 RVA: 0x002F4F58 File Offset: 0x002F3158
	public void SetPoint(Vector3 p)
	{
		if ((this.Point - p).sqrMagnitude > 1f)
		{
			NavMesh.CalculatePath(this.BotOwner_0.Position, p, -1, this.Path);
			if (this.Path.status != NavMeshPathStatus.PathComplete)
			{
				CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(p, null, false, 1000);
				if (closestPoint != null)
				{
					this.Point = closestPoint.Position;
				}
			}
		}
		this.Point = p;
		this.LastPosibleRecalc = Time.time + 0.1f;
		this.PointhRefreshed = true;
	}

	// Token: 0x06001FCC RID: 8140 RVA: 0x002F4FF0 File Offset: 0x002F31F0
	public bool HaveTarget()
	{
		return this.Point.sqrMagnitude >= Mathf.Epsilon;
	}

	// Token: 0x06001FCD RID: 8141 RVA: 0x002F5018 File Offset: 0x002F3218
	public void UpdateToGo(bool sprint, float speed = 1f, float pose = 1f)
	{
		if (!this.HaveTarget())
		{
			return;
		}
		if (this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.Distance < 10f)
		{
			this.BotOwner_0.Steering.LookToPoint(this.BotOwner_0.Memory.GoalEnemy.GetBodyPartPosition());
		}
		else
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
		}
		if (sprint && this.DistToPoint < this.BotOwner_0.Settings.FileSettings.Move.DIST_SPRINT_GO_TO_SOME_POINT)
		{
			sprint = false;
		}
		this.BotOwner_0.Sprint(sprint, true);
		this.BotOwner_0.SetPose(pose);
		this.BotOwner_0.SetTargetMoveSpeed(speed);
		float num = ((this.LastRecalc - this.Point).sqrMagnitude > 9f) ? 20f : 3f;
		if (Time.time - this.LastPosibleRecalc > num)
		{
			this.LastPosibleRecalc = Time.time;
			this.PointhRefreshed = true;
		}
		if (this.PointhRefreshed)
		{
			this.LastRecalc = this.Point;
			this.PointhRefreshed = false;
			this.BotOwner_0.GoToPoint(this.Point, true, -1f, false, false, true, false, false);
		}
	}

	// Token: 0x06001FCE RID: 8142 RVA: 0x002F516C File Offset: 0x002F336C
	public bool IsCome()
	{
		if (!this.HaveTarget())
		{
			return true;
		}
		Vector3 vector = this.Point - this.BotOwner_0.Transform.position;
		vector.y = ((Mathf.Abs(vector.y) > this.BotOwner_0.Settings.FileSettings.Move.Y_APPROXIMATION) ? vector.y : 0f);
		this.DistToPoint = vector.magnitude;
		return this.DistToPoint < this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST;
	}

	// Token: 0x040016D8 RID: 5848
	[NonSerialized]
	public bool PointhRefreshed;

	// Token: 0x040016D9 RID: 5849
	[NonSerialized]
	public float DistToPoint;

	// Token: 0x040016DA RID: 5850
	[NonSerialized]
	public float LastPosibleRecalc;

	// Token: 0x040016DB RID: 5851
	[NonSerialized]
	public Vector3 LastRecalc;

	// Token: 0x040016DD RID: 5853
	[NonSerialized]
	public const float SDIST_TO_RECALC = 9f;

	// Token: 0x040016DE RID: 5854
	[NonSerialized]
	public NavMeshPath Path = new NavMeshPath();
}
