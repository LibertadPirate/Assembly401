using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020021A5 RID: 8613
public class GClass4061
{
	// Token: 0x06010B92 RID: 68498 RVA: 0x0022DE39 File Offset: 0x0022C039
	public GClass4061()
	{
	}

	// Token: 0x06010B93 RID: 68499 RVA: 0x0022DE41 File Offset: 0x0022C041
	public GClass4061(string id, string imageUrl, string assetPath, bool hidden)
	{
		this.Id = id;
		this.ImageUrl = imageUrl;
		this.AssetPath = assetPath;
		this.Hidden = hidden;
	}

	// Token: 0x17002C6F RID: 11375
	// (get) Token: 0x06010B94 RID: 68500 RVA: 0x0022DE66 File Offset: 0x0022C066
	// (set) Token: 0x06010B95 RID: 68501 RVA: 0x0022DE6E File Offset: 0x0022C06E
	[JsonProperty("index")]
	public int Index { get; set; }

	// Token: 0x17002C70 RID: 11376
	// (get) Token: 0x06010B96 RID: 68502 RVA: 0x0022DE77 File Offset: 0x0022C077
	// (set) Token: 0x06010B97 RID: 68503 RVA: 0x0022DE7F File Offset: 0x0022C07F
	[JsonProperty("id")]
	public string Id { get; set; }

	// Token: 0x17002C71 RID: 11377
	// (get) Token: 0x06010B98 RID: 68504 RVA: 0x0022DE88 File Offset: 0x0022C088
	// (set) Token: 0x06010B99 RID: 68505 RVA: 0x0022DE90 File Offset: 0x0022C090
	[JsonProperty("imageUrl")]
	public string ImageUrl { get; set; }

	// Token: 0x17002C72 RID: 11378
	// (get) Token: 0x06010B9A RID: 68506 RVA: 0x0022DE99 File Offset: 0x0022C099
	// (set) Token: 0x06010B9B RID: 68507 RVA: 0x0022DEA1 File Offset: 0x0022C0A1
	[JsonProperty("assetPath")]
	public string AssetPath { get; set; }

	// Token: 0x17002C73 RID: 11379
	// (get) Token: 0x06010B9C RID: 68508 RVA: 0x0022DEAA File Offset: 0x0022C0AA
	// (set) Token: 0x06010B9D RID: 68509 RVA: 0x0022DEB2 File Offset: 0x0022C0B2
	[JsonProperty("hidden")]
	public bool Hidden { get; set; }

	// Token: 0x17002C74 RID: 11380
	// (get) Token: 0x06010B9E RID: 68510 RVA: 0x0022DEBB File Offset: 0x0022C0BB
	// (set) Token: 0x06010B9F RID: 68511 RVA: 0x0022DEC3 File Offset: 0x0022C0C3
	[JsonProperty("showConditions")]
	public bool ShowConditions { get; set; }

	// Token: 0x17002C75 RID: 11381
	// (get) Token: 0x06010BA0 RID: 68512 RVA: 0x0022DECC File Offset: 0x0022C0CC
	// (set) Token: 0x06010BA1 RID: 68513 RVA: 0x0022DED4 File Offset: 0x0022C0D4
	[JsonProperty("progressBarEnabled")]
	public bool ShowProgressBar { get; set; }

	// Token: 0x17002C76 RID: 11382
	// (get) Token: 0x06010BA2 RID: 68514 RVA: 0x0022DEDD File Offset: 0x0022C0DD
	// (set) Token: 0x06010BA3 RID: 68515 RVA: 0x0022DEE5 File Offset: 0x0022C0E5
	[JsonProperty("rewards")]
	public IReadOnlyList<QuestRewardDataClass> Rewards { get; set; }

	// Token: 0x17002C77 RID: 11383
	// (get) Token: 0x06010BA4 RID: 68516 RVA: 0x0022DEEE File Offset: 0x0022C0EE
	// (set) Token: 0x06010BA5 RID: 68517 RVA: 0x0022DEF6 File Offset: 0x0022C0F6
	[JsonProperty("conditions")]
	public ConditionsDict Conditions { get; set; }

	// Token: 0x17002C78 RID: 11384
	// (get) Token: 0x06010BA6 RID: 68518 RVA: 0x0022DEFF File Offset: 0x0022C0FF
	// (set) Token: 0x06010BA7 RID: 68519 RVA: 0x0022DF07 File Offset: 0x0022C107
	[JsonProperty("showProgress")]
	public bool ShowProgress { get; set; }

	// Token: 0x17002C79 RID: 11385
	// (get) Token: 0x06010BA8 RID: 68520 RVA: 0x0022DF10 File Offset: 0x0022C110
	// (set) Token: 0x06010BA9 RID: 68521 RVA: 0x0022DF18 File Offset: 0x0022C118
	[JsonProperty("rarity")]
	public EAchievementRarity Rarity { get; set; }

	// Token: 0x17002C7A RID: 11386
	// (get) Token: 0x06010BAA RID: 68522 RVA: 0x0022DF21 File Offset: 0x0022C121
	// (set) Token: 0x06010BAB RID: 68523 RVA: 0x0022DF29 File Offset: 0x0022C129
	[JsonProperty("side")]
	public ETaskPlayerSide PlayerSide { get; set; }

	// Token: 0x17002C7B RID: 11387
	// (get) Token: 0x06010BAC RID: 68524 RVA: 0x0022DF32 File Offset: 0x0022C132
	[JsonIgnore]
	public string Title
	{
		get
		{
			return (this.Id + " name").Localized(null);
		}
	}

	// Token: 0x17002C7C RID: 11388
	// (get) Token: 0x06010BAD RID: 68525 RVA: 0x0022DF4A File Offset: 0x0022C14A
	[JsonIgnore]
	public string Description
	{
		get
		{
			return (this.Id + " description").Localized(null);
		}
	}

	// Token: 0x17002C7D RID: 11389
	// (get) Token: 0x06010BAE RID: 68526 RVA: 0x0022DF62 File Offset: 0x0022C162
	// (set) Token: 0x06010BAF RID: 68527 RVA: 0x0022DF6A File Offset: 0x0022C16A
	[JsonIgnore]
	public Sprite Sprite { get; set; }

	// Token: 0x06010BB0 RID: 68528 RVA: 0x0063A290 File Offset: 0x00638490
	public Task LoadIconSprite(GInterface221 session)
	{
		GClass4061.Struct1304 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass4061_0 = this;
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4061.Struct1304>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400CD16 RID: 52502
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CD17 RID: 52503
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CD18 RID: 52504
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x0400CD19 RID: 52505
	[CompilerGenerated]
	[NonSerialized]
	public string String_2;

	// Token: 0x0400CD1A RID: 52506
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CD1B RID: 52507
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CD1C RID: 52508
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400CD1D RID: 52509
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<QuestRewardDataClass> IreadOnlyList_0;

	// Token: 0x0400CD1E RID: 52510
	[CompilerGenerated]
	[NonSerialized]
	public ConditionsDict ConditionsDict_0;

	// Token: 0x0400CD1F RID: 52511
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400CD20 RID: 52512
	[CompilerGenerated]
	[NonSerialized]
	public EAchievementRarity EachievementRarity_0;

	// Token: 0x0400CD21 RID: 52513
	[CompilerGenerated]
	[NonSerialized]
	public ETaskPlayerSide EtaskPlayerSide_0;

	// Token: 0x0400CD22 RID: 52514
	[JsonIgnore]
	public float GlobalProgress;

	// Token: 0x0400CD23 RID: 52515
	[CompilerGenerated]
	[NonSerialized]
	public Sprite Sprite_0;
}
