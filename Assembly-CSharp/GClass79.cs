using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000304 RID: 772
public class GClass79 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x0600174E RID: 5966 RVA: 0x0018587C File Offset: 0x00183A7C
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork;
		}
	}

	// Token: 0x0600174F RID: 5967 RVA: 0x002C82DC File Offset: 0x002C64DC
	public GClass79(BotOwner bot, int priority, ECoverPatrolControls controls, float minDist, float maxDist, ECoverPointSpecial specialsToEvade) : base(bot, priority)
	{
		this.EcoverPointSpecial_0 = specialsToEvade;
		this.Bool_7 = (this.EcoverPointSpecial_0 > (ECoverPointSpecial)0);
		this.Float_5 = minDist * minDist;
		this.Float_4 = maxDist * maxDist;
		switch (controls)
		{
		case ECoverPatrolControls.byY:
			this.Bool_4 = true;
			break;
		case ECoverPatrolControls.distances:
			this.Bool_5 = true;
			break;
		case ECoverPatrolControls.both:
			this.Bool_4 = true;
			this.Bool_5 = true;
			break;
		}
		this.method_13();
	}

	// Token: 0x06001750 RID: 5968 RVA: 0x002C8384 File Offset: 0x002C6584
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.CustomNavigationPoint_0 == null || (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.IsSpotted))
		{
			this.method_14();
		}
		if (this.Boolean_0)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
			}
			if (base.method_12(20f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
		}
		else
		{
			if ((float)this.BotOwner_0.WeaponManager.Reload.BulletCount / (float)this.BotOwner_0.WeaponManager.Reload.MaxBulletCount < 0.6f && this.Float_7 < Time.time)
			{
				this.Float_7 = Time.time + 30f;
				this.BotOwner_0.WeaponManager.Reload.TryReload();
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				if ((this.BotOwner_0.Memory.CurCustomCoverPoint.Position - this.BotOwner_0.Position).sqrMagnitude <= 2f)
				{
					this.Float_6 = Time.time;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "wait", null);
				}
				if (base.method_12(20f))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run2cov", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "notClose", null);
			}
			else
			{
				if (base.method_12(20f))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run2cov", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "toCov", null);
			}
		}
	}

	// Token: 0x06001751 RID: 5969 RVA: 0x001858AC File Offset: 0x00183AAC
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001752 RID: 5970 RVA: 0x001858AF File Offset: 0x00183AAF
	public override string Name()
	{
		return "PtrlBirdEye";
	}

	// Token: 0x06001753 RID: 5971 RVA: 0x001858B6 File Offset: 0x00183AB6
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001754 RID: 5972 RVA: 0x001858D0 File Offset: 0x00183AD0
	public override AICoreActionEndStruct EndHeal()
	{
		return base.EndHeal();
	}

	// Token: 0x06001755 RID: 5973 RVA: 0x002C851C File Offset: 0x002C671C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Float_8 > Time.time && !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		this.Float_8 = Time.time + 2f;
		if (this.Boolean_0)
		{
			return new AICoreActionEndStruct("meds", true);
		}
		if (this.method_18(25f) && !this.method_16(this.BotOwner_0.Position, this.Float_5, this.Float_4))
		{
			this.method_14();
			return new AICoreActionEndStruct("notGood", true);
		}
		if (this.method_18(90f))
		{
			this.method_14();
			return new AICoreActionEndStruct("timeHasCome", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.IsSpotted)
		{
			this.CustomNavigationPoint_0 = null;
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001756 RID: 5974 RVA: 0x002C8624 File Offset: 0x002C6824
	public void method_13()
	{
		GClass79.Class215 @class = new GClass79.Class215();
		@class.gclass79_0 = this;
		@class.maxFarDist = 2500;
		if (this.Bool_4)
		{
			@class.maxFarDist = 6400;
		}
		List<GroupPoint> list = this.BotOwner_0.BotsController.CoversData.Points.Where(new Func<GroupPoint, bool>(@class.method_0)).ToList<GroupPoint>();
		int num = 20;
		if (this.Bool_4)
		{
			list.Sort(new Comparison<GroupPoint>(this.method_17));
			for (int i = 0; i < num; i++)
			{
				if (i >= list.Count)
				{
					return;
				}
				this.List_0.Add(list[i]);
			}
		}
		else
		{
			this.List_0 = list.RandomElement(num).ToList<GroupPoint>();
		}
	}

	// Token: 0x06001757 RID: 5975 RVA: 0x002C86E4 File Offset: 0x002C68E4
	public void method_14()
	{
		if (Time.time - this.Float_3 < 1f)
		{
			return;
		}
		CustomNavigationPoint customNavigationPoint_ = this.CustomNavigationPoint_0;
		if (customNavigationPoint_ != null)
		{
			customNavigationPoint_.Spotted(1f);
		}
		CustomNavigationPoint customNavigationPoint = null;
		if (this.List_0.Count > 0)
		{
			Vector3 position = this.List_0.RandomElement<GroupPoint>().Position;
			customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(position, new Func<GroupPoint, bool>(this.method_19), false, 1000);
			if (customNavigationPoint == null)
			{
				customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(position, new Func<GroupPoint, bool>(this.method_20), false, 1000);
			}
		}
		if (customNavigationPoint == null)
		{
			customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(this.method_21), false, 1000);
		}
		this.CustomNavigationPoint_0 = customNavigationPoint;
		this.Float_3 = Time.time;
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
	}

	// Token: 0x06001758 RID: 5976 RVA: 0x001858D8 File Offset: 0x00183AD8
	public bool method_15(GroupPoint point)
	{
		return !this.Bool_7 || point.Special == (ECoverPointSpecial)0 || (this.EcoverPointSpecial_0 & point.Special) != this.EcoverPointSpecial_0;
	}

	// Token: 0x06001759 RID: 5977 RVA: 0x002C87E8 File Offset: 0x002C69E8
	public bool method_16(Vector3 point, float minDist, float maxDist)
	{
		if (this.Bool_6)
		{
			return true;
		}
		if (!this.Bool_5)
		{
			return true;
		}
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (!(botOwner == this.BotOwner_0))
			{
				float sqrMagnitude = ((botOwner.Mover.TargetPoint ?? botOwner.Position) - point).sqrMagnitude;
				if (sqrMagnitude > maxDist)
				{
					return false;
				}
				if (sqrMagnitude < minDist)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x002C8888 File Offset: 0x002C6A88
	public int method_17(GroupPoint pointA, GroupPoint pointB)
	{
		int result;
		try
		{
			if (pointA == pointB)
			{
				result = 0;
			}
			else if (pointA.Position.y < pointB.Position.y)
			{
				result = 1;
			}
			else
			{
				result = -1;
			}
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
		return result;
	}

	// Token: 0x0600175B RID: 5979 RVA: 0x00185906 File Offset: 0x00183B06
	public bool method_18(float period)
	{
		return Time.time - this.Float_6 > period;
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x00185917 File Offset: 0x00183B17
	[CompilerGenerated]
	public bool method_19(GroupPoint x)
	{
		return !x.IsSpotted && x.IsFreeById(this.BotOwner_0.Id) && this.method_16(x.Position, this.Float_5, this.Float_4) && this.method_15(x);
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x00185957 File Offset: 0x00183B57
	[CompilerGenerated]
	public bool method_20(GroupPoint x)
	{
		return !x.IsSpotted && x.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x00185974 File Offset: 0x00183B74
	[CompilerGenerated]
	public bool method_21(GroupPoint x)
	{
		return !x.IsSpotted && x.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x040010D2 RID: 4306
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040010D3 RID: 4307
	[NonSerialized]
	public List<GroupPoint> List_0 = new List<GroupPoint>();

	// Token: 0x040010D4 RID: 4308
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040010D5 RID: 4309
	[NonSerialized]
	public float Float_3 = -10f;

	// Token: 0x040010D6 RID: 4310
	[NonSerialized]
	public float Float_4 = 10000f;

	// Token: 0x040010D7 RID: 4311
	[NonSerialized]
	public float Float_5 = 900f;

	// Token: 0x040010D8 RID: 4312
	[NonSerialized]
	public float Float_6;

	// Token: 0x040010D9 RID: 4313
	[NonSerialized]
	public float Float_7;

	// Token: 0x040010DA RID: 4314
	[NonSerialized]
	public float Float_8;

	// Token: 0x040010DB RID: 4315
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040010DC RID: 4316
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040010DD RID: 4317
	[NonSerialized]
	public ECoverPointSpecial EcoverPointSpecial_0;

	// Token: 0x040010DE RID: 4318
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040010DF RID: 4319
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x02002294 RID: 8852
	[CompilerGenerated]
	public class Class215
	{
		// Token: 0x06010E98 RID: 69272 RVA: 0x0064590C File Offset: 0x00643B0C
		public bool method_0(GroupPoint x)
		{
			return x.CorePointInGame == this.gclass79_0.BotOwner_0.StartCorePoint && (this.gclass79_0.BotOwner_0.Position - x.Position).sqrMagnitude < (float)this.maxFarDist;
		}

		// Token: 0x0400D11C RID: 53532
		public GClass79 gclass79_0;

		// Token: 0x0400D11D RID: 53533
		public int maxFarDist;
	}
}
