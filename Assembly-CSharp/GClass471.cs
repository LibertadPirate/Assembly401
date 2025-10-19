using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003A9 RID: 937
public class GClass471 : BotSearchData
{
	// Token: 0x06001E0A RID: 7690 RVA: 0x0018AE17 File Offset: 0x00189017
	public GClass471([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x0018AE20 File Offset: 0x00189020
	public override void Activate()
	{
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x002ED448 File Offset: 0x002EB648
	public override void UpdateByNode()
	{
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (enemyInfo == null)
		{
			enemyInfo = this.BotOwner_0.Memory.LastEnemy;
		}
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		if (Time.time - this.Float_1 < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_SEARCH_SEC_STOP_AFTER_COMING)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.BotOwner_0.StopMove();
				this.BotOwner_0.LookData.SetLookPointByHearing(null);
			}
			else
			{
				this.method_6();
			}
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			return;
		}
		if (enemyInfo == null || !enemyInfo.Person.HealthController.IsAlive)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			return;
		}
		if (enemyInfo.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_SEARCH_METERS)
		{
			this.Float_1 = Time.time;
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.BotOwner_0.StopMove();
				this.BotOwner_0.LookData.SetLookPointByHearing(null);
			}
			else
			{
				this.method_6();
			}
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			return;
		}
		this.method_7(enemyInfo.CurrPosition);
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
	}

	// Token: 0x06001E0D RID: 7693 RVA: 0x002ED5CC File Offset: 0x002EB7CC
	public void method_6()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(this.BotOwner_0.Position, 0f, false);
			this.BotOwner_0.GoToPoint(freeClosePoint);
		}
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x002ED628 File Offset: 0x002EB828
	public void method_7(Vector3 currPosition)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			this.BotOwner_0.GoToPoint(currPosition, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x040015D4 RID: 5588
	[NonSerialized]
	public float Float_0;

	// Token: 0x040015D5 RID: 5589
	[NonSerialized]
	public float Float_1;
}
