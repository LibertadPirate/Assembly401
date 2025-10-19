using System;
using Comfort.Common;
using Diz.Binding;
using EFT;
using EFT.UI.Ragfair;

namespace ChatShared
{
	// Token: 0x02000A21 RID: 2593
	[Serializable]
	public class UpdatableChatMember : IUpdatable<UpdatableChatMember>
	{
		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x0600540D RID: 21517 RVA: 0x001B0361 File Offset: 0x001AE561
		public string Id
		{
			get
			{
				return this.Id_1;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x0600540E RID: 21518 RVA: 0x001B0369 File Offset: 0x001AE569
		public UpdatableChatMember.UpdatableChatMemberInfo Info
		{
			get
			{
				return this.Info_1;
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x0600540F RID: 21519 RVA: 0x001B0371 File Offset: 0x001AE571
		public bool HasNickname
		{
			get
			{
				return !string.IsNullOrEmpty(this.Info.Nickname);
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06005410 RID: 21520 RVA: 0x003DA220 File Offset: 0x003D8420
		public string LocalizedNickname
		{
			get
			{
				if (this.Info.Side != EChatMemberSide.Trader)
				{
					if (this.Info.MemberCategory != EMemberCategory.Trader)
					{
						return Singleton<SharedGameSettingsClass>.Instance.Game.Controller.GetCorrectedProfileNickname(this.Id, this.Info.Nickname);
					}
				}
				return this.Info.Nickname.Localized(null);
			}
		}

		// Token: 0x06005411 RID: 21521 RVA: 0x003DA284 File Offset: 0x003D8484
		public static UpdatableChatMember FindOrCreate(string id, Func<string, UpdatableChatMember> constructor)
		{
			UpdatableChatMember updatableChatMember;
			if (!SocialNetworkClass.AllMembers.TryGetValue(id, out updatableChatMember))
			{
				updatableChatMember = constructor(id);
				SocialNetworkClass.AllMembers[id] = updatableChatMember;
			}
			return updatableChatMember;
		}

		// Token: 0x06005412 RID: 21522 RVA: 0x003DA2B8 File Offset: 0x003D84B8
		public UpdatableChatMember(string id)
		{
			this.Id_1 = id;
			if (Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.ContainsKey(this.Id))
			{
				this.Info_1.MemberCategory = EMemberCategory.Trader;
				this.Info_1.Side = EChatMemberSide.Trader;
			}
		}

		// Token: 0x06005413 RID: 21523 RVA: 0x003DA328 File Offset: 0x003D8528
		public void UpdateFromAnotherItem(UpdatableChatMember other)
		{
			if (other.Info_1 == null)
			{
				return;
			}
			this.AccountId = other.AccountId;
			this.Info_1.Level = other.Info_1.Level;
			this.Info_1.PrestigeLevel = other.Info_1.PrestigeLevel;
			this.Info_1.Nickname = other.Info_1.Nickname;
			this.Info_1.Side = other.Info_1.Side;
			this.Info_1.MemberCategory = other.Info_1.MemberCategory;
			this.Info_1.SelectedMemberCategory = other.Info_1.SelectedMemberCategory;
			this.SetIgnoreStatus(other.Info_1.Ignored);
			this.SetBanStatus(other.Info_1.Banned);
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x003DA3F0 File Offset: 0x003D85F0
		public void UpdateFromChatMember(ChatRoomMember member)
		{
			if (member.Aid != null)
			{
				this.AccountId = member.Aid;
			}
			UpdatableChatMember.UpdatableChatMemberInfo info_ = this.Info_1;
			int? num;
			if (member == null)
			{
				num = null;
			}
			else
			{
				ChatRoomMember.MemberInfo info = member.Info;
				num = ((info != null) ? new int?(info.Level) : null);
			}
			int? num2 = num;
			info_.Level = num2.GetValueOrDefault();
			UpdatableChatMember.UpdatableChatMemberInfo info_2 = this.Info_1;
			int? num3;
			if (member == null)
			{
				num3 = null;
			}
			else
			{
				ChatRoomMember.MemberInfo info2 = member.Info;
				num3 = ((info2 != null) ? new int?(info2.PrestigeLevel) : null);
			}
			num2 = num3;
			info_2.PrestigeLevel = num2.GetValueOrDefault();
			UpdatableChatMember.UpdatableChatMemberInfo info_3 = this.Info_1;
			string nickname;
			if (member != null)
			{
				ChatRoomMember.MemberInfo info3 = member.Info;
				if (info3 != null)
				{
					if ((nickname = info3.Nickname) != null)
					{
						goto IL_BB;
					}
				}
			}
			nickname = "Trader";
			IL_BB:
			info_3.Nickname = nickname;
			UpdatableChatMember.UpdatableChatMemberInfo info_4 = this.Info_1;
			EMemberCategory? ememberCategory;
			if (member == null)
			{
				ememberCategory = null;
			}
			else
			{
				ChatRoomMember.MemberInfo info4 = member.Info;
				ememberCategory = ((info4 != null) ? new EMemberCategory?(info4.MemberCategory) : null);
			}
			info_4.MemberCategory = (ememberCategory ?? EMemberCategory.Trader);
			UpdatableChatMember.UpdatableChatMemberInfo info_5 = this.Info_1;
			EMemberCategory? ememberCategory2;
			if (member == null)
			{
				ememberCategory2 = null;
			}
			else
			{
				ChatRoomMember.MemberInfo info5 = member.Info;
				ememberCategory2 = ((info5 != null) ? new EMemberCategory?(info5.SelectedMemberCategory) : null);
			}
			info_5.SelectedMemberCategory = (ememberCategory2 ?? EMemberCategory.Trader);
			UpdatableChatMember.UpdatableChatMemberInfo info_6 = this.Info_1;
			EChatMemberSide? echatMemberSide;
			if (member == null)
			{
				echatMemberSide = null;
			}
			else
			{
				ChatRoomMember.MemberInfo info6 = member.Info;
				echatMemberSide = ((info6 != null) ? new EChatMemberSide?(info6.Side) : null);
			}
			info_6.Side = (echatMemberSide ?? EChatMemberSide.Trader);
			DateTime? dateTime;
			if (member == null)
			{
				dateTime = null;
			}
			else
			{
				ChatRoomMember.MemberInfo info7 = member.Info;
				dateTime = ((info7 != null) ? new DateTime?(info7.GlobalMuteTime.ToLocalTime()) : null);
			}
			this.SetBanStatus(dateTime > EFTDateTimeClass.Now);
		}

		// Token: 0x06005415 RID: 21525 RVA: 0x003DA600 File Offset: 0x003D8800
		public void UpdateFromMerchant(Offer.GClass3939 merchant)
		{
			this.AccountId = merchant.Aid.ToString();
			this.Info_1.Nickname = merchant.CorrectedNickname;
			this.Info_1.MemberCategory = merchant.MemberType;
			this.Info_1.SelectedMemberCategory = merchant.SelectedMemberType;
		}

		// Token: 0x06005416 RID: 21526 RVA: 0x001B0386 File Offset: 0x001AE586
		public void UpdateFromTrader(BackendConfigSettingsClass.TraderSettings traderSettings)
		{
			this.Info_1.Nickname = traderSettings.Nickname;
			this.Info_1.Side = EChatMemberSide.Trader;
			this.Info_1.MemberCategory = EMemberCategory.Trader;
		}

		// Token: 0x06005417 RID: 21527 RVA: 0x001B03B1 File Offset: 0x001AE5B1
		public void SetIgnoreStatus(bool status)
		{
			if (status == this.Info_1.Ignored)
			{
				return;
			}
			this.Info_1.Ignored = status;
			BindableEvent onIgnoreStatusChanged = this.OnIgnoreStatusChanged;
			if (onIgnoreStatusChanged == null)
			{
				return;
			}
			onIgnoreStatusChanged.Invoke();
		}

		// Token: 0x06005418 RID: 21528 RVA: 0x001B03DE File Offset: 0x001AE5DE
		public void SetBanStatus(bool status)
		{
			if (status == this.Info_1.Banned)
			{
				return;
			}
			this.Info_1.Banned = status;
			OnEventClass<bool> onPlayerBanStatusChanged = this.OnPlayerBanStatusChanged;
			if (onPlayerBanStatusChanged == null)
			{
				return;
			}
			onPlayerBanStatusChanged.Invoke(status);
		}

		// Token: 0x06005419 RID: 21529 RVA: 0x001B040C File Offset: 0x001AE60C
		public void SetNickname(string nickname)
		{
			this.Info_1.Nickname = nickname;
		}

		// Token: 0x0600541A RID: 21530 RVA: 0x001B041A File Offset: 0x001AE61A
		public void SetCategory(EMemberCategory category)
		{
			this.Info_1.MemberCategory = category;
		}

		// Token: 0x0600541B RID: 21531 RVA: 0x001B0428 File Offset: 0x001AE628
		public bool Compare(UpdatableChatMember other)
		{
			return this.Id_1 == other.Id_1;
		}

		// Token: 0x04004A8C RID: 19084
		[NonSerialized]
		public string Id_1;

		// Token: 0x04004A8D RID: 19085
		public string AccountId;

		// Token: 0x04004A8E RID: 19086
		[NonSerialized]
		public UpdatableChatMember.UpdatableChatMemberInfo Info_1 = new UpdatableChatMember.UpdatableChatMemberInfo();

		// Token: 0x04004A8F RID: 19087
		[NonSerialized]
		public BindableEvent OnIgnoreStatusChanged = new BindableEvent();

		// Token: 0x04004A90 RID: 19088
		[NonSerialized]
		public OnEventClass<bool> OnPlayerBanStatusChanged = new OnEventClass<bool>();

		// Token: 0x0200266E RID: 9838
		public class UpdatableChatMemberInfo
		{
			// Token: 0x17002DFB RID: 11771
			// (get) Token: 0x0601199D RID: 72093 RVA: 0x002372D4 File Offset: 0x002354D4
			public bool IsTrader
			{
				get
				{
					return this.Side == EChatMemberSide.Trader || this.MemberCategory == EMemberCategory.Trader;
				}
			}

			// Token: 0x0400E0A8 RID: 57512
			public string Nickname;

			// Token: 0x0400E0A9 RID: 57513
			public EChatMemberSide Side;

			// Token: 0x0400E0AA RID: 57514
			public int Level;

			// Token: 0x0400E0AB RID: 57515
			public int PrestigeLevel;

			// Token: 0x0400E0AC RID: 57516
			public EMemberCategory MemberCategory;

			// Token: 0x0400E0AD RID: 57517
			public EMemberCategory SelectedMemberCategory;

			// Token: 0x0400E0AE RID: 57518
			public bool Ignored;

			// Token: 0x0400E0AF RID: 57519
			public bool Banned;
		}
	}
}
