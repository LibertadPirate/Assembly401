using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020002DB RID: 731
public class StandartBotBrain : GClass429
{
	// Token: 0x170004A3 RID: 1187
	// (get) Token: 0x0600156F RID: 5487 RVA: 0x001841AA File Offset: 0x001823AA
	// (set) Token: 0x06001570 RID: 5488 RVA: 0x001841B2 File Offset: 0x001823B2
	public AICoreAgentClass<BotLogicDecision> Agent { get; set; }

	// Token: 0x170004A4 RID: 1188
	// (get) Token: 0x06001571 RID: 5489 RVA: 0x001841BB File Offset: 0x001823BB
	// (set) Token: 0x06001572 RID: 5490 RVA: 0x001841C3 File Offset: 0x001823C3
	public BaseBrain BaseBrain { get; set; }

	// Token: 0x14000038 RID: 56
	// (add) Token: 0x06001573 RID: 5491 RVA: 0x002BF570 File Offset: 0x002BD770
	// (remove) Token: 0x06001574 RID: 5492 RVA: 0x002BF5A8 File Offset: 0x002BD7A8
	public event Action<BaseBrain> OnSetStrategy;

	// Token: 0x170004A5 RID: 1189
	// (get) Token: 0x06001575 RID: 5493 RVA: 0x001841CC File Offset: 0x001823CC
	// (set) Token: 0x06001576 RID: 5494 RVA: 0x001841D4 File Offset: 0x001823D4
	public string GetStateName { get; set; }

