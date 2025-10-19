using System;
using System.Runtime.CompilerServices;
using ChatShared;
using UI.Matchmaker.Group;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E4F RID: 7759
	public class PlayersInviteWindow : Window<GClass3829>
	{
		// Token: 0x170028CD RID: 10445
		// (get) Token: 0x0600EED8 RID: 61144 RVA: 0x00218180 File Offset: 0x00216380
		public override bool ShowOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600EED9 RID: 61145 RVA: 0x005CC4C0 File Offset: 0x005CA6C0
		public GClass3829 Show(string profileAid, GClass1628<UpdatableChatMember> friendsList, IMatchmakerPlayersController matchmakerPlayersController, float offsetX = 0f, float offsetY = 0f)
		{
			this._friendListInvitePlayerPanel.transform.position = new Vector3(offsetX, offsetY, 0f);
			this.ShowGameObject(false);
			base.Show();
			this._friendListInvitePlayerPanel.Show(profileAid, friendsList, matchmakerPlayersController);
			this.iMatchmakerPlayersController = matchmakerPlayersController;
			this.iMatchmakerPlayersController.OnPlayerContextRequest += this.method_2;
			this.UI.AddDisposable(new Action(this.method_3));
			return base.WindowContext;
		}

		// Token: 0x0600EEDA RID: 61146 RVA: 0x00218183 File Offset: 0x00216383
		public void method_2(GroupPlayerViewModelClass raidPlayer, Vector2 position)
		{
			this._contextMenu.Show<ERaidPlayerButton>(position, this.iMatchmakerPlayersController.GetContextInteractions(raidPlayer, true, false), null, null);
		}

		// Token: 0x0600EEDC RID: 61148 RVA: 0x002181A9 File Offset: 0x002163A9
		[CompilerGenerated]
		public void method_3()
		{
			this.iMatchmakerPlayersController.OnPlayerContextRequest -= this.method_2;
		}

		// Token: 0x0400B59E RID: 46494
		[SerializeField]
		private FriendListInvitePlayerPanel _friendListInvitePlayerPanel;

		// Token: 0x0400B59F RID: 46495
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400B5A0 RID: 46496
		private IMatchmakerPlayersController iMatchmakerPlayersController;
	}
}
