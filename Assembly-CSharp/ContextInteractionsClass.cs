using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.UI;
using TMPro;
using UnityEngine;

// Token: 0x02001FDE RID: 8158
public class ContextInteractionsClass : ItemInfoInteractionsAbstractClass<ERaidPlayerButton>
{
	// Token: 0x170029F1 RID: 10737
	// (get) Token: 0x0600FB9B RID: 64411 RVA: 0x0022207F File Offset: 0x0022027F
	public bool Boolean_0
	{
		get
		{
			return this.IMatchmakerPlayersController.IsLookingForGroup;
		}
	}

	// Token: 0x170029F2 RID: 10738
	// (get) Token: 0x0600FB9C RID: 64412 RVA: 0x0022208C File Offset: 0x0022028C
	public bool Boolean_1
	{
		get
		{
			return this.IMatchmakerPlayersController.LookingForGroupBlocked || !this.Bool_0;
		}
	}

	// Token: 0x170029F3 RID: 10739
	// (get) Token: 0x0600FB9D RID: 64413 RVA: 0x002220A6 File Offset: 0x002202A6
	public override bool HasIcons
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600FB9E RID: 64414 RVA: 0x002220A9 File Offset: 0x002202A9
	public ContextInteractionsClass(string accountId, GroupPlayerDataClass selectedPlayer, IMatchmakerPlayersController matchmakerPlayersController, bool inLobby, bool canShowProfile, Action<ERaidPlayerButton, Action> onButtonSelected) : base(null)
	{
		this.String_0 = accountId;
		this.GroupPlayerDataClass = selectedPlayer;
		this.Action_4 = onButtonSelected;
		this.IMatchmakerPlayersController = matchmakerPlayersController;
		this.Bool_0 = inLobby;
		this.Bool_1 = canShowProfile;
	}

	// Token: 0x0600FB9F RID: 64415 RVA: 0x005FCD08 File Offset: 0x005FAF08
	public override void ExecuteInteractionInternal(ERaidPlayerButton interaction)
	{
		switch (interaction)
		{
		case ERaidPlayerButton.LeaveGroup:
			this.method_7();
			return;
		case ERaidPlayerButton.TransferLeadership:
			this.method_8();
			return;
		case ERaidPlayerButton.RemovePlayer:
			this.method_9();
			return;
		case ERaidPlayerButton.DisbandGroup:
			this.method_10();
			return;
		case ERaidPlayerButton.InviteInGroup:
			this.method_11();
			return;
		case ERaidPlayerButton.CancelInvite:
			this.method_12();
			return;
		case ERaidPlayerButton.StartLookingForGroup:
			this.method_13();
			return;
		case ERaidPlayerButton.CancelLookingForGroup:
			this.method_14();
			return;
		case ERaidPlayerButton.CreateGroup:
			this.method_15();
			return;
		case ERaidPlayerButton.ReportNickname:
			this.method_16();
			return;
		case ERaidPlayerButton.WatchProfile:
			this.method_17();
			return;
		default:
			throw new InvalidEnumArgumentException(interaction.ToString());
		}
	}

	// Token: 0x0600FBA0 RID: 64416 RVA: 0x002220DF File Offset: 0x002202DF
	public bool method_6(string profileAid)
	{
		return this.IMatchmakerPlayersController.IsInvitedByMe(profileAid);
	}

	// Token: 0x0600FBA1 RID: 64417 RVA: 0x002220ED File Offset: 0x002202ED
	public void method_7()
	{
		Action<ERaidPlayerButton, Action> action_ = this.Action_4;
		if (action_ == null)
		{
			return;
		}
		action_(ERaidPlayerButton.LeaveGroup, new Action(this.method_19));
	}

	// Token: 0x0600FBA2 RID: 64418 RVA: 0x0022210C File Offset: 0x0022030C
	public void method_8()
	{
		Action<ERaidPlayerButton, Action> action_ = this.Action_4;
		if (action_ == null)
		{
			return;
		}
		action_(ERaidPlayerButton.TransferLeadership, new Action(this.method_20));
	}

	// Token: 0x0600FBA3 RID: 64419 RVA: 0x0022212B File Offset: 0x0022032B
	public void method_9()
	{
		Action<ERaidPlayerButton, Action> action_ = this.Action_4;
		if (action_ == null)
		{
			return;
		}
		action_(ERaidPlayerButton.RemovePlayer, new Action(this.method_21));
	}

	// Token: 0x0600FBA4 RID: 64420 RVA: 0x0022214A File Offset: 0x0022034A
	public void method_10()
	{
		Action<ERaidPlayerButton, Action> action_ = this.Action_4;
		if (action_ == null)
		{
			return;
		}
		action_(ERaidPlayerButton.DisbandGroup, new Action(this.method_22));
	}

