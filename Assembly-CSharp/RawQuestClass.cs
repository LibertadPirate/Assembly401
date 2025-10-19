using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02002187 RID: 8583
public class RawQuestClass
{
	// Token: 0x06010AD9 RID: 68313 RVA: 0x0022D6CC File Offset: 0x0022B8CC
	public RawQuestClass()
	{
	}

	// Token: 0x06010ADA RID: 68314 RVA: 0x0022D6D4 File Offset: 0x0022B8D4
	public RawQuestClass(string id)
	{
		this.Id = id;
	}

	// Token: 0x17002C44 RID: 11332
	// (get) Token: 0x06010ADB RID: 68315 RVA: 0x0022D6E3 File Offset: 0x0022B8E3
	// (set) Token: 0x06010ADC RID: 68316 RVA: 0x0022D6EB File Offset: 0x0022B8EB
	[JsonProperty("_id")]
	public string Id { get; set; }

	// Token: 0x17002C45 RID: 11333
	// (get) Token: 0x06010ADD RID: 68317 RVA: 0x0022D6F4 File Offset: 0x0022B8F4
	// (set) Token: 0x06010ADE RID: 68318 RVA: 0x0022D6FC File Offset: 0x0022B8FC
	[JsonProperty("location")]
	public string LocationId { get; set; }

	// Token: 0x17002C46 RID: 11334
	// (get) Token: 0x06010ADF RID: 68319 RVA: 0x0022D705 File Offset: 0x0022B905
	// (set) Token: 0x06010AE0 RID: 68320 RVA: 0x0022D70D File Offset: 0x0022B90D
	[JsonProperty("min_level")]
	public int Level { get; set; }

	// Token: 0x17002C47 RID: 11335
	// (get) Token: 0x06010AE1 RID: 68321 RVA: 0x0022D716 File Offset: 0x0022B916
	// (set) Token: 0x06010AE2 RID: 68322 RVA: 0x0022D71E File Offset: 0x0022B91E
	[JsonProperty("restartable")]
	public bool Restartable { get; set; }

	// Token: 0x17002C48 RID: 11336
	// (get) Token: 0x06010AE3 RID: 68323 RVA: 0x0022D727 File Offset: 0x0022B927
	// (set) Token: 0x06010AE4 RID: 68324 RVA: 0x0022D72F File Offset: 0x0022B92F
	[JsonProperty("traderId")]
	public string TraderId { get; set; }

	// Token: 0x17002C49 RID: 11337
	// (get) Token: 0x06010AE5 RID: 68325 RVA: 0x0022D738 File Offset: 0x0022B938
	// (set) Token: 0x06010AE6 RID: 68326 RVA: 0x0022D740 File Offset: 0x0022B940
	[JsonProperty("image")]
	public string Image { get; set; }

	// Token: 0x17002C4A RID: 11338
	// (get) Token: 0x06010AE7 RID: 68327 RVA: 0x0022D749 File Offset: 0x0022B949
	// (set) Token: 0x06010AE8 RID: 68328 RVA: 0x0022D751 File Offset: 0x0022B951
	[JsonProperty("type")]
	public RawQuestClass.EQuestType QuestType { get; set; }

	// Token: 0x17002C4B RID: 11339
	// (get) Token: 0x06010AE9 RID: 68329 RVA: 0x0022D75A File Offset: 0x0022B95A
	// (set) Token: 0x06010AEA RID: 68330 RVA: 0x0022D762 File Offset: 0x0022B962
	[JsonProperty("templateId")]
	public string TemplateId { get; set; }

	// Token: 0x17002C4C RID: 11340
	// (get) Token: 0x06010AEB RID: 68331 RVA: 0x0022D76B File Offset: 0x0022B96B
	// (set) Token: 0x06010AEC RID: 68332 RVA: 0x0022D773 File Offset: 0x0022B973
	[JsonProperty("status")]
	public EQuestStatus AppearStatus { get; set; }

	// Token: 0x17002C4D RID: 11341
	// (get) Token: 0x06010AED RID: 68333 RVA: 0x0022D77C File Offset: 0x0022B97C
	// (set) Token: 0x06010AEE RID: 68334 RVA: 0x0022D784 File Offset: 0x0022B984
	[JsonProperty("KeyQuest")]
	public bool KeyQuest { get; set; }

	// Token: 0x17002C4E RID: 11342
	// (get) Token: 0x06010AEF RID: 68335 RVA: 0x0022D78D File Offset: 0x0022B98D
	// (set) Token: 0x06010AF0 RID: 68336 RVA: 0x0022D795 File Offset: 0x0022B995
	[JsonProperty("rewards")]
	public Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Rewards { get; set; }

	// Token: 0x17002C4F RID: 11343
	// (get) Token: 0x06010AF1 RID: 68337 RVA: 0x0022D79E File Offset: 0x0022B99E
	// (set) Token: 0x06010AF2 RID: 68338 RVA: 0x0022D7A6 File Offset: 0x0022B9A6
	[JsonProperty("conditions")]
	public ConditionsDict Conditions { get; set; }

