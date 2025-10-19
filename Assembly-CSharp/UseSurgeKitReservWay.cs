using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000419 RID: 1049
public class UseSurgeKitReservWay : AReserveWayAction
{
	// Token: 0x1700059A RID: 1434
	// (get) Token: 0x0600221F RID: 8735 RVA: 0x0018D7BC File Offset: 0x0018B9BC
	public override Vector3 GoTo
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x1700059B RID: 1435
	// (get) Token: 0x06002220 RID: 8736 RVA: 0x0018D7C9 File Offset: 0x0018B9C9
	public override Vector3 LookShootTo
	{
		get
		{
			return this.lookToPoint.position;
		}
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x00300570 File Offset: 0x002FE770
	public override ReserveWayResult ManualUpdate(BotOwner bot)
	{
		if (this.bool_0 && this.float_0 < Time.time)
		{
			this.bool_0 = false;
			this.float_0 = Time.time + 30f;
			switch (this.emedsType_0)
			{
			case EMedsType.surgialKit:
				bot.Medecine.SurgicalKit.SetRandomPartToHeal();
				bot.Medecine.SurgicalKit.ApplyToCurrentPart(null);
				break;
			case EMedsType.firstAidKit:
				bot.Medecine.FirstAid.SetRandomPartToHeal();
				bot.Medecine.FirstAid.TryApplyToCurrentPart(null, null);
				break;
			case EMedsType.stimulator:
				bot.Medecine.Stimulators.TryApply(false, null, null);
				break;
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
		bot.SetPose(this.bool_1 ? 0f : 1f);
		return this._cuResult;
	}

	// Token: 0x06002222 RID: 8738 RVA: 0x00300674 File Offset: 0x002FE874
	public override void RefreshData()
	{
		base.CheckWayFromParent("Use surge kit item reserv way", base.transform.position);
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
		this.lookToPoint == null;
		base.CheckPoint(base.transform.position, "Use surge kit item reserv way ");
	}

	// Token: 0x06002223 RID: 8739 RVA: 0x0018D7D6 File Offset: 0x0018B9D6
	public override void RefreshBot()
	{
		this._cuResult = ReserveWayResult.move;
	}

	// Token: 0x06002224 RID: 8740 RVA: 0x0018D7DF File Offset: 0x0018B9DF
	public override float TimeToUse(BotOwner owner)
	{
		return owner.Settings.FileSettings.Patrol.RESERVE_USE_SURGE_TIME_STAY;
	}

	// Token: 0x06002225 RID: 8741 RVA: 0x003006E8 File Offset: 0x002FE8E8
	public override void ComeTo(BotOwner bot)
	{
		this.bool_1 = GClass856.IsTrue100(this.ChaceToSit100);
		if (bot.Settings.FileSettings.Patrol.RESERV_CAN_USE_MEDS && GClass856.IsTrue100(this.ChaceToUse100))
		{
			this.float_0 = Time.time + 0.3f;
			this.bool_0 = true;
			this.list_0.Clear();
			if (bot.Medecine.SurgicalKit.HaveSmth2Use)
			{
				this.list_0.Add(EMedsType.surgialKit);
			}
			if (bot.Medecine.FirstAid.HaveSmth2Use)
			{
				this.list_0.Add(EMedsType.firstAidKit);
			}
			if (bot.Medecine.Stimulators.HaveSmt)
			{
				this.list_0.Add(EMedsType.stimulator);
			}
			this.emedsType_0 = this.list_0.RandomElement<EMedsType>();
		}
		this._cuResult = ReserveWayResult.stay;
	}

	// Token: 0x06002226 RID: 8742 RVA: 0x003007C8 File Offset: 0x002FE9C8
	public override void AutoFix()
	{
		base.transform.localPosition = Vector3.zero;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(base.transform.position, out navMeshHit, 1f, -1))
		{
			base.transform.position = navMeshHit.position;
		}
	}

	// Token: 0x06002227 RID: 8743 RVA: 0x00300814 File Offset: 0x002FEA14
	public override void DrawGizmos()
	{
		Gizmos.color = new Color(0.5f, 0.1f, 0.4f, 0.9f);
		Gizmos.DrawCube(this.lookToPoint.position, new Vector3(1f, 4f, 1f) * 0.2f);
		Gizmos.DrawCube(this.lookToPoint.position, new Vector3(1f, 1f, 4f) * 0.2f);
		Vector3 vector = base.transform.position + Vector3.up * 1.6f;
		Gizmos.DrawCube(vector, new Vector3(1f, 1f, 1f) * 0.3f);
		Gizmos.DrawCube(base.transform.position, new Vector3(1f, 1f, 1f) * 0.4f);
		Gizmos.DrawLine(vector, this.lookToPoint.position);
	}

	// Token: 0x04001840 RID: 6208
	public Transform lookToPoint;

	// Token: 0x04001841 RID: 6209
	public float ChaceToUse100 = 50f;

	// Token: 0x04001842 RID: 6210
	public float ChaceToSit100 = 50f;

	// Token: 0x04001843 RID: 6211
	private bool bool_0;

	// Token: 0x04001844 RID: 6212
	private EMedsType emedsType_0;

	// Token: 0x04001845 RID: 6213
	private bool bool_1;

	// Token: 0x04001846 RID: 6214
	private float float_0;

	// Token: 0x04001847 RID: 6215
	private readonly List<EMedsType> list_0 = new List<EMedsType>();
}
