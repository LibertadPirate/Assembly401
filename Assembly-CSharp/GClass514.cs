using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200042C RID: 1068
public class GClass514 : GClass510
{
	// Token: 0x060022CE RID: 8910 RVA: 0x003036EC File Offset: 0x003018EC
	public GClass514(BotOwner owner, PatrollingData data, PatrolFollowerType patrolFollowerType) : base(owner, data)
	{
		this.PatrolFollowerType_0 = patrolFollowerType;
		if (owner.Profile.Info.Settings.Role == WildSpawnType.bossGluhar || owner.Profile.Info.Settings.Role == WildSpawnType.bossTest)
		{
			this.Nullable_0 = new WildSpawnType?(WildSpawnType.followerGluharSecurity);
		}
		List<BotOwner> followers = owner.Boss.Followers;
		owner.Boss.OnFollowerStatusChange += this.method_2;
		foreach (BotOwner bot in followers)
		{
			this.method_1(bot);
		}
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x003037B4 File Offset: 0x003019B4
	public override void Update()
	{
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		if (this.BotOwner_0.PatrollingData.Way.PatrolType != PatrolType.reserved)
		{
			bool flag = this.PatrollingData_0.Status == PatrolStatus.pause;
			this.method_3();
			bool flag2 = this.method_4(this.List_0);
			int num = 0;
			foreach (BotOwner botOwner in this.List_0)
			{
				PatrolPoint subPoint = this.BotOwner_0.PatrollingData.CurPatrolPoint.GetSubPoint(num);
				GStruct25 trg = new GStruct25(subPoint.Position, subPoint.ShallSit, subPoint.PointWithLookSides);
				num++;
				botOwner.BotFollower.PatrolDataFollower.SetTarget(trg, null);
				botOwner.BotFollower.PatrolDataFollower.SetProblemsSomebody(!flag2);
			}
			if (flag)
			{
				this.PatrollingData_0.Unpause();
			}
			base.Update();
		}
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x003038D0 File Offset: 0x00301AD0
	public override void DrawGizmosSelected()
	{
		int num = 0;
		foreach (BotOwner botOwner in this.List_0)
		{
			num++;
		}
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x00303924 File Offset: 0x00301B24
	public void method_1(BotOwner bot)
	{
		if (this.Nullable_0 == null || this.Nullable_0.Value == bot.Profile.Info.Settings.Role)
		{
			PatrolFollowerType patrolFollowerType_ = this.PatrolFollowerType_0;
			bot.BotFollower.PatrolDataFollower.Init(patrolFollowerType_, this);
			this.List_0.Add(bot);
			if (this.BotOwner_0.PatrollingData.Way == null)
			{
				this.BotOwner_0.PatrollingData.PointChooser.ChooseStartWay();
			}
			this.BotOwner_0.PatrollingData.PointChooser.FindPointForFollower(bot, this.BotOwner_0.PatrollingData.Way);
		}
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x0018DE0E File Offset: 0x0018C00E
	public void method_2(BotOwner bot, FollowerStatusChange val)
	{
		if (val == FollowerStatusChange.Add)
		{
			this.method_1(bot);
			return;
		}
		if (val != FollowerStatusChange.Remove)
		{
			return;
		}
		this.List_0.Remove(bot);
	}

	// Token: 0x060022D3 RID: 8915 RVA: 0x003039DC File Offset: 0x00301BDC
	public void method_3()
	{
		if (this.Float_4 < Time.time)
		{
			this.Float_4 = Time.time + 2f;
			bool flag = this.PatrollingData_0.Status == PatrolStatus.pause;
			bool flag2;
			if ((flag2 = (Mathf.Abs(this.PatrollingData_0.CurPatrolPoint.Position.y - this.BotOwner_0.Transform.position.y) < 1f && this.Float_1 < 4f)) != this.Bool_0)
			{
				this.Bool_0 = flag2;
				foreach (BotOwner botOwner in this.List_0)
				{
					botOwner.BotFollower.PatrolDataFollower.SetCloseToTarget(this.Bool_0);
				}
				if (flag2 && flag)
				{
					this.PatrollingData_0.Unpause();
				}
			}
		}
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x00303AD8 File Offset: 0x00301CD8
	public bool method_4(List<BotOwner> followers)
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

	// Token: 0x060022D5 RID: 8917 RVA: 0x0018DE2E File Offset: 0x0018C02E
	public override void Dispose()
	{
		this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_2;
	}

	// Token: 0x040018BD RID: 6333
	[NonSerialized]
	public const float Float_2 = 8.6f;

	// Token: 0x040018BE RID: 6334
	[NonSerialized]
	public WildSpawnType? Nullable_0;

	// Token: 0x040018BF RID: 6335
	[NonSerialized]
	public List<BotOwner> List_0 = new List<BotOwner>();

	// Token: 0x040018C0 RID: 6336
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040018C1 RID: 6337
	[NonSerialized]
	public PatrolFollowerType PatrolFollowerType_0;

	// Token: 0x040018C2 RID: 6338
	[NonSerialized]
	public float Float_3;

	// Token: 0x040018C3 RID: 6339
	[NonSerialized]
	public float Float_4;
}