	// Token: 0x17002C50 RID: 11344
	// (get) Token: 0x06010AF3 RID: 68339 RVA: 0x0022D7AF File Offset: 0x0022B9AF
	// (set) Token: 0x06010AF4 RID: 68340 RVA: 0x0022D7B7 File Offset: 0x0022B9B7
	[JsonProperty("canShowNotificationsInGame")]
	public bool CanShowNotificationsInGame { get; set; }

	// Token: 0x17002C51 RID: 11345
	// (get) Token: 0x06010AF5 RID: 68341 RVA: 0x0022D7C0 File Offset: 0x0022B9C0
	// (set) Token: 0x06010AF6 RID: 68342 RVA: 0x0022D7C8 File Offset: 0x0022B9C8
	[JsonProperty("instantComplete")]
	public bool InstantComplete { get; set; }

	// Token: 0x17002C52 RID: 11346
	// (get) Token: 0x06010AF7 RID: 68343 RVA: 0x0022D7D1 File Offset: 0x0022B9D1
	// (set) Token: 0x06010AF8 RID: 68344 RVA: 0x0022D7D9 File Offset: 0x0022B9D9
	[JsonProperty("side")]
	public EPlayerGroup PlayerGroup { get; set; }

	// Token: 0x17002C53 RID: 11347
	// (get) Token: 0x06010AF9 RID: 68345 RVA: 0x0022D7E2 File Offset: 0x0022B9E2
	// (set) Token: 0x06010AFA RID: 68346 RVA: 0x0022D7EA File Offset: 0x0022B9EA
	[JsonProperty("secretQuest")]
	public bool ServerOnly { get; set; }

	// Token: 0x17002C54 RID: 11348
	// (get) Token: 0x06010AFB RID: 68347 RVA: 0x0022D7F3 File Offset: 0x0022B9F3
	[JsonIgnore]
	public string Name
	{
		get
		{
			return this.NameLocaleKey.Localized(null);
		}
	}

	// Token: 0x17002C55 RID: 11349
	// (get) Token: 0x06010AFC RID: 68348 RVA: 0x0022D801 File Offset: 0x0022BA01
	[JsonIgnore]
	public virtual string NameLocaleKey
	{
		get
		{
			if (!string.IsNullOrEmpty(this.String_5))
			{
				return this.String_5;
			}
			return this.Id + " name";
		}
	}

	// Token: 0x17002C56 RID: 11350
	// (get) Token: 0x06010AFD RID: 68349 RVA: 0x0022D827 File Offset: 0x0022BA27
	[JsonIgnore]
	public string Description
	{
		get
		{
			return this.String_7.Localized(null);
		}
	}

	// Token: 0x17002C57 RID: 11351
	// (get) Token: 0x06010AFE RID: 68350 RVA: 0x0022D835 File Offset: 0x0022BA35
	[JsonIgnore]
	public string DescriptionKey
	{
		get
		{
			return this.String_7;
		}
	}

	// Token: 0x17002C58 RID: 11352
	// (get) Token: 0x06010AFF RID: 68351 RVA: 0x0022D83D File Offset: 0x0022BA3D
	[JsonIgnore]
	public string ChangeQuestText
	{
		get
		{
			return this.String_6.Localized(null);
		}
	}

	// Token: 0x17002C59 RID: 11353
	// (get) Token: 0x06010B00 RID: 68352 RVA: 0x0022D84B File Offset: 0x0022BA4B
	[JsonIgnore]
	public string SuccessMessageText
	{
		get
		{
			return this.QuestSuccessMessageKey.Localized(null);
		}
	}

	// Token: 0x17002C5A RID: 11354
	// (get) Token: 0x06010B01 RID: 68353 RVA: 0x0022D859 File Offset: 0x0022BA59
	// (set) Token: 0x06010B02 RID: 68354 RVA: 0x0022D861 File Offset: 0x0022BA61
	[JsonIgnore]
	public Sprite Sprite { get; set; }

	// Token: 0x06010B03 RID: 68355 RVA: 0x0022D86A File Offset: 0x0022BA6A
	public ETaskPlayerSide GetPlayerSide()
	{
		if (this.PlayerGroup != EPlayerGroup.Scav)
		{
			return ETaskPlayerSide.Pmc;
		}
		return ETaskPlayerSide.Savage;
	}

	// Token: 0x06010B04 RID: 68356 RVA: 0x0022D878 File Offset: 0x0022BA78
	public virtual QuestClass CreateNewQuest(QuestDataClass statusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters, bool fromServer)
	{
		return new QuestClass(this, statusData, conditionCounters, fromServer);
	}

