using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000429 RID: 1065
public class GClass511 : GClass510
{
	// Token: 0x060022BA RID: 8890 RVA: 0x00302D08 File Offset: 0x00300F08
	public GClass511(BotOwner owner, PatrollingData data) : base(owner, data)
	{
		List<BotOwner> followers = owner.Boss.Followers;
		owner.Boss.OnFollowerStatusChange += this.method_5;
		foreach (BotOwner bot in followers)
		{
			this.method_4(bot);
		}
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x0018DD59 File Offset: 0x0018BF59
	public override void Update()
	{
		this.method_2(new Action(base.Update));
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x00302D98 File Offset: 0x00300F98
	public void method_1()
	{
		bool flag = this.PatrollingData_0.Status == PatrolStatus.pause;
		bool flag2;
		if ((flag2 = (Mathf.Abs(this.PatrollingData_0.CurPatrolPoint.Position.y - this.BotOwner_0.Transform.position.y) < 1f && this.Float_1 < 4f)) != this.Bool_0)
		{
			this.Bool_0 = flag2;
			foreach (BotOwner botOwner in this.List_0)
			{
				botOwner.BotFollower.PatrolDataFollower.SetCloseToTarget(this.Bool_0);
			}
			foreach (BotOwner botOwner2 in this.List_1)
			{
				botOwner2.BotFollower.PatrolDataFollower.SetCloseToTarget(this.Bool_0);
			}
			if (flag2 && flag)
			{
				this.PatrollingData_0.Unpause();
			}
		}
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x00302EC4 File Offset: 0x003010C4
	public void method_2(Action baseUpdate)
	{
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		if (this.BotOwner_0.PatrollingData.Way.PatrolType == PatrolType.reserved)
		{
			if (this.Float_3 < Time.time)
			{
				this.Float_3 = Time.time + 25f;
				for (int i = 0; i < this.BotOwner_0.Boss.Followers.Count; i++)
				{
					BotOwner botOwner = this.BotOwner_0.Boss.Followers[i];
					PatrolPointContainer point = new PatrolPointContainer(this.BotOwner_0.PatrollingData.CurPatrolPoint.TargetPoint.GetSubPoint(i));
					if (botOwner != null && botOwner.PatrollingData != null && botOwner.PatrollingData.PointControl != null)
					{
						botOwner.PatrollingData.PointControl.SetTarget(point, -1);
					}
				}
				return;
			}
		}
		else
		{
			bool flag = this.PatrollingData_0.Status == PatrolStatus.pause;
			this.method_1();
			bool flag2 = this.method_3(this.List_1);
			bool flag3 = this.method_3(this.List_0);
			int num = 0;
			bool flag4 = flag2;
			bool isFront = true;
			foreach (BotOwner botOwner2 in this.List_0)
			{
				GStruct25 trg;
				if (flag4)
				{
					PatrolPoint subPoint = this.BotOwner_0.PatrollingData.CurPatrolPoint.GetSubPoint(num);
					trg = new GStruct25(subPoint.Position, subPoint.ShallSit, subPoint.PointWithLookSides);
				}
				else if ((botOwner2.Position - this.BotOwner_0.Position).sqrMagnitude < 100f)
				{
					trg = new GStruct25(botOwner2.Position);
				}
				else
				{
					PatrolPoint subPoint2 = this.BotOwner_0.PatrollingData.CurPatrolPoint.GetSubPoint(num);
					trg = new GStruct25(subPoint2.Position, subPoint2.ShallSit, subPoint2.PointWithLookSides);
					GClass510.FrontPos(this.BotOwner_0, isFront, this.List_0.Count, num);
				}
				num++;
				botOwner2.BotFollower.PatrolDataFollower.SetTarget(trg, null);
				botOwner2.BotFollower.PatrolDataFollower.SetProblemsSomebody(!flag2 || !flag3);
			}
			if (flag4)
			{
				if (flag)
				{
					this.PatrollingData_0.Unpause();
				}
			}
			else if (!flag)
			{
				this.PatrollingData_0.Pause();
			}
			baseUpdate();
		}
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x0030316C File Offset: 0x0030136C
	public bool method_3(List<BotOwner> followers)
	{
		using (List<BotOwner>.Enumerator enumerator = followers.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.BotFollower.PatrolDataFollower.HaveProblems)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x003031CC File Offset: 0x003013CC
	public void method_4(BotOwner bot)
	{
		bool flag = this.List_1.Count <= this.List_0.Count;
		WildSpawnType role = bot.Profile.Info.Settings.Role;
		if (role != WildSpawnType.followerKolontayAssault)
		{
			if (role == WildSpawnType.followerKolontaySecurity)
			{
				flag = false;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			bot.BotFollower.PatrolDataFollower.Init(PatrolFollowerType.Scout, this);
			this.List_1.Add(bot);
		}
		else
		{
			bot.BotFollower.PatrolDataFollower.Init(PatrolFollowerType.CloseCover, this);
			this.List_0.Add(bot);
		}
		if (this.BotOwner_0.PatrollingData.Way == null)
		{
			this.BotOwner_0.PatrollingData.PointChooser.ChooseStartWay();
		}
		this.BotOwner_0.PatrollingData.PointChooser.FindPointForFollower(bot, this.BotOwner_0.PatrollingData.Way);
	}

	// Token: 0x060022C0 RID: 8896 RVA: 0x0018DD6D File Offset: 0x0018BF6D
	public void method_5(BotOwner bot, FollowerStatusChange status)
	{
		if (status == FollowerStatusChange.Add)
		{
			this.method_4(bot);
			return;
		}
		if (status != FollowerStatusChange.Remove)
		{
			return;
		}
		this.List_0.Remove(bot);
		this.List_1.Remove(bot);
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x0018DD9A File Offset: 0x0018BF9A
	public override void Dispose()
	{
		this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_5;
	}

	// Token: 0x040018B4 RID: 6324
	[NonSerialized]
	public List<BotOwner> List_0 = new List<BotOwner>();

	// Token: 0x040018B5 RID: 6325
	[NonSerialized]
	public List<BotOwner> List_1 = new List<BotOwner>();

	// Token: 0x040018B6 RID: 6326
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040018B7 RID: 6327
	[NonSerialized]
	public float Float_2;

	// Token: 0x040018B8 RID: 6328
	[NonSerialized]
	public float Float_3;
}