	// Token: 0x0600FBA5 RID: 64421 RVA: 0x00222169 File Offset: 0x00220369
	public void method_11()
	{
		this.IMatchmakerPlayersController.SendInvite(this.GroupPlayerDataClass.AccountId, this.Bool_0, new Action(this.method_24));
	}

	// Token: 0x0600FBA6 RID: 64422 RVA: 0x00222193 File Offset: 0x00220393
	public void method_12()
	{
		this.IMatchmakerPlayersController.CancelInvite(this.GroupPlayerDataClass.AccountId, new Action(this.method_25));
	}

	// Token: 0x0600FBA7 RID: 64423 RVA: 0x002221B7 File Offset: 0x002203B7
	public void method_13()
	{
		this.IMatchmakerPlayersController.StartLookingForGroup().HandleExceptions();
	}

	// Token: 0x0600FBA8 RID: 64424 RVA: 0x002221C9 File Offset: 0x002203C9
	public void method_14()
	{
		this.IMatchmakerPlayersController.StopLookingForGroup().HandleExceptions();
	}

	// Token: 0x0600FBA9 RID: 64425 RVA: 0x002221DB File Offset: 0x002203DB
	public void method_15()
	{
		this.IMatchmakerPlayersController.CreateGroupForSoloPlayer();
	}

	// Token: 0x0600FBAA RID: 64426 RVA: 0x005FCDA8 File Offset: 0x005FAFA8
	public void method_16()
	{
		ItemUiContext.Instance.ShowMessageWindow(string.Format("Are you sure you want to report {0}?".Localized(null), this.GroupPlayerDataClass.Info.Nickname), new Action(this.method_26), new Action(ContextInteractionsClass.Class3276.class3276_0.method_2), null, 0f, false, TextAlignmentOptions.Center);
	}

	// Token: 0x0600FBAB RID: 64427 RVA: 0x002221E8 File Offset: 0x002203E8
	public void method_17()
	{
		this.IMatchmakerPlayersController.OpenPlayerProfile(this.GroupPlayerDataClass.AccountId);
	}

	// Token: 0x0600FBAC RID: 64428 RVA: 0x00222200 File Offset: 0x00220400
	public bool method_18(string aId, EReportType reportType)
	{
		return this.IMatchmakerPlayersController.CanReportPlayer(aId, reportType);
	}

	// Token: 0x0600FBAD RID: 64429 RVA: 0x005FCE18 File Offset: 0x005FB018
	public override bool IsActive(ERaidPlayerButton button)
	{
		bool isOwner = this.IMatchmakerPlayersController.IsOwner;
		bool flag = this.IMatchmakerPlayersController.IsInGroup(this.String_0);
		bool flag2 = this.IMatchmakerPlayersController.IsInGroup(this.GroupPlayerDataClass.AccountId);
		bool flag3 = this.IMatchmakerPlayersController.GroupPlayers.Count == 1;
		bool flag4 = this.IMatchmakerPlayersController.GetMatchingType(this.String_0) == EMatchingType.Single;
		bool isLocalGame = this.IMatchmakerPlayersController.IsLocalGame;
		bool flag5 = this.GroupPlayerDataClass.AccountId == this.String_0;
		switch (button)
		{
		case ERaidPlayerButton.LeaveGroup:
			return flag && flag5 && !flag3;
		case ERaidPlayerButton.TransferLeadership:
			return isOwner && flag && flag2 && !flag5;
		case ERaidPlayerButton.RemovePlayer:
			return isOwner && flag && flag2 && !flag5;
		case ERaidPlayerButton.DisbandGroup:
			return isOwner && flag && flag5;
		case ERaidPlayerButton.InviteInGroup:
			return !flag2 && !flag5 && !this.method_6(this.GroupPlayerDataClass.AccountId);
		case ERaidPlayerButton.CancelInvite:
			return isOwner && flag && this.method_6(this.GroupPlayerDataClass.AccountId);
		case ERaidPlayerButton.StartLookingForGroup:
			return !this.Boolean_1 && !this.Boolean_0 && flag5 && flag4;
		case ERaidPlayerButton.CancelLookingForGroup:
			return !this.Boolean_1 && this.Boolean_0 && flag5 && flag4;
		case ERaidPlayerButton.CreateGroup:
			return !isLocalGame && flag5 && flag4 && this.Bool_0;
		case ERaidPlayerButton.ReportNickname:
			return !flag5 && !flag2 && this.method_18(this.GroupPlayerDataClass.AccountId, EReportType.OffensiveNickname);
		case ERaidPlayerButton.WatchProfile:
			return this.Bool_1;
		default:
			throw new ArgumentOutOfRangeException("button", button, null);
		}
	}

