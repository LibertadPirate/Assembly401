using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003FC RID: 1020
public class BotPriorityAxeTarget : GClass429
{
	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x0600214F RID: 8527 RVA: 0x0018D057 File Offset: 0x0018B257
	public bool HavePointToGo
	{
		get
		{
			return this.ClosestPoint != null;
		}
	}

	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06002150 RID: 8528 RVA: 0x0018D062 File Offset: 0x0018B262
	// (set) Token: 0x06002151 RID: 8529 RVA: 0x002FBFDC File Offset: 0x002FA1DC
	public bool AllPursuit
	{
		get
		{
			return this.AllPursuit_1;
		}
		set
		{
			this.AllPursuit_1 = value;
			if (this.AllPursuit_1)
			{
				this.PrevDistPursuit = this.BotOwner_0.Settings.FileSettings.Mind.MAX_DIST_TO_PERSUE_AXEMAN;
				this.BotOwner_0.Settings.FileSettings.Mind.MAX_DIST_TO_PERSUE_AXEMAN = 200f;
				this.RunDist = 200f;
				this.RunSDist = this.RunDist * this.RunDist;
				return;
			}
			this.BotOwner_0.Settings.FileSettings.Mind.MAX_DIST_TO_PERSUE_AXEMAN = this.PrevDistPursuit;
			this.RunDist = this.BotOwner_0.Settings.FileSettings.Mind.MAX_DIST_TO_RUN_PERSUE_AXEMAN;
			this.RunSDist = this.RunDist * this.RunDist;
		}
	}

	// Token: 0x06002152 RID: 8530 RVA: 0x0018D06A File Offset: 0x0018B26A
	public BotPriorityAxeTarget(BotOwner owner) : base(owner)
	{
		this.RunDist = this.BotOwner_0.Settings.FileSettings.Mind.MAX_DIST_TO_RUN_PERSUE_AXEMAN;
		this.RunSDist = this.RunDist * this.RunDist;
	}

