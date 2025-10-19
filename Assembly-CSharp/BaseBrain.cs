using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020002D6 RID: 726
public abstract class BaseBrain : AICoreStrategyAbstractClass<BotLogicDecision>
{
	// Token: 0x170004A1 RID: 1185
	// (get) Token: 0x060014C5 RID: 5317 RVA: 0x00183BEF File Offset: 0x00181DEF
	public AICoreLayerClass<BotLogicDecision> CurLayerInfo
	{
		get
		{
			return base.GClass35_0;
		}
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x002BE034 File Offset: 0x002BC234
	public BaseBrain(BotOwner owner)
	{
		this.Owner = owner;
		bool flag = DebugBotData.UseDebugData && DebugBotData.Instance.DebugBrain;
		this.Debug = new GClass71(owner, 1000);
		base.method_0(1000, this.Debug, flag);
		if (flag)
		{
			this.ActivateDebug(DebugBotData.Instance.DebugBotDesition);
		}
		this.method_5(owner);
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x002BE0A4 File Offset: 0x002BC2A4
	public void ActivateDebug(DebugBotDesition logic)
	{
		GClass71 gclass;
		if (base.HaveLayer<GClass71>(out gclass))
		{
			if (!base.method_2(gclass))
			{
				base.method_1(1000);
			}
			gclass.Desition = logic;
		}
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x00183BF7 File Offset: 0x00181DF7
	public void DeactivateDebug()
	{
		if (base.HaveLayer<GClass71>())
		{
			base.method_3(1000);
			this.Debug.Desition = DebugBotDesition.none;
		}
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x002BE0D8 File Offset: 0x002BC2D8
	public CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> getCoverPointMain2, bool checkCurrent)
	{
		BaseLogicLayerSimpleAbstractClass baseLogicLayerSimpleAbstractClass = base.GClass35_0 as BaseLogicLayerSimpleAbstractClass;
		if (baseLogicLayerSimpleAbstractClass == null)
		{
			return data.Bot.Covers.FindClosestPoint(data.CenterPos, false, null);
		}
		return baseLogicLayerSimpleAbstractClass.FindPoint(data, getCoverPointMain2, checkCurrent);
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x002BE118 File Offset: 0x002BC318
	public void ActivateLayers(List<int> layers)
	{
		foreach (int index in layers)
		{
			base.method_1(index);
		}
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x002BE168 File Offset: 0x002BC368
	public void CalcActionNextFrame()
	{
		BaseLogicLayerSimpleAbstractClass baseLogicLayerSimpleAbstractClass = base.GClass35_0 as BaseLogicLayerSimpleAbstractClass;
		if (baseLogicLayerSimpleAbstractClass == null)
		{
			return;
		}
		baseLogicLayerSimpleAbstractClass.CalcActionNextFrame(null);
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x00183C18 File Offset: 0x00181E18
	public string DebugHandler()
	{
		return this.ToString();
	}

	// Token: 0x060014CD RID: 5325
	public abstract string ShortName();

	// Token: 0x060014CE RID: 5326
	public abstract GClass671 EventsPriority();

	// Token: 0x060014CF RID: 5327 RVA: 0x002BE194 File Offset: 0x002BC394
	public void method_5(BotOwner owner)
	{
		GClass671 gclass = this.EventsPriority();
		if (gclass == null)
		{
			return;
		}
		if (gclass.Khorovod > 0)
		{
			GClass73 layer = new GClass73(owner, gclass.Khorovod);
			base.method_0(503, layer, false);
		}
		if (gclass.ForceAttack > 0)
		{
			GClass62 layer2 = new GClass62(owner, gclass.ForceAttack);
			base.method_0(501, layer2, false);
		}
		if (gclass.ForcePersuit > 0)
		{
			Class105 layer3 = new Class105(owner, gclass.ForcePersuit);
			base.method_0(502, layer3, false);
		}
		if (gclass.FollowPlayer > 0)
		{
			GClass72 layer4 = new GClass72(owner, gclass.FollowPlayer);
			base.method_0(504, layer4, false);
		}
		if (gclass.HalloweenHide > 0)
		{
			GClass61 layer5 = new GClass61(owner, gclass.HalloweenHide);
			base.method_0(506, layer5, true);
		}
		if (gclass.GoToGenerator > 0)
		{
			GClass136 layer6 = new GClass136(owner, gclass.GoToGenerator, false, CoverLevel.Lay, true);
			base.method_0(507, layer6, false);
		}
	}

	// Token: 0x04000FBE RID: 4030
	public const int DEBUG_LOGIC = 1000;

	// Token: 0x04000FBF RID: 4031
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x04000FC0 RID: 4032
	[NonSerialized]
	public GClass71 Debug;
}