	// Token: 0x170004A6 RID: 1190
	// (get) Token: 0x06001577 RID: 5495 RVA: 0x002BF5E0 File Offset: 0x002BD7E0
	public BotLogicDecision? LastDecision
	{
		get
		{
			if (this.Agent == null)
			{
				return null;
			}
			return new BotLogicDecision?(this.Agent.LastResult().Action);
		}
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x001841DD File Offset: 0x001823DD
	public StandartBotBrain(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x001841E6 File Offset: 0x001823E6
	public string GetCustomData()
	{
		return this.Agent.GetCustomData();
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x002BF614 File Offset: 0x002BD814
	public void Activate()
	{
		switch (this.BotOwner_0.Profile.Info.Settings.Role)
		{
		case WildSpawnType.marksman:
			this.BaseBrain = new GClass346(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossTest:
			this.BaseBrain = new GClass320(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossBully:
			this.BaseBrain = new GClass314(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerBully:
			this.BaseBrain = new GClass332(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossKilla:
			this.BaseBrain = new GClass342(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossKojaniy:
			this.BaseBrain = new GClass357(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerKojaniy:
			this.BaseBrain = new BossKojaniyBrainClass(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.pmcBot:
		case WildSpawnType.arenaFighterEvent:
			this.BaseBrain = new GClass349(this.BotOwner_0, false);
			goto IL_587;
		case WildSpawnType.cursedAssault:
			this.BaseBrain = new GClass322(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossGluhar:
			this.BaseBrain = new GClass338(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerGluharAssault:
			this.BaseBrain = new GClass339(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerGluharSecurity:
		case WildSpawnType.followerGluharSnipe:
			this.BaseBrain = new GClass340(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerGluharScout:
			this.BaseBrain = new GClass341(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerSanitar:
			this.BaseBrain = new GClass333(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossSanitar:
			this.BaseBrain = new GClass317(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.assaultGroup:
			this.BaseBrain = new GClass311(this.BotOwner_0, true);
			goto IL_587;
		case WildSpawnType.sectantWarrior:
			this.BaseBrain = new GClass360(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.sectantPriest:
			this.BaseBrain = new GClass362(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossTagilla:
		case WildSpawnType.infectedTagilla:
			this.BaseBrain = new GClass319(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerTagilla:
			this.BaseBrain = new GClass334(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.exUsec:
			this.BaseBrain = new ExUsecBrainClass(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.gifter:
			this.BaseBrain = new GClass336(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossKnight:
			this.BaseBrain = new BossKnightBrainClass(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerBigPipe:
			this.BaseBrain = new GClass329(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerBirdEye:
			this.BaseBrain = new GClass330(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossZryachiy:
			this.BaseBrain = new GClass321(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerZryachiy:
			this.BaseBrain = new GClass335(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossBoar:
			this.BaseBrain = new GClass312(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerBoar:
			this.BaseBrain = new GClass331(this.BotOwner_0, false);
			goto IL_587;
		case WildSpawnType.arenaFighter:
			this.BaseBrain = new GClass310(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossBoarSniper:
			this.BaseBrain = new GClass313(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.crazyAssaultEvent:
			this.BaseBrain = new GClass325(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.peacefullZryachiyEvent:
			this.BaseBrain = new GClass347(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.sectactPriestEvent:
			this.BaseBrain = new GClass352(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.ravangeZryachiyEvent:
			this.BaseBrain = new GClass351(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerBoarClose1:
		case WildSpawnType.followerBoarClose2:
			this.BaseBrain = new GClass331(this.BotOwner_0, true);
			goto IL_587;
		case WildSpawnType.bossKolontay:
			this.BaseBrain = new GClass343(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerKolontayAssault:
			this.BaseBrain = new GClass344(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.followerKolontaySecurity:
			this.BaseBrain = new GClass345(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.shooterBTR:
			this.BaseBrain = new GClass354(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossPartisan:
			this.BaseBrain = new GClass316(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.pmcBEAR:
			this.BaseBrain = new GClass348(this.BotOwner_0, false);
			goto IL_587;
		case WildSpawnType.pmcUSEC:
			this.BaseBrain = new GClass350(this.BotOwner_0, false);
			goto IL_587;
		case WildSpawnType.sectantPredvestnik:
			this.BaseBrain = new GClass361(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.sectantPrizrak:
			this.BaseBrain = new GClass363(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.sectantOni:
			this.BaseBrain = new GClass353(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.infectedAssault:
		case WildSpawnType.infectedPmc:
		case WildSpawnType.infectedCivil:
		case WildSpawnType.infectedLaborant:
			this.BaseBrain = new GClass324(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossTagillaAgro:
			this.BaseBrain = new GClass318(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.bossKillaAgro:
			this.BaseBrain = new GClass315(this.BotOwner_0);
			goto IL_587;
		case WildSpawnType.tagillaHelperAgro:
			this.BaseBrain = new GClass364(this.BotOwner_0);
			goto IL_587;
		}
		this.BaseBrain = new GClass355(this.BotOwner_0);
		IL_587:
		BaseBrain baseBrain = this.BaseBrain;
		string name = this.BotOwner_0.name + " " + this.BotOwner_0.Profile.Info.Settings.Role.ToString();
		this.Agent = new AICoreAgentClass<BotLogicDecision>(this.BotOwner_0.BotsController.AICoreController, baseBrain, BotActionNodesClass.ActionsList(this.BotOwner_0), this.BotOwner_0.gameObject, name, new Func<BotLogicDecision, BotNodeAbstractClass>(this.method_0));
		Action<BaseBrain> onSetStrategy = this.OnSetStrategy;
		if (onSetStrategy == null)
		{
			return;
		}
		onSetStrategy(this.BaseBrain);
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x001841F3 File Offset: 0x001823F3
	public bool IsProblem()
	{
		return this.Agent.IsProblem();
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00184200 File Offset: 0x00182400
	public void SetHandlerName(string info)
	{
		this.GetStateName = info;
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x00184209 File Offset: 0x00182409
	public void Deactivate()
	{
		this.BaseBrain.Dispose();
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x00184216 File Offset: 0x00182416
	public string ActiveLayerName()
	{
		return this.Agent.UsingLayer;
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x00184223 File Offset: 0x00182423
	public string GetLastNode()
	{
		return this.Agent.GetActiveNodeName();
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x00184230 File Offset: 0x00182430
	public string GetActiveNodeReason()
	{
		return this.Agent.GetActiveNodeReason();
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x0018423D File Offset: 0x0018243D
	public CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> getCoverPointMain2, bool checkCurrent)
	{
		return this.BaseBrain.FindPoint(data, getCoverPointMain2, checkCurrent);
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x0018424D File Offset: 0x0018244D
	public string DebugHandler()
	{
		return string.Format("{0} {1}\n{2}", this.BotOwner_0.Id, this.BaseBrain.DebugHandler(), this.GetLastNode());
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x0018427A File Offset: 0x0018247A
	public void Dispose()
	{
		BaseBrain baseBrain = this.BaseBrain;
		if (baseBrain != null)
		{
			baseBrain.Dispose();
		}
		AICoreAgentClass<BotLogicDecision> agent = this.Agent;
		if (agent == null)
		{
			return;
		}
		agent.Dispose();
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x0018429D File Offset: 0x0018249D
	public int NodeRepeats()
	{
		return this.Agent.NodeRepeats();
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x001842AA File Offset: 0x001824AA
	[CompilerGenerated]
	public BotNodeAbstractClass method_0(BotLogicDecision decision)
	{
		return BotActionNodesClass.CreateNode(decision, this.BotOwner_0);
	}
}
