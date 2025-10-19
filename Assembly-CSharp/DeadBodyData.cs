using System;
using System.Collections;
using EFT;
using UnityEngine;

// Token: 0x020002D1 RID: 721
public class DeadBodyData : GClass429
{
	// Token: 0x060014AD RID: 5293 RVA: 0x00183A96 File Offset: 0x00181C96
	public DeadBodyData(BotOwner owner) : base(owner)
	{
		this.BotOwner_0.ShootData.OnTriggerPressed += this.method_0;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x00183ABB File Offset: 0x00181CBB
	public void EndInspection()
	{
		this.TargetDeadBody.InspectionComplete();
		this.TargetDeadBody = null;
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x002BD8B8 File Offset: 0x002BBAB8
	public void Come()
	{
		this.IsNear = true;
		this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnEnemyDown);
		this.WillDoControlShoot = (GClass856.Random(0f, 100f) < (float)this.BotOwner_0.Settings.FileSettings.Patrol.CHANCE_TO_SHOOT_DEADBODY);
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x002BD910 File Offset: 0x002BBB10
	public void SetBody(GClass386 body)
	{
		if (body != this.TargetDeadBody)
		{
			this.IsNear = false;
			this.TargetDeadBody = body;
			this.CachePos = this.TargetDeadBody.BodyPosition;
			RaycastHit raycastHit;
			if (Physics.Raycast(this.CachePos, Vector3.down, out raycastHit, 5f))
			{
				this.CachePos = raycastHit.point + Vector3.up * 0.2f;
			}
		}
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00183ACF File Offset: 0x00181CCF
	public Vector3 GetPointToShoot()
	{
		return this.CachePos;
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00183AD7 File Offset: 0x00181CD7
	public bool HaveBodyToCheck()
	{
		return this.TargetDeadBody != null;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00183AE2 File Offset: 0x00181CE2
	public void method_0()
	{
		if (this.TargetDeadBody != null && this.IsNear)
		{
			this.EndInspection();
			this.BotOwner_0.StartCoroutine(this.method_1());
		}
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x00183B0C File Offset: 0x00181D0C
	public IEnumerator method_1()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		this.BotOwner_0.Steering.SetYAngle(0f);
		yield break;
	}

	// Token: 0x04000FB7 RID: 4023
	public GClass386 TargetDeadBody;

	// Token: 0x04000FB8 RID: 4024
	public bool IsNear;

	// Token: 0x04000FB9 RID: 4025
	public bool WillDoControlShoot;

	// Token: 0x04000FBA RID: 4026
	[NonSerialized]
	public Vector3 CachePos;
}
