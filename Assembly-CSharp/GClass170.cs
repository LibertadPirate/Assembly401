using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200036B RID: 875
public class GClass170 : GClass168
{
	// Token: 0x170004D6 RID: 1238
	// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x00189E2A File Offset: 0x0018802A
	public float MIN_DIST_TO_TELEPORT
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT;
		}
	}

	// Token: 0x170004D7 RID: 1239
	// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x00189E46 File Offset: 0x00188046
	public float CHANCE_TELEPORT
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_TELEPORT_CHANCE;
		}
	}

	// Token: 0x170004D8 RID: 1240
	// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x00189E62 File Offset: 0x00188062
	public float MIN_DIST_TO_NEXT_COVER
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.BOSS_ZRYACHIY_MIN_DIST_TO_NEXT_COVER;
		}
	}

	// Token: 0x170004D9 RID: 1241
	// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x00189E7E File Offset: 0x0018807E
	public float Single_1
	{
		get
		{
			return this.BotOwner_0.ShootData.LastTriggerPressd;
		}
	}

	// Token: 0x06001CAA RID: 7338 RVA: 0x002E7508 File Offset: 0x002E5708
	public GClass170(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.BotPersonalStats.OnKillTarget += this.method_23;
		this.BotOwner_0.BotPersonalStats.OnHitTarget += this.method_22;
		foreach (AIPlaceInfo aiplaceInfo in this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)
		{
			AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
			if (aiplaceInfoLogicZryachiy != null && aiplaceInfoLogicZryachiy.ControllableZone)
			{
				aiplaceInfo.OnPlayerEnter += this.method_19;
				aiplaceInfo.OnPlayerExit += this.method_20;
			}
		}
		this.List_0 = this.BotOwner_0.VoxelesPersonalData.Points(new Func<CustomNavigationPoint, bool>(this.method_25));
	}

	// Token: 0x06001CAB RID: 7339 RVA: 0x002E7650 File Offset: 0x002E5850
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.Bool_4 && goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "CanSh", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "inCover", null);
		}
		else
		{
			if (!this.Bool_5)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.crawl, "crawl_1", null);
			}
			this.Bool_5 = false;
			if (base.method_15())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.teleportToCover, "tp2", null);
			}
			if (Time.time - this.BotOwner_0.ActivateTime < 15f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "toC1", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.crawl, "crawl_TP", null);
		}
	}

	// Token: 0x06001CAC RID: 7340 RVA: 0x002E7738 File Offset: 0x002E5938
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		GClass170.Class229 @class = new GClass170.Class229();
		@class.gclass170_0 = this;
		data.PlaceInfo = base.Nullable_0;
		if (base.Nullable_0 != null)
		{
			@class.sD = this.MIN_DIST_TO_NEXT_COVER * this.MIN_DIST_TO_NEXT_COVER;
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(@class.method_0), false, 1000);
			if (closestPoint != null)
			{
				return closestPoint;
			}
			this.List_0.Clear();
			if (this.List_0.Count > 0)
			{
				return this.List_0.RandomElement<CustomNavigationPoint>();
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001CAD RID: 7341 RVA: 0x00189E90 File Offset: 0x00188090
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001CAE RID: 7342 RVA: 0x00189EA2 File Offset: 0x001880A2
	public override string Name()
	{
		return "ZryachiyFight";
	}

	// Token: 0x06001CAF RID: 7343 RVA: 0x00189EA9 File Offset: 0x001880A9
	public override AICoreActionEndStruct EndCrawlNode()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (this.Bool_4)
			{
				this.Bool_4 = false;
			}
			return new AICoreActionEndStruct("inCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CB0 RID: 7344 RVA: 0x002E77E4 File Offset: 0x002E59E4
	public override AICoreActionEndStruct EndLayNode()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!goalEnemy.IsVisible && this.Bool_6 && Time.time - goalEnemy.LastChangeVisionTime > 10f)
		{
			this.Bool_6 = false;
			this.method_21();
			return new AICoreActionEndStruct("loseVision", true);
		}
		if (this.method_24() && Time.time - this.Single_1 > 10f)
		{
			this.method_21();
			return new AICoreActionEndStruct("KillSoon", true);
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && !goalEnemy.CanShoot)
		{
			this.method_21();
			return new AICoreActionEndStruct("needHeal", true);
		}
		float num = Time.time - this.Float_3;
		float num2 = Time.time - this.Single_1;
		if (num2 < 1f && num > num2 + 5f)
		{
			if (this.Float_5 < Time.time)
			{
				this.Float_5 = Time.time + this.Float_6;
				this.Int_3++;
				if (this.Int_3 >= this.Int_4)
				{
					this.method_21();
					return new AICoreActionEndStruct("hitChange", true);
				}
			}
		}
		else
		{
			this.Int_3 = 0;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CB1 RID: 7345 RVA: 0x00189EDE File Offset: 0x001880DE
	public void method_19(Player obj)
	{
	}

	// Token: 0x06001CB2 RID: 7346 RVA: 0x00189EE0 File Offset: 0x001880E0
	public void method_20(Player obj)
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.Person.Id == obj.Id)
		{
			this.Bool_6 = true;
		}
	}

	// Token: 0x06001CB3 RID: 7347 RVA: 0x002E7924 File Offset: 0x002E5B24
	public void method_21()
	{
		this.BotOwner_0.Memory.Spotted(false, null, null);
		this.Bool_4 = true;
		this.Int_3 = 0;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = base.method_16();
		if (goalEnemy != null && (goalEnemy.Distance <= this.MIN_DIST_TO_TELEPORT || !flag))
		{
			try
			{
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		this.Bool_5 = GClass856.IsTrue100(this.CHANCE_TELEPORT);
		try
		{
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001CB4 RID: 7348 RVA: 0x00189F1D File Offset: 0x0018811D
	public void method_22(IPlayer arg1, DamageInfoStruct arg2, EBodyPart arg3)
	{
		this.Bool_4 = true;
		this.Float_3 = Time.time;
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x00189F31 File Offset: 0x00188131
	public void method_23(string arg1, DamageInfoStruct arg2)
	{
		this.Float_4 = Time.time;
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x00189F3E File Offset: 0x0018813E
	public bool method_24()
	{
		return Time.time - this.Float_4 < 10f;
	}

	// Token: 0x06001CB7 RID: 7351 RVA: 0x00189F53 File Offset: 0x00188153
	public override void Dispose()
	{
		this.BotOwner_0.BotPersonalStats.OnHitTarget -= this.method_22;
		this.BotOwner_0.BotPersonalStats.OnKillTarget -= this.method_23;
		base.Dispose();
	}

	// Token: 0x06001CB8 RID: 7352 RVA: 0x002E79C8 File Offset: 0x002E5BC8
	[CompilerGenerated]
	public bool method_25(CustomNavigationPoint x)
	{
		return (x.Position - this.BotOwner_0.Position).sqrMagnitude <= 22500f;
	}

	// Token: 0x040013A6 RID: 5030
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040013A7 RID: 5031
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040013A8 RID: 5032
	[NonSerialized]
	public float Float_3 = float.MinValue;

	// Token: 0x040013A9 RID: 5033
	[NonSerialized]
	public float Float_4 = float.MinValue;

	// Token: 0x040013AA RID: 5034
	[NonSerialized]
	public float Float_5 = float.MinValue;

	// Token: 0x040013AB RID: 5035
	[NonSerialized]
	public float Float_6 = 0.5f;

	// Token: 0x040013AC RID: 5036
	[NonSerialized]
	public int Int_3;

	// Token: 0x040013AD RID: 5037
	[NonSerialized]
	public int Int_4 = 10;

	// Token: 0x040013AE RID: 5038
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040013AF RID: 5039
	[NonSerialized]
	public List<CustomNavigationPoint> List_0 = new List<CustomNavigationPoint>();

	// Token: 0x020022A5 RID: 8869
	[CompilerGenerated]
	public class Class229
	{
		// Token: 0x06010EBC RID: 69308 RVA: 0x00645C40 File Offset: 0x00643E40
		public bool method_0(GroupPoint x)
		{
			return x.PlaceId == this.gclass170_0.Nullable_0.Value && (x.Position - this.gclass170_0.BotOwner_0.Position).sqrMagnitude >= this.sD;
		}

		// Token: 0x0400D149 RID: 53577
		public GClass170 gclass170_0;

		// Token: 0x0400D14A RID: 53578
		public float sD;
	}
}
