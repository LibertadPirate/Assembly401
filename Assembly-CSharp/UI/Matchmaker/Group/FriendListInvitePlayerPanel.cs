using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT.UI;
using EFT.UI.Matchmaker;
using UnityEngine;

namespace UI.Matchmaker.Group
{
	// Token: 0x020009D2 RID: 2514
	public class FriendListInvitePlayerPanel : UIElement
	{
		// Token: 0x06005247 RID: 21063 RVA: 0x003D3F48 File Offset: 0x003D2148
		public void Show(string profileAid, GClass1628<UpdatableChatMember> friendsList, IMatchmakerPlayersController matchmakerPlayersController)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.iMatchmakerPlayersController = matchmakerPlayersController;
			this.gclass1628_0 = friendsList;
			this.gclass1630_0 = new GClass1630<GroupPlayerViewModelClass>();
			this.UI.BindEvent(friendsList.ItemsChanged, new Action(this.method_1));
			this.UI.BindEvent(this.iMatchmakerPlayersController.GroupPlayers.ItemsChanged, new Action(this.method_0));
			this._friendsList.Show(this.gclass1630_0, matchmakerPlayersController.SentInvites, friendsList, profileAid);
			this._friendsList.OnPlayerClick += this.RequestContextMenuForPlayer;
			this._groupPlayersList.Show(matchmakerPlayersController.GroupPlayers, matchmakerPlayersController.GroupState, friendsList, profileAid);
			this._groupPlayersList.OnPlayerClick += this.RequestContextMenuForPlayer;
			this.UI.AddDisposable<RaidReadyList>(this._friendsList);
			this.UI.AddDisposable<GroupPlayersList>(this._groupPlayersList);
			this.UI.AddDisposable(new Action(this.method_2));
		}

		// Token: 0x06005248 RID: 21064 RVA: 0x003D4060 File Offset: 0x003D2260
		public void method_0()
		{
			this.method_1();
			GClass1628<GroupPlayerViewModelClass> groupPlayers = this.iMatchmakerPlayersController.GroupPlayers;
			if (groupPlayers.Count == 1)
			{
				return;
			}
			using (IEnumerator<GroupPlayerViewModelClass> enumerator = groupPlayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					FriendListInvitePlayerPanel.Class724 @class = new FriendListInvitePlayerPanel.Class724();
					@class.groupMember = enumerator.Current;
					GroupPlayerViewModelClass groupPlayerViewModelClass = this.gclass1630_0.FirstOrDefault(new Func<GroupPlayerViewModelClass, bool>(@class.method_0));
					if (groupPlayerViewModelClass != null)
					{
						this.gclass1630_0.Remove(groupPlayerViewModelClass);
					}
				}
			}
		}

		// Token: 0x06005249 RID: 21065 RVA: 0x003D40F4 File Offset: 0x003D22F4
		public void method_1()
		{
			GClass1630<GroupPlayerViewModelClass> gclass = new GClass1630<GroupPlayerViewModelClass>();
			foreach (UpdatableChatMember updatableChatMember in this.gclass1628_0)
			{
				gclass.Add(new GroupPlayerViewModelClass(new GroupPlayerDataClass
				{
					AccountId = updatableChatMember.AccountId,
					Id = updatableChatMember.Id,
					Info = GClass1410.GetFromChatMemberInfo(updatableChatMember.Info)
				}));
			}
			this.gclass1630_0.UpdateItems(gclass);
		}

		// Token: 0x0600524A RID: 21066 RVA: 0x001AEDD1 File Offset: 0x001ACFD1
		public void RequestContextMenuForPlayer(GroupPlayerViewModelClass player, Vector2 position)
		{
			this.iMatchmakerPlayersController.RequestContextMenuForPlayer(player, position);
		}

		// Token: 0x0600524C RID: 21068 RVA: 0x001AEDE8 File Offset: 0x001ACFE8
		[CompilerGenerated]
		public void method_2()
		{
			this._friendsList.OnPlayerClick -= this.RequestContextMenuForPlayer;
			this._groupPlayersList.OnPlayerClick -= this.RequestContextMenuForPlayer;
		}

		// Token: 0x040048BF RID: 18623
		[SerializeField]
		private RaidReadyList _friendsList;

		// Token: 0x040048C0 RID: 18624
		[SerializeField]
		private GroupPlayersList _groupPlayersList;

		// Token: 0x040048C1 RID: 18625
		private IMatchmakerPlayersController iMatchmakerPlayersController;

		// Token: 0x040048C2 RID: 18626
		private GClass1630<GroupPlayerViewModelClass> gclass1630_0;

		// Token: 0x040048C3 RID: 18627
		private GClass1628<UpdatableChatMember> gclass1628_0;

		// Token: 0x02002621 RID: 9761
		[CompilerGenerated]
		public class Class724
		{
			// Token: 0x060118BD RID: 71869 RVA: 0x002368F7 File Offset: 0x00234AF7
			public bool method_0(GroupPlayerViewModelClass item)
			{
				return item.AccountId == this.groupMember.AccountId;
			}

			// Token: 0x0400DF82 RID: 57218
			public GroupPlayerViewModelClass groupMember;
		}
	}
}
