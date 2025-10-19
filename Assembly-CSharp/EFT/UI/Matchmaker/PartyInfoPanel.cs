using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.UI.UI.Matchmaker;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FEA RID: 8170
	public class PartyInfoPanel : UIElement
	{
		// Token: 0x14000437 RID: 1079
		// (add) Token: 0x0600FCCB RID: 64715 RVA: 0x005FF980 File Offset: 0x005FDB80
		// (remove) Token: 0x0600FCCC RID: 64716 RVA: 0x005FF9B8 File Offset: 0x005FDBB8
		public event Action<GroupPlayerViewModelClass> OnPlayerClick
		{
			[CompilerGenerated]
			add
			{
				Action<GroupPlayerViewModelClass> action = this.action_0;
				Action<GroupPlayerViewModelClass> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass> value2 = (Action<GroupPlayerViewModelClass>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GroupPlayerViewModelClass> action = this.action_0;
				Action<GroupPlayerViewModelClass> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass> value2 = (Action<GroupPlayerViewModelClass>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600FCCD RID: 64717 RVA: 0x005FF9F0 File Offset: 0x005FDBF0
		public void Show(GClass1628<GroupPlayerViewModelClass> groupPlayers, Profile profile, bool isBlocked)
		{
			base.ShowGameObject();
			this.profile_0 = profile;
			this._uiElementBlocker.SetBlock(isBlocked, "Not available in raid");
			if (this._playerItemTemplate.gameObject.activeSelf)
			{
				this._playerItemTemplate.gameObject.SetActive(false);
			}
			this.gclass3822_0 = this.UI.AddViewList<GroupPlayerViewModelClass, PartyPlayerItem>(groupPlayers, this._playerItemTemplate, this._playersContainer, new Action<GroupPlayerViewModelClass, PartyPlayerItem>(this.method_1));
			if (this._separator != null)
			{
				if (groupPlayers.Count > 1)
				{
					using (IEnumerator<KeyValuePair<GroupPlayerViewModelClass, PartyPlayerItem>> enumerator = this.gclass3822_0.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<GroupPlayerViewModelClass, PartyPlayerItem> keyValuePair = enumerator.Current;
							GroupPlayerViewModelClass groupPlayerViewModelClass;
							PartyPlayerItem partyPlayerItem;
							keyValuePair.Deconstruct(out groupPlayerViewModelClass, out partyPlayerItem);
							GroupPlayerDataClass groupPlayerDataClass = groupPlayerViewModelClass;
							PartyPlayerItem partyPlayerItem2 = partyPlayerItem;
							if (groupPlayerDataClass.AccountId != profile.AccountId)
							{
								break;
							}
							this._separator.gameObject.SetActive(true);
							this._separator.transform.SetSiblingIndex(partyPlayerItem2.transform.GetSiblingIndex());
						}
						return;
					}
				}
				this._separator.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600FCCE RID: 64718 RVA: 0x005FFB1C File Offset: 0x005FDD1C
		public void SetEquipmentViewClicksAvailable(bool available)
		{
			foreach (KeyValuePair<GroupPlayerViewModelClass, PartyPlayerItem> keyValuePair in this.gclass3822_0)
			{
				GroupPlayerViewModelClass groupPlayerViewModelClass;
				PartyPlayerItem partyPlayerItem;
				keyValuePair.Deconstruct(out groupPlayerViewModelClass, out partyPlayerItem);
				partyPlayerItem.SetEyeButtonAvailability(available);
			}
		}

		// Token: 0x0600FCCF RID: 64719 RVA: 0x00222C89 File Offset: 0x00220E89
		public void method_0()
		{
			this.gclass3836_0 = null;
		}

		// Token: 0x0600FCD0 RID: 64720 RVA: 0x00222C92 File Offset: 0x00220E92
		public override void Close()
		{
			if (this.gclass3836_0 != null)
			{
				this.gclass3836_0.OnClose -= this.method_0;
				GClass3836 gclass = this.gclass3836_0;
				if (gclass != null)
				{
					gclass.Close();
				}
				this.gclass3836_0 = null;
			}
			base.Close();
		}

		// Token: 0x0600FCD2 RID: 64722 RVA: 0x005FFB78 File Offset: 0x005FDD78
		[CompilerGenerated]
		public void method_1(GroupPlayerViewModelClass raidPlayer, PartyPlayerItem playerView)
		{
			PartyInfoPanel.Class3309 @class = new PartyInfoPanel.Class3309();
			@class.partyInfoPanel_0 = this;
			@class.playerView = playerView;
			@class.playerView.Show(raidPlayer);
			@class.playerView.OnViewEquipmentClick += this.method_3;
			this.UI.AddDisposable(new Action(@class.method_0));
			@class.playerView.OnPlayerNameClick += this.method_2;
		}

		// Token: 0x0600FCD3 RID: 64723 RVA: 0x00222CD9 File Offset: 0x00220ED9
		[CompilerGenerated]
		public void method_2(GroupPlayerViewModelClass raidPlayer)
		{
			Action<GroupPlayerViewModelClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(raidPlayer);
		}

		// Token: 0x0600FCD4 RID: 64724 RVA: 0x005FFBEC File Offset: 0x005FDDEC
		[CompilerGenerated]
		public void method_3(GroupPlayerViewModelClass raidPlayer)
		{
			if (this.gclass3836_0 != null && this.gclass3836_0.AccountId == raidPlayer.AccountId)
			{
				this.gclass3836_0.Close();
				this.gclass3836_0 = null;
				return;
			}
			this.gclass3836_0 = ItemUiContext.Instance.ShowPlayerEquipmentWindow(raidPlayer, this.profile_0);
			this.gclass3836_0.OnClose += this.method_0;
			Action<GroupPlayerViewModelClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(raidPlayer);
		}

		// Token: 0x0400C208 RID: 49672
		private const string string_0 = "Not available in raid";

		// Token: 0x0400C209 RID: 49673
		[SerializeField]
		private PartyPlayerItem _playerItemTemplate;

		// Token: 0x0400C20A RID: 49674
		[SerializeField]
		private GameObject _separator;

		// Token: 0x0400C20B RID: 49675
		[SerializeField]
		private Transform _playersContainer;

		// Token: 0x0400C20C RID: 49676
		[SerializeField]
		private UiElementBlocker _uiElementBlocker;

		// Token: 0x0400C20D RID: 49677
		private Profile profile_0;

		// Token: 0x0400C20E RID: 49678
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400C20F RID: 49679
		private GClass3836 gclass3836_0;

		// Token: 0x0400C210 RID: 49680
		private GClass3822<GroupPlayerViewModelClass, PartyPlayerItem> gclass3822_0;

		// Token: 0x0400C211 RID: 49681
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass> action_0;

		// Token: 0x02003731 RID: 14129
		[CompilerGenerated]
		public class Class3309
		{
			// Token: 0x060153F4 RID: 87028 RVA: 0x0025EE9B File Offset: 0x0025D09B
			public void method_0()
			{
				this.playerView.OnViewEquipmentClick -= this.partyInfoPanel_0.method_3;
			}

			// Token: 0x04011FA4 RID: 73636
			public PartyPlayerItem playerView;

			// Token: 0x04011FA5 RID: 73637
			public PartyInfoPanel partyInfoPanel_0;
		}
	}
}
