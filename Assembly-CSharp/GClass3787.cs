using System;
using System.Collections.Generic;
using System.ComponentModel;
using Comfort.Common;
using EFT.Communications;
using EFT.UI.Ragfair;
using JetBrains.Annotations;

// Token: 0x02002081 RID: 8321
public class GClass3787 : ItemInfoInteractionsAbstractClass<GClass3787.EOfferIdContextInteraction>
{
	// Token: 0x17002AE9 RID: 10985
	// (get) Token: 0x0601039E RID: 66462 RVA: 0x0022878C File Offset: 0x0022698C
	public override bool HasIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17002AEA RID: 10986
	// (get) Token: 0x0601039F RID: 66463 RVA: 0x0022878F File Offset: 0x0022698F
	public override Dictionary<GClass3787.EOfferIdContextInteraction, string> CustomNames
	{
		get
		{
			return GClass3787.Dictionary_1;
		}
	}

	// Token: 0x060103A0 RID: 66464 RVA: 0x00228796 File Offset: 0x00226996
	public GClass3787(Action closeAction, Offer offer = null, RagFairClass ragfair = null, Action pasteAction = null) : base(null)
	{
		this.Offer_0 = offer;
		this.RagFairClass = ragfair;
		this.Action_4 = closeAction;
		this.Action_5 = pasteAction;
	}

	// Token: 0x060103A1 RID: 66465 RVA: 0x002287BC File Offset: 0x002269BC
	public override void ExecuteInteractionInternal(GClass3787.EOfferIdContextInteraction interaction)
	{
		switch (interaction)
		{
		case GClass3787.EOfferIdContextInteraction.CopyId:
			this.method_6();
			return;
		case GClass3787.EOfferIdContextInteraction.PasteId:
			this.method_7();
			return;
		case GClass3787.EOfferIdContextInteraction.ReportOffer:
			this.method_8();
			return;
		default:
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
	}

	// Token: 0x060103A2 RID: 66466 RVA: 0x0061CCCC File Offset: 0x0061AECC
	public override bool IsActive(GClass3787.EOfferIdContextInteraction button)
	{
		switch (button)
		{
		case GClass3787.EOfferIdContextInteraction.CopyId:
			return this.Offer_0 != null;
		case GClass3787.EOfferIdContextInteraction.PasteId:
			return this.Action_5 != null;
		case GClass3787.EOfferIdContextInteraction.ReportOffer:
			return this.RagFairClass != null && this.Offer_0 != null && this.Offer_0.MemberType != EMemberCategory.Trader && !this.RagFairClass.OfferAlreadyReported(this.Offer_0.IntId);
		default:
			return false;
		}
	}

	// Token: 0x060103A3 RID: 66467 RVA: 0x002287F7 File Offset: 0x002269F7
	public override IResult IsInteractive(GClass3787.EOfferIdContextInteraction button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x060103A4 RID: 66468 RVA: 0x002287FE File Offset: 0x002269FE
	public void method_6()
	{
		("#" + this.Offer_0.IntId.ToString()).CopyToClipboard();
		this.Action_4();
	}

	// Token: 0x060103A5 RID: 66469 RVA: 0x0022882A File Offset: 0x00226A2A
	public void method_7()
	{
		Action action_ = this.Action_5;
		if (action_ != null)
		{
			action_();
		}
		this.Action_4();
	}

	// Token: 0x060103A6 RID: 66470 RVA: 0x00228848 File Offset: 0x00226A48
	public void method_8()
	{
		if (this.RagFairClass != null && this.Offer_0 != null)
		{
			this.RagFairClass.ReportOffer(this.Offer_0, new Callback(this.method_9));
			return;
		}
	}

	// Token: 0x060103A7 RID: 66471 RVA: 0x00228878 File Offset: 0x00226A78
	public void method_9(IResult result)
	{
		if (result.Failed)
		{
			NotificationManagerClass.DisplayWarningNotification(result.Error.Localized(null), ENotificationDurationType.Default);
		}
	}

	// Token: 0x0400C74C RID: 51020
	[NonSerialized]
	public static Dictionary<GClass3787.EOfferIdContextInteraction, string> Dictionary_1 = new Dictionary<GClass3787.EOfferIdContextInteraction, string>
	{
		{
			GClass3787.EOfferIdContextInteraction.ReportOffer,
			"Reports/Ragfair/ReportOffer"
		}
	};

	// Token: 0x0400C74D RID: 51021
	[NonSerialized]
	public Action Action_4;

	// Token: 0x0400C74E RID: 51022
	[CanBeNull]
	[NonSerialized]
	public Action Action_5;

	// Token: 0x0400C74F RID: 51023
	[CanBeNull]
	[NonSerialized]
	public RagFairClass RagFairClass;

	// Token: 0x0400C750 RID: 51024
	[CanBeNull]
	[NonSerialized]
	public Offer Offer_0;

	// Token: 0x020037E7 RID: 14311
	public enum EOfferIdContextInteraction
	{
		// Token: 0x04012227 RID: 74279
		CopyId,
		// Token: 0x04012228 RID: 74280
		PasteId,
		// Token: 0x04012229 RID: 74281
		ReportOffer
	}
}
