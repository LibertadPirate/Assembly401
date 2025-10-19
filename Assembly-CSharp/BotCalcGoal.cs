using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003BD RID: 957
public class BotCalcGoal : GClass429
{
	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x0018B7DD File Offset: 0x001899DD
	public List<PlaceForCheck> PlacesForCheck
	{
		get
		{
			return this.BotOwner_0.BotsGroup.PlacesForCheck;
		}
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x0018B7EF File Offset: 0x001899EF
	public BotCalcGoal(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x002F14A0 File Offset: 0x002EF6A0
	public void CalcGoalForBot()
	{
		BotOwner botOwner_ = this.BotOwner_0;
		if (botOwner_.Memory.DangerData.HaveCloseDanger)
		{
			botOwner_.Memory.GoalTarget.Clear();
			botOwner_.Memory.GoalEnemy = null;
			return;
		}
		EnemyInfo enemyInfo = botOwner_.EnemyChooser.FindDangerEnemy();
		if (enemyInfo != null)
		{
			botOwner_.Memory.GoalEnemy = enemyInfo;
			if (this.NextCheckGoalIfHaveEnemy < Time.time || !this.BotOwner_0.Memory.HaveGoal)
			{
				this.NextCheckGoalIfHaveEnemy = Time.time + 3f;
				this.method_0(false);
				return;
			}
		}
		else
		{
			this.method_0(true);
		}
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x002F1540 File Offset: 0x002EF740
	public void method_0(bool withDropEnemy)
	{
		BotOwner botOwner_ = this.BotOwner_0;
		if (withDropEnemy)
		{
			botOwner_.Memory.GoalEnemy = null;
		}
		PlaceForCheck placeForCheck = this.method_1(botOwner_);
		if (placeForCheck != null)
		{
			botOwner_.Memory.GoalTarget.SetTarget(placeForCheck);
			return;
		}
		if (this.PlacesForCheck.Count != 0)
		{
			botOwner_.Memory.GoalTarget.SetZeroGoal();
			return;
		}
		if (this.BotOwner_0.BotsGroup.LastSoundsController.ZeroGoalTarget != null && !this.BotOwner_0.BotsGroup.LastSoundsController.ZeroGoalTarget.IsExpire())
		{
			botOwner_.Memory.GoalTarget.SetZeroGoal();
			return;
		}
		botOwner_.Memory.GoalTarget.Clear();
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x002F15F4 File Offset: 0x002EF7F4
	public PlaceForCheck method_1(BotOwner bot)
	{
		BotCalcGoal.Class240 @class = new BotCalcGoal.Class240();
		@class.bot = bot;
		List<BotSettingsClass> lastSeenPositions = this.BotOwner_0.BotsGroup.GetLastSeenPositions();
		if (this.PlacesForCheck.Count == 0 && lastSeenPositions.Count == 0)
		{
			return null;
		}
		int num = 0;
		double num2 = double.MaxValue;
		this.method_6(@class.bot, new Func<PlaceForCheck, bool>(@class.method_0), out num, out num2);
		if (num < 0)
		{
			this.method_6(@class.bot, new Func<PlaceForCheck, bool>(@class.method_1), out num, out num2);
		}
		if (this.PlacesForCheck.Count == 0)
		{
			num2 = 0.0;
		}
		int index = 0;
		double num3 = double.MaxValue;
		for (int i = 0; i < lastSeenPositions.Count; i++)
		{
			BotSettingsClass botSettingsClass = lastSeenPositions[i];
			if (botSettingsClass.IsHaveSeen)
			{
				float num4 = Time.time - botSettingsClass.EnemyLastSeenTimeSense;
				float magnitude = (@class.bot.Position - botSettingsClass.EnemyLastPosition).magnitude;
				double num5 = this.method_2(@class.bot, (double)num4, magnitude, @class.bot.Settings.FileSettings.Mind.LASTSEEN_POINT_CHOOSE_COEF);
				if (num5 < num3)
				{
					index = i;
					num3 = num5;
				}
			}
		}
		if (num2 < num3 && this.PlacesForCheck.Count != 0)
		{
			return this.PlacesForCheck[num];
		}
		if (lastSeenPositions.Count != 0)
		{
			BotSettingsClass botSettingsClass2 = lastSeenPositions[index];
			if (this.method_7(botSettingsClass2.EnemyLastSeenTimeSense))
			{
				return null;
			}
			return this.method_5(@class.bot, botSettingsClass2.EnemyLastPosition);
		}
		else
		{
			this.method_6(@class.bot, new Func<PlaceForCheck, bool>(@class.method_2), out num, out num2);
			if (num >= 0)
			{
				return this.PlacesForCheck[num];
			}
			return null;
		}
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x0018B7F8 File Offset: 0x001899F8
	public double method_2(BotOwner owner, double sec, float dist, float coef)
	{
		return (sec * sec + (double)(dist * owner.Settings.FileSettings.Mind.COVER_DIST_COEF)) * (double)coef;
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x002F17C4 File Offset: 0x002EF9C4
	public PlaceForCheck method_3(BotOwner bot, Vector3 pos)
	{
		if (!bot.Memory.GoalTarget.HavePlaceTarget())
		{
			return this.method_4(pos, PlaceForCheckType.danger, false);
		}
		if (bot.Memory.GoalTarget.GoalTarget.IsThisPointClose(pos))
		{
			return bot.Memory.GoalTarget.GoalTarget;
		}
		return this.method_4(pos, PlaceForCheckType.danger, false);
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x002F1820 File Offset: 0x002EFA20
	public PlaceForCheck method_4(Vector3 suspectedPoint, PlaceForCheckType type, bool canUseCovrPoints = true)
	{
		PlaceForCheck placeForCheck = null;
		if (canUseCovrPoints)
		{
			CustomNavigationPoint freeClosePoint = this.BotOwner_0.Covers.GetFreeClosePoint(suspectedPoint, 0f, false);
			if (freeClosePoint == null)
			{
				return null;
			}
			Vector3 direction = freeClosePoint.Position - suspectedPoint;
			float magnitude = direction.magnitude;
			bool flag;
			if (flag = (magnitude < LocalBotSettingsProviderClass.Core.COVER_DIST_CLOSE))
			{
				flag = !Physics.Raycast(new Ray(suspectedPoint, direction), magnitude);
			}
			if (flag)
			{
				placeForCheck = new PlaceForCheck(freeClosePoint, suspectedPoint, type);
			}
		}
		if (placeForCheck == null)
		{
			placeForCheck = new PlaceForCheck(suspectedPoint, type);
		}
		return placeForCheck;
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x002F18A4 File Offset: 0x002EFAA4
	public PlaceForCheck method_5(BotOwner bot, Vector3 target)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(bot.Transform.position, target, -1, navMeshPath);
		if (navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			return this.method_3(bot, target);
		}
		CustomNavigationPoint freeClosePoint = bot.Covers.GetFreeClosePoint(target, 0f, false);
		if (freeClosePoint == null)
		{
			return null;
		}
		return this.method_3(bot, freeClosePoint.Position);
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x002F1904 File Offset: 0x002EFB04
	public void method_6(BotOwner bot, Func<PlaceForCheck, bool> condiction, out int minIndex, out double minPoint)
	{
		minIndex = -1;
		minPoint = double.MaxValue;
		for (int i = 0; i < this.PlacesForCheck.Count; i++)
		{
			PlaceForCheck placeForCheck = this.PlacesForCheck[i];
			if (condiction(placeForCheck))
			{
				float coef = placeForCheck.IsDanger ? bot.Settings.FileSettings.Mind.SIMPLE_POINT_CHOOSE_COEF : bot.Settings.FileSettings.Mind.DANGER_POINT_CHOOSE_COEF;
				float num = Time.time - placeForCheck.CreatedTime;
				float magnitude = (bot.Position - placeForCheck.Position).magnitude;
				double num2 = this.method_2(bot, (double)num, magnitude, coef);
				if (num2 < minPoint)
				{
					minIndex = i;
					minPoint = num2;
				}
			}
		}
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x002F19D0 File Offset: 0x002EFBD0
	public bool method_7(float newestPosition)
	{
		float num = Time.time - newestPosition;
		return num < 0f || num > LocalBotSettingsProviderClass.Core.LAST_SEEN_POS_LIFETIME;
	}

	// Token: 0x0400164A RID: 5706
	[NonSerialized]
	public float NextCheckGoalIfHaveEnemy;

	// Token: 0x020022B0 RID: 8880
	[CompilerGenerated]
	public class Class240
	{
		// Token: 0x06010ED8 RID: 69336 RVA: 0x0023023F File Offset: 0x0022E43F
		public bool method_0(PlaceForCheck check)
		{
			return (check.CheckingPlayer == null || check.CheckingPlayer == this.bot) && check.Reacheble && !check.IsCome;
		}

		// Token: 0x06010ED9 RID: 69337 RVA: 0x00230275 File Offset: 0x0022E475
		public bool method_1(PlaceForCheck check)
		{
			return (check.CheckingPlayer == null || check.CheckingPlayer == this.bot) && check.Reacheble;
		}

		// Token: 0x06010EDA RID: 69338 RVA: 0x002302A0 File Offset: 0x0022E4A0
		public bool method_2(PlaceForCheck check)
		{
			return check.CheckingPlayer == null || check.CheckingPlayer == this.bot;
		}

		// Token: 0x0400D15F RID: 53599
		public BotOwner bot;
	}
}