	// Token: 0x06010B05 RID: 68357 RVA: 0x00638858 File Offset: 0x00636A58
	public Task LoadIconSprite(GInterface221 session)
	{
		RawQuestClass.Struct1289 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.RawQuestClass = this;
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RawQuestClass.Struct1289>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400CCCA RID: 52426
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CCCB RID: 52427
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x0400CCCC RID: 52428
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CCCD RID: 52429
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CCCE RID: 52430
	[CompilerGenerated]
	[NonSerialized]
	public string String_2;

	// Token: 0x0400CCCF RID: 52431
	[CompilerGenerated]
	[NonSerialized]
	public string String_3;

	// Token: 0x0400CCD0 RID: 52432
	[CompilerGenerated]
	[NonSerialized]
	public RawQuestClass.EQuestType EquestType_0;

	// Token: 0x0400CCD1 RID: 52433
	[CompilerGenerated]
	[NonSerialized]
	public string String_4;

	// Token: 0x0400CCD2 RID: 52434
	[CompilerGenerated]
	[NonSerialized]
	public EQuestStatus EquestStatus_0;

	// Token: 0x0400CCD3 RID: 52435
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CCD4 RID: 52436
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Dictionary_0;

	// Token: 0x0400CCD5 RID: 52437
	[CompilerGenerated]
	[NonSerialized]
	public ConditionsDict ConditionsDict_0;

	// Token: 0x0400CCD6 RID: 52438
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400CCD7 RID: 52439
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400CCD8 RID: 52440
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerGroup EplayerGroup_0;

	// Token: 0x0400CCD9 RID: 52441
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400CCDA RID: 52442
	[JsonProperty("dialogueId")]
	public MongoID? DialogId;

	// Token: 0x0400CCDB RID: 52443
	[CompilerGenerated]
	[NonSerialized]
	public Sprite Sprite_0;

	// Token: 0x0400CCDC RID: 52444
	[JsonProperty("name")]
	public string String_5;

	// Token: 0x0400CCDD RID: 52445
	[JsonProperty("successMessageText")]
	public string QuestSuccessMessageKey;

	// Token: 0x0400CCDE RID: 52446
	[JsonProperty("changeQuestMessageText")]
	public string String_6;

	// Token: 0x0400CCDF RID: 52447
	[JsonProperty("description")]
	public string String_7;

	// Token: 0x0400CCE0 RID: 52448
	[JsonProperty("acceptPlayerMessage")]
	public string AcceptPlayerMessageKey;

	// Token: 0x0400CCE1 RID: 52449
	[JsonProperty("declinePlayerMessage")]
	public string DeclinePlayerMessageKey;

	// Token: 0x0400CCE2 RID: 52450
	[JsonProperty("completePlayerMessage")]
	public string CompletePlayerMessageKey;

	// Token: 0x0400CCE3 RID: 52451
	[JsonProperty("acceptanceAndFinishingSource")]
	public EProfileType acceptanceAndFinishingSource;

	// Token: 0x0400CCE4 RID: 52452
	[JsonProperty("progressSource")]
	public EProfileType progressSource;

	// Token: 0x0400CCE5 RID: 52453
	[JsonProperty("rankingModes")]
	public string[] rankingModes;

	// Token: 0x0400CCE6 RID: 52454
	[JsonProperty("gameModes")]
	public string[] gameModes;

	// Token: 0x0400CCE7 RID: 52455
	[JsonProperty("arenaLocations")]
	public string[] arenaLocationIds;

	// Token: 0x020038D0 RID: 14544
	public enum EQuestType
	{
		// Token: 0x0401255C RID: 75100
		[GAttribute24("PickUp")]
		PickUp,
		// Token: 0x0401255D RID: 75101
		[GAttribute24("Elimination")]
		Elimination,
		// Token: 0x0401255E RID: 75102
		[GAttribute24("Discover")]
		Discover,
		// Token: 0x0401255F RID: 75103
		[GAttribute24("Completion")]
		Completion,
		// Token: 0x04012560 RID: 75104
		[GAttribute24("Exploration")]
		Exploration,
		// Token: 0x04012561 RID: 75105
		[GAttribute24("Levelling")]
		Levelling,
		// Token: 0x04012562 RID: 75106
		[GAttribute24("Experience")]
		Experience,
		// Token: 0x04012563 RID: 75107
		[GAttribute24("Standing")]
		Standing,
		// Token: 0x04012564 RID: 75108
		[GAttribute24("Loyalty")]
		Loyalty,
		// Token: 0x04012565 RID: 75109
		[GAttribute24("Merchant")]
		Merchant,
		// Token: 0x04012566 RID: 75110
		[GAttribute24("Skill")]
		Skill,
		// Token: 0x04012567 RID: 75111
		[GAttribute24("Multi")]
		Multi,
		// Token: 0x04012568 RID: 75112
		[GAttribute24("WeaponAssembly")]
		WeaponAssembly,
		// Token: 0x04012569 RID: 75113
		[GAttribute24("ArenaWinMatch")]
		ArenaWinMatch,
		// Token: 0x0401256A RID: 75114
		[GAttribute24("ArenaWinRound")]
		ArenaWinRound
	}

	// Token: 0x020038D1 RID: 14545
	public enum EStatQuestType
	{
		// Token: 0x0401256C RID: 75116
		BringItemToTrader,
		// Token: 0x0401256D RID: 75117
		Eliminate,
		// Token: 0x0401256E RID: 75118
		SurviveOnLocation
	}
}
