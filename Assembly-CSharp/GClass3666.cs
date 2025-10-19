using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using Newtonsoft.Json;

// Token: 0x02001C62 RID: 7266
[JsonObject(MemberSerialization.OptIn)]
public class GClass3666
{
	// Token: 0x0600DC21 RID: 56353 RVA: 0x002099F0 File Offset: 0x00207BF0
	public GClass3666(MongoID id, EDialogSide dialogSide, GClass3666.EDialogLineIconType iconType = GClass3666.EDialogLineIconType.QuestionMark, GClass3653 trigger = null, IReadOnlyList<GClass3629> actions = null, GClass4067 animationData = null)
	{
		this.Id = id;
		this.DialogSide = dialogSide;
		this.IconType = iconType;
		this.AnimationData = animationData;
		this.Actions = actions;
		this.Trigger = trigger;
	}

	// Token: 0x0600DC22 RID: 56354 RVA: 0x00583788 File Offset: 0x00581988
	public GClass3666(GClass3615 data, GClass3653 trigger, IReadOnlyList<GClass3629> actions)
	{
		this.Id = data.ID;
		this.IconType = (data.IconType ?? GClass3666.EDialogLineIconType.DialogBubble);
		this.AnimationData = data.Playback.ToCombinedAnimationData();
		this.Actions = actions;
		this.Trigger = trigger;
		GClass3615.EBackendDialogNodeType type = data.Type;
		if (type == GClass3615.EBackendDialogNodeType.Npc)
		{
			this.DialogSide = EDialogSide.Npc;
			return;
		}
		if (type != GClass3615.EBackendDialogNodeType.Player)
		{
			throw new Exception(string.Format("Invalid owner \"{0}\"", data.Type));
		}
		this.DialogSide = EDialogSide.Player;
	}

	// Token: 0x0600DC23 RID: 56355 RVA: 0x00209A25 File Offset: 0x00207C25
	[JsonConstructor]
	public GClass3666()
	{
	}

	// Token: 0x17002633 RID: 9779
	// (get) Token: 0x0600DC24 RID: 56356 RVA: 0x00209A2D File Offset: 0x00207C2D
	public string DescriptionLocalized
	{
		get
		{
			return this.method_0();
		}
	}

	// Token: 0x0600DC25 RID: 56357 RVA: 0x00583820 File Offset: 0x00581A20
	public string method_0()
	{
		GClass4067 animationData = this.AnimationData;
		if (((animationData != null) ? animationData.subtitleKeysWithParams : null) == null)
		{
			return "ERROR";
		}
		return string.Join(" ", this.AnimationData.subtitleKeysWithParams.Select(new Func<GClass4073, string>(GClass3666.Class2632.class2632_0.method_0)).Where(new Func<string, bool>(GClass3666.Class2632.class2632_0.method_1)));
	}

	// Token: 0x0400A7C1 RID: 42945
	[JsonProperty("Id")]
	public readonly MongoID Id;

	// Token: 0x0400A7C2 RID: 42946
	[JsonProperty("DialogSide")]
	public readonly EDialogSide DialogSide;

	// Token: 0x0400A7C3 RID: 42947
	[JsonProperty("AnimationData")]
	public GClass4067 AnimationData;

	// Token: 0x0400A7C4 RID: 42948
	[JsonProperty("Actions")]
	public readonly IReadOnlyList<GClass3629> Actions;

	// Token: 0x0400A7C5 RID: 42949
	[JsonProperty("Trigger")]
	public readonly GClass3653 Trigger;

	// Token: 0x0400A7C6 RID: 42950
	[JsonProperty("IconType")]
	public readonly GClass3666.EDialogLineIconType IconType;

	// Token: 0x02003308 RID: 13064
	[JsonConverter(typeof(GClass1866<GClass3666.ESaveStateType>))]
	public enum ESaveStateType
	{
		// Token: 0x0401112A RID: 69930
		[GAttribute24("Dialogue")]
		Dialog,
		// Token: 0x0401112B RID: 69931
		[GAttribute24("Session")]
		Session,
		// Token: 0x0401112C RID: 69932
		[GAttribute24("Profile")]
		Profile
	}

	// Token: 0x02003309 RID: 13065
	[JsonConverter(typeof(GClass1866<GClass3666.EDialogLineIconType>))]
	public enum EDialogLineIconType
	{
		// Token: 0x0401112E RID: 69934
		[GAttribute24("QuestionMark")]
		QuestionMark,
		// Token: 0x0401112F RID: 69935
		[GAttribute24("QuestIcon")]
		QuestIcon,
		// Token: 0x04011130 RID: 69936
		[GAttribute24("Suitcase")]
		Suitcase,
		// Token: 0x04011131 RID: 69937
		[GAttribute24("IndexFinger")]
		IndexFinger,
		// Token: 0x04011132 RID: 69938
		[GAttribute24("CheckMark")]
		CheckMark,
		// Token: 0x04011133 RID: 69939
		[GAttribute24("OpenPalm")]
		OpenPalm,
		// Token: 0x04011134 RID: 69940
		[GAttribute24("BackArrow")]
		BackArrow,
		// Token: 0x04011135 RID: 69941
		[GAttribute24("QuitIcon")]
		QuitIcon,
		// Token: 0x04011136 RID: 69942
		[GAttribute24("DialogBubble")]
		DialogBubble,
		// Token: 0x04011137 RID: 69943
		[GAttribute24("ShoppingCart")]
		ShoppingCart,
		// Token: 0x04011138 RID: 69944
		[GAttribute24("ItemsTaxiService")]
		BtrItemsDeliveryService,
		// Token: 0x04011139 RID: 69945
		[GAttribute24("PlayerTaxiService")]
		PlayerTaxiService,
		// Token: 0x0401113A RID: 69946
		[GAttribute24("BtrBotCoverIcon")]
		BtrBotCoverIcon,
		// Token: 0x0401113B RID: 69947
		[GAttribute24("ZryachiyAidIcon")]
		ZryachiyAidIcon,
		// Token: 0x0401113C RID: 69948
		[GAttribute24("ExUsecLoyaltyIcon")]
		ExUsecLoyaltyIcon,
		// Token: 0x0401113D RID: 69949
		[GAttribute24("CultistsAidIcon")]
		CultistsAidIcon
	}

	// Token: 0x0200330A RID: 13066
	[CompilerGenerated]
	[Serializable]
	public class Class2632
	{
		// Token: 0x060146E4 RID: 83684 RVA: 0x00255FFB File Offset: 0x002541FB
		public string method_0(GClass4073 s)
		{
			string text = s.Key.Localized(null);
			if (text == null)
			{
				return null;
			}
			return text.Trim();
		}

		// Token: 0x060146E5 RID: 83685 RVA: 0x00256014 File Offset: 0x00254214
		public bool method_1(string s)
		{
			return !string.IsNullOrWhiteSpace(s);
		}

		// Token: 0x0401113E RID: 69950
		public static readonly GClass3666.Class2632 class2632_0 = new GClass3666.Class2632();

		// Token: 0x0401113F RID: 69951
		public static Func<GClass4073, string> func_0;

		// Token: 0x04011140 RID: 69952
		public static Func<string, bool> func_1;
	}
}
