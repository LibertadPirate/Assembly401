using System;
using System.Runtime.CompilerServices;
using ChatShared;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FEB RID: 8171
	public class PlayersRaidReadyPanel : UIElement
	{
		// Token: 0x0600FCD5 RID: 64725 RVA: 0x005FFC6C File Offset: 0x005FDE6C
		public void Show(string profileAid, GClass1628<UpdatableChatMember> friendsList, MatchmakerPlayerControllerClass matchmakerPlayersController, bool showRaidReady = true)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.matchmakerPlayerControllerClass = matchmakerPlayersController;
			if (showRaidReady)
			{
				this._raidReadyList.Show(matchmakerPlayersController.RaidReadyPlayers, matchmakerPlayersController.SentInvites, friendsList, profileAid);
				this._raidReadyList.OnPlayerClick += this.RequestContextMenuForPlayer;
			}
			this._groupPlayersList.Show(matchmakerPlayersController.GroupPlayers, matchmakerPlayersController.GroupState, friendsList, profileAid);
			this._groupPlayersList.OnPlayerClick += this.RequestContextMenuForPlayer;
			this.UI.AddDisposable<RaidReadyList>(this._raidReadyList);
			this.UI.AddDisposable<GroupPlayersList>(this._groupPlayersList);
			this.UI.AddDisposable(new Action(this.method_0));
		}

		// Token: 0x0600FCD6 RID: 64726 RVA: 0x00222CEC File Offset: 0x00220EEC
		public void RequestContextMenuForPlayer(GroupPlayerViewModelClass player, Vector2 position)
		{
			this.matchmakerPlayerControllerClass.RequestContextMenuForPlayer(player, position);
		}

		// Token: 0x0600FCD8 RID: 64728 RVA: 0x00222D03 File Offset: 0x00220F03
		[CompilerGenerated]
		public void method_0()
		{
			this._raidReadyList.OnPlayerClick -= this.RequestContextMenuForPlayer;
			this._groupPlayersList.OnPlayerClick -= this.RequestContextMenuForPlayer;
		}

		// Token: 0x0400C212 RID: 49682
		[SerializeField]
		private RaidReadyList _raidReadyList;

		// Token: 0x0400C213 RID: 49683
		[SerializeField]
		private GroupPlayersList _groupPlayersList;

		// Token: 0x0400C214 RID: 49684
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;
	}
}