	// Token: 0x06002153 RID: 8531 RVA: 0x002FC0AC File Offset: 0x002FA2AC
	public void FindTarget()
	{
		if (!this.BotOwner_0.EnemiesController.CanPursueAxeman)
		{
			return;
		}
		if (this.NextCheckPeriod < Time.time)
		{
			BotPriorityAxeTarget.Class250 @class = new BotPriorityAxeTarget.Class250();
			this.NextCheckPeriod = Time.time + 2f;
			float num = float.MaxValue;
			@class.closestPerson = null;
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				bool flag = keyValuePair.Key.AIData.ShallPursuit || this.AllPursuit;
				Player getPlayer = keyValuePair.Value.Owner.GetPlayer;
				bool flag2 = false;
				if (this.AllPursuit)
				{
					flag2 = true;
					goto IL_18A;
				}
				using (Dictionary<IPlayer, EnemyInfo>.Enumerator enumerator2 = this.BotOwner_0.EnemiesController.EnemyInfos.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<IPlayer, EnemyInfo> keyValuePair2 = enumerator2.Current;
						Player getPlayer2 = keyValuePair2.Value.Owner.GetPlayer;
						if (getPlayer.GroupId == getPlayer2.GroupId && !getPlayer2.AIData.ShallPursuit)
						{
							flag2 = true;
							break;
						}
					}
					goto IL_18A;
				}
				IL_12E:
				if (keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Mind.MAX_DIST_TO_PERSUE_AXEMAN && keyValuePair.Value.Distance < num)
				{
					num = keyValuePair.Value.Distance;
					@class.closestPerson = keyValuePair.Value;
					continue;
				}
				continue;
				IL_18A:
				if (flag2 && flag)
				{
					goto IL_12E;
				}
			}
			this.ClosestPerson = @class.closestPerson;
			CustomNavigationPoint customNavigationPoint = null;
			if (@class.closestPerson != null)
			{
				customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(@class.closestPerson.CurrPosition, new Func<GroupPoint, bool>(@class.method_0), false, 1000);
				if (customNavigationPoint == null)
				{
					customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000);
				}
			}
			if (customNavigationPoint != null)
			{
				this.ClosestPoint = customNavigationPoint;
				return;
			}
			if (@class.closestPerson == null)
			{
				this.ClosestPoint = null;
			}
		}
	}

	// Token: 0x06002154 RID: 8532 RVA: 0x0018D0A6 File Offset: 0x0018B2A6
	public bool IsPointInsideDangerZone()
	{
		return this.ClosestPoint != null && GClass369.IsPointInsideDangerZone(this.BotOwner_0, this.ClosestPoint.BasePosition);
	}

	// Token: 0x06002155 RID: 8533 RVA: 0x0018D0CB File Offset: 0x0018B2CB
	public void ManualUpdate()
	{
		this.method_0();
	}

	// Token: 0x06002156 RID: 8534 RVA: 0x002FC318 File Offset: 0x002FA518
	public bool IsInPossibleRadius()
	{
		if (this.ClosestPerson == null)
		{
			return false;
		}
		bool flag;
		if (flag = (this.ClosestPerson.Distance < this.RunDist))
		{
			this.PossibleRadiusLostTime = Time.time + 15f;
		}
		return this.PossibleRadiusLostTime > Time.time || flag;
	}

	// Token: 0x06002157 RID: 8535 RVA: 0x002FC368 File Offset: 0x002FA568
	public void method_0()
	{
		if (this.ClosestPoint == null)
		{
			return;
		}
		float sqrMagnitude = (this.ClosestPoint.Position - this.BotOwner_0.Position).sqrMagnitude;
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (sqrMagnitude < 1f)
		{
			this.BotOwner_0.StopMove();
		}
		else
		{
			this.BotOwner_0.SetTargetMoveSpeed(1f);
			if (this.NextGo < Time.time)
			{
				this.NextGo = Time.time + 2f;
				this.BotOwner_0.GoToPoint(this.ClosestPoint);
			}
		}
		bool val = sqrMagnitude < this.RunSDist && sqrMagnitude > 9f && this.BotOwner_0.CanSprintPlayer;
		this.BotOwner_0.Sprint(val, true);
	}

	// Token: 0x040017B9 RID: 6073
	[NonSerialized]
	public const float CHECK_PERIOD = 2f;

	// Token: 0x040017BA RID: 6074
	[NonSerialized]
	public const float Y_DELTA = 1.5f;

	// Token: 0x040017BB RID: 6075
	[NonSerialized]
	public float NextCheckPeriod;

	// Token: 0x040017BC RID: 6076
	[NonSerialized]
	public float NextGo;

	// Token: 0x040017BD RID: 6077
	[NonSerialized]
	public float RunDist;

	// Token: 0x040017BE RID: 6078
	[NonSerialized]
	public float RunSDist;

	// Token: 0x040017BF RID: 6079
	[NonSerialized]
	public CustomNavigationPoint ClosestPoint;

	// Token: 0x040017C0 RID: 6080
	[NonSerialized]
	public EnemyInfo ClosestPerson;

	// Token: 0x040017C1 RID: 6081
	[NonSerialized]
	public bool AllPursuit_1;

	// Token: 0x040017C2 RID: 6082
	[NonSerialized]
	public float PrevDistPursuit;

	// Token: 0x040017C3 RID: 6083
	[NonSerialized]
	public float PossibleRadiusLostTime;

	// Token: 0x020022BF RID: 8895
	[CompilerGenerated]
	public class Class250
	{
		// Token: 0x06010EF9 RID: 69369 RVA: 0x00646624 File Offset: 0x00644824
		public bool method_0(GroupPoint point)
		{
			Vector3 vector = point.Position - this.closestPerson.CurrPosition;
			float num = Mathf.Abs(vector.y);
			vector.y = 0f;
			return num <= 1.5f;
		}

		// Token: 0x0400D18B RID: 53643
		public EnemyInfo closestPerson;
	}
}
