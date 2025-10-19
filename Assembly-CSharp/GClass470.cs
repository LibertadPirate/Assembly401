using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003A8 RID: 936
public class GClass470 : BotSearchData
{
	// Token: 0x06001E05 RID: 7685 RVA: 0x0018ADF1 File Offset: 0x00188FF1
	public GClass470([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x0018ADFA File Offset: 0x00188FFA
	public override void Activate()
	{
		this.Gclass435_0 = (this.BotOwner_0.Boss.BossLogic as GClass435);
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x002ED2AC File Offset: 0x002EB4AC
	public override void UpdateByNode()
	{
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (enemyInfo == null)
		{
			enemyInfo = this.BotOwner_0.Memory.LastEnemy;
		}
		if (enemyInfo == null)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.BotOwner_0.StopMove();
				this.BotOwner_0.LookData.SetLookPointByHearing(null);
				return;
			}
			this.method_6();
			return;
		}
		else
		{
			if (this.Gclass435_0 == null)
			{
				this.Gclass435_0 = (this.BotOwner_0.Boss.BossLogic as GClass435);
			}
			if (this.Gclass435_0 != null && Time.time - enemyInfo.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_TIME_TO_ASSAULT && this.Gclass435_0.AssaultFollowersShallAttack)
			{
				this.BotOwner_0.Sprint(true, true);
				this.method_7(enemyInfo.CurrPosition);
				this.BotOwner_0.LookData.SetLookPointByHearing(null);
				return;
			}
			this.method_6();
			return;
		}
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x002ED3A8 File Offset: 0x002EB5A8
	public void method_6()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(this.BotOwner_0.Position, 0f, false);
			this.BotOwner_0.GoToPoint(freeClosePoint);
		}
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x002ED404 File Offset: 0x002EB604
	public void method_7(Vector3 currPosition)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			this.BotOwner_0.GoToPoint(currPosition, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x040015D1 RID: 5585
	[NonSerialized]
	public float Float_0;

	// Token: 0x040015D2 RID: 5586
	[NonSerialized]
	public float Float_1;

	// Token: 0x040015D3 RID: 5587
	[NonSerialized]
	public GClass435 Gclass435_0;
}