	// Token: 0x0600FBAE RID: 64430 RVA: 0x005FCFC4 File Offset: 0x005FB1C4
	public override IResult IsInteractive(ERaidPlayerButton button)
	{
		if (button != ERaidPlayerButton.InviteInGroup)
		{
			if (button - ERaidPlayerButton.StartLookingForGroup > 1)
			{
				return SuccessfulResult.New;
			}
			if (this.Boolean_1)
			{
				return new FailedResult(string.Empty, 0);
			}
			return SuccessfulResult.New;
		}
		else
		{
			if (!this.IMatchmakerPlayersController.GroupIsFull)
			{
				return SuccessfulResult.New;
			}
			return new FailedResult("Notifications/Matchmaker/GroupIsFull".Localized(null), 0);
		}
	}

	// Token: 0x0600FBAF RID: 64431 RVA: 0x0022220F File Offset: 0x0022040F
	[CompilerGenerated]
	public void method_19()
	{
		this.IMatchmakerPlayersController.LeaveGroup().HandleExceptions();
	}

	// Token: 0x0600FBB0 RID: 64432 RVA: 0x00222221 File Offset: 0x00220421
	[CompilerGenerated]
	public void method_20()
	{
		this.IMatchmakerPlayersController.TransferLeadership(this.GroupPlayerDataClass.AccountId, new Action(ContextInteractionsClass.Class3276.class3276_0.method_0));
	}

	// Token: 0x0600FBB1 RID: 64433 RVA: 0x00222258 File Offset: 0x00220458
	[CompilerGenerated]
	public void method_21()
	{
		this.IMatchmakerPlayersController.RemovePlayerFromGroup(this.GroupPlayerDataClass.AccountId, new Action(ContextInteractionsClass.Class3276.class3276_0.method_1));
	}

	// Token: 0x0600FBB2 RID: 64434 RVA: 0x0022228F File Offset: 0x0022048F
	[CompilerGenerated]
	public void method_22()
	{
		this.IMatchmakerPlayersController.DisbandGroup(new Action(this.method_23));
	}

	// Token: 0x0600FBB3 RID: 64435 RVA: 0x002222A8 File Offset: 0x002204A8
	[CompilerGenerated]
	public void method_23()
	{
		Debug.LogFormat("Group with id {0} disbanded successfully", new object[]
		{
			this.IMatchmakerPlayersController.GroupId
		});
	}

	// Token: 0x0600FBB4 RID: 64436 RVA: 0x005FD024 File Offset: 0x005FB224
	[CompilerGenerated]
	public void method_24()
	{
		NotificationManagerClass.DisplayMessageNotification(string.Format("Player {0} was invited to your group".Localized(null), this.GroupPlayerDataClass.Info.Nickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x0600FBB5 RID: 64437 RVA: 0x005FD064 File Offset: 0x005FB264
	[CompilerGenerated]
	public void method_25()
	{
		NotificationManagerClass.DisplayMessageNotification(string.Format("Invite to the player {0} has been cancelled".Localized(null), this.GroupPlayerDataClass.Info.Nickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x0600FBB6 RID: 64438 RVA: 0x002222C8 File Offset: 0x002204C8
	[CompilerGenerated]
	public void method_26()
	{
		this.IMatchmakerPlayersController.ReportNickname(this.GroupPlayerDataClass.Id);
	}

	// Token: 0x0400C19C RID: 49564
	[NonSerialized]
	public string String_0;

	// Token: 0x0400C19D RID: 49565
	[NonSerialized]
	public GroupPlayerDataClass GroupPlayerDataClass;

	// Token: 0x0400C19E RID: 49566
	[NonSerialized]
	public Action<ERaidPlayerButton, Action> Action_4;

	// Token: 0x0400C19F RID: 49567
	[NonSerialized]
	public IMatchmakerPlayersController IMatchmakerPlayersController;

	// Token: 0x0400C1A0 RID: 49568
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400C1A1 RID: 49569
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02003709 RID: 14089
	[CompilerGenerated]
	[Serializable]
	public class Class3276
	{
		// Token: 0x06015396 RID: 86934 RVA: 0x0070E8C4 File Offset: 0x0070CAC4
		public void method_0()
		{
			NotificationManagerClass.DisplayMessageNotification("You are no longer a leader of the group".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
		}

		// Token: 0x06015397 RID: 86935 RVA: 0x0025E97E File Offset: 0x0025CB7E
		public void method_1()
		{
			Debug.Log("Player removed successfully");
		}

		// Token: 0x06015398 RID: 86936 RVA: 0x0025E98A File Offset: 0x0025CB8A
		public void method_2()
		{
		}

		// Token: 0x04011F3B RID: 73531
		public static readonly ContextInteractionsClass.Class3276 class3276_0 = new ContextInteractionsClass.Class3276();

		// Token: 0x04011F3C RID: 73532
		public static Action action_0;

		// Token: 0x04011F3D RID: 73533
		public static Action action_1;

		// Token: 0x04011F3E RID: 73534
		public static Action action_2;
	}
}
