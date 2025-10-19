using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003A7 RID: 935
public class GClass469 : BotSearchData
{
	// Token: 0x06001E00 RID: 7680 RVA: 0x0018ADE6 File Offset: 0x00188FE6
	public GClass469([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x0018ADEF File Offset: 0x00188FEF
	public override void Activate()
	{
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x002ECF10 File Offset: 0x002EB110
	public override void UpdateByNode()
	{
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (enemyInfo == null)
		{
			enemyInfo = this.BotOwner_0.Memory.LastEnemy;
		}
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		if (enemyInfo == null || !enemyInfo.Person.HealthController.IsAlive)
		{
			if (this.Float_1 < Time.time)
			{
				this.Float_1 = Time.time + 10f;
				if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() && !this.BotOwner_0.Memory.GoalTarget.GoalTarget.Reacheble)
				{
					this.BotOwner_0.BotsGroup.PointChecked(this.BotOwner_0.Memory.GoalTarget.GoalTarget);
					Vector3 b = GClass856.RandomHorizontal(-3f, 3f);
					if (this.BotOwner_0.Memory.GoalTarget.Position != null)
					{
						GroupPoint closest = this.BotOwner_0.Covers.GetClosest(this.BotOwner_0.Memory.GoalTarget.Position.Value + b, this.BotOwner_0.StartCorePoint.ConnectionGroupId);
						if (closest != null)
						{
							this.BotOwner_0.GoToPoint(closest.Position, true, -1f, false, true, true, false, false);
							return;
						}
					}
					this.Float_1 = Time.time + 2f;
					return;
				}
				if (this.BotOwner_0.Memory.GoalTarget.GoalTarget.Reacheble)
				{
					this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.GoalTarget.GoalTarget.Position, true, -1f, false, false, true, false, false);
				}
			}
			this.BotOwner_0.LookData.SetLookPointByHearing(null);
			return;
		}
		if (enemyInfo.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_SEARCH_METERS)
		{
			this.Float_2 = Time.time;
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

	// Token: 0x06001E03 RID: 7683 RVA: 0x002ED198 File Offset: 0x002EB398
	public void method_6()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 3f;
			EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
			if (enemyInfo == null)
			{
				enemyInfo = this.BotOwner_0.Memory.LastEnemy;
			}
			Vector3 pos;
			if (enemyInfo != null)
			{
				pos = enemyInfo.CurrPosition;
			}
			else if (this.BotOwner_0.Memory.GoalTarget.Position != null)
			{
				pos = this.BotOwner_0.Memory.GoalTarget.Position.Value;
			}
			else
			{
				pos = this.BotOwner_0.Position;
			}
			CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(pos, 0f, false);
			this.BotOwner_0.GoToPoint(freeClosePoint);
		}
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x002ED268 File Offset: 0x002EB468
	public void method_7(Vector3 currPosition)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1f;
			this.BotOwner_0.GoToPoint(currPosition, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x040015CE RID: 5582
	[NonSerialized]
	public float Float_0;

	// Token: 0x040015CF RID: 5583
	[NonSerialized]
	public float Float_1;

	// Token: 0x040015D0 RID: 5584
	[NonSerialized]
	public float Float_2;
}
