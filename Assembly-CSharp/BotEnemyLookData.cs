using System;
using EFT;
using UnityEngine;

// Token: 0x02000289 RID: 649
public class BotEnemyLookData : GClass429
{
	// Token: 0x0600116F RID: 4463 RVA: 0x0018144D File Offset: 0x0017F64D
	public BotEnemyLookData(BotOwner owner, bool onlyIfVisible) : base(owner)
	{
		this.OnlyIfVisible = onlyIfVisible;
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x002AE544 File Offset: 0x002AC744
	public void DoCheck()
	{
		if (this.NextCheckPeriod > Time.time)
		{
			return;
		}
		this.NextCheckPeriod = Time.time + 0.5f;
		bool flag = false;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.Distance < 20f && (!this.OnlyIfVisible || goalEnemy.IsVisible))
		{
			flag = this.BotOwner_0.IsEnemyLookingAtMe(goalEnemy);
		}
		if (flag)
		{
			float num = Time.time - this.PrevCheckTime;
			if (num < this.CheckPeriod)
			{
				this.PrevResult += num;
			}
			else
			{
				this.PrevResult = 0f;
			}
		}
		else
		{
			this.PrevResult = 0f;
		}
		this.PrevCheckTime = Time.time;
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x00181468 File Offset: 0x0017F668
	public bool IsEnemyLookAtMeForPeriod(float period)
	{
		return Time.time - this.PrevCheckTime < this.CheckPeriod * 2f && this.PrevResult > period;
	}

	// Token: 0x04000DD3 RID: 3539
	[NonSerialized]
	public const float CHECK_PERIOD_SAFE = 0.5f;

	// Token: 0x04000DD4 RID: 3540
	[NonSerialized]
	public const float DIST_TO_CHECK = 20f;

	// Token: 0x04000DD5 RID: 3541
	[NonSerialized]
	public float PrevCheckTime;

	// Token: 0x04000DD6 RID: 3542
	[NonSerialized]
	public float NextCheckPeriod;

	// Token: 0x04000DD7 RID: 3543
	[NonSerialized]
	public float PrevResult;

	// Token: 0x04000DD8 RID: 3544
	[NonSerialized]
	public float CheckPeriod = 1f;

	// Token: 0x04000DD9 RID: 3545
	[NonSerialized]
	public bool OnlyIfVisible;
}
