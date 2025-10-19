using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using ChatShared;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FED RID: 8173
	public class RaidReadyList : UIElement
	{
		// Token: 0x14000438 RID: 1080
		// (add) Token: 0x0600FCE1 RID: 64737 RVA: 0x005FFDA0 File Offset: 0x005FDFA0
		// (remove) Token: 0x0600FCE2 RID: 64738 RVA: 0x005FFDD8 File Offset: 0x005FDFD8
		public event Action<GroupPlayerViewModelClass, Vector2> OnPlayerClick
		{
			[CompilerGenerated]
			add
			{
				Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
				Action<GroupPlayerViewModelClass, Vector2> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass, Vector2> value2 = (Action<GroupPlayerViewModelClass, Vector2>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, Vector2>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
				Action<GroupPlayerViewModelClass, Vector2> action2;
				do
				{
					action2 = action;
					Action<GroupPlayerViewModelClass, Vector2> value2 = (Action<GroupPlayerViewModelClass, Vector2>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, Vector2>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600FCE3 RID: 64739 RVA: 0x00222E0C File Offset: 0x0022100C
		public void Awake()
		{
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.method_5));
		}

		// Token: 0x0600FCE4 RID: 64740 RVA: 0x005FFE10 File Offset: 0x005FE010
		public void Show(GClass1630<GroupPlayerViewModelClass> playersList, GClass1628<GClass1413> invites, IList<UpdatableChatMember> friends, string profileAid)
		{
			RaidReadyList.Class3311 @class = new RaidReadyList.Class3311();
			@class.friends = friends;
			@class.profileAid = profileAid;
			@class.invites = invites;
			@class.raidReadyList_0 = this;
			base.ShowGameObject();
			this.ilist_0 = @class.friends;
			this.string_0 = @class.profileAid;
			this.gclass1630_0 = playersList;
			this.gclass3823_0 = this.UI.AddDisposable<GClass3823<GroupPlayerViewModelClass, RaidReadyPlayerPanel>>(new GClass3823<GroupPlayerViewModelClass, RaidReadyPlayerPanel>(playersList, this._playerPanelTemplate, this._groupReadyPlayersContainer, new Action<GroupPlayerViewModelClass, RaidReadyPlayerPanel>(@class.method_0)));
			this.gclass1630_0.ItemsChanged.Bind(new Action(this.method_2));
			this.gclass3823_0.OnRemove += this.method_1;
			this.UI.AddDisposable(new Action(@class.method_1));
		}

		// Token: 0x0600FCE5 RID: 64741 RVA: 0x00222E2A File Offset: 0x0022102A
		public void method_0(GroupPlayerViewModelClass player, Vector2 position)
		{
			Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(player, position);
		}

		// Token: 0x0600FCE6 RID: 64742 RVA: 0x00222E3E File Offset: 0x0022103E
		public void method_1(GroupPlayerViewModelClass player)
		{
			this.PlayerPanels.Remove(player.AccountId);
		}

		// Token: 0x0600FCE7 RID: 64743 RVA: 0x005FFEE0 File Offset: 0x005FE0E0
		public void method_2()
		{
			GClass3823<GroupPlayerViewModelClass, RaidReadyPlayerPanel> gclass = this.gclass3823_0;
			if (gclass != null)
			{
				gclass.OrderBy<GroupPlayerViewModelClass>(new Func<GroupPlayerViewModelClass, GroupPlayerViewModelClass>(RaidReadyList.Class3310.class3310_0.method_1), RaidReadyList.GClass3929.Instance);
			}
			foreach (KeyValuePair<string, RaidReadyPlayerPanel> keyValuePair in this.PlayerPanels.Where(new Func<KeyValuePair<string, RaidReadyPlayerPanel>, bool>(this.method_6)))
			{
				keyValuePair.Value.transform.SetAsFirstSibling();
			}
			if (this.PlayerPanels.ContainsKey(this.string_0))
			{
				this.PlayerPanels[this.string_0].transform.SetAsFirstSibling();
			}
		}

		// Token: 0x0600FCE8 RID: 64744 RVA: 0x005FFFAC File Offset: 0x005FE1AC
		public string method_3(string profileAid)
		{
			RaidReadyList.Class3313 @class = new RaidReadyList.Class3313();
			@class.profileAid = profileAid;
			GroupPlayerViewModelClass groupPlayerViewModelClass = this.gclass1630_0.FirstOrDefault(new Func<GroupPlayerViewModelClass, bool>(@class.method_0));
			if (groupPlayerViewModelClass == null)
			{
				return string.Empty;
			}
			return groupPlayerViewModelClass.Info.Nickname;
		}

		// Token: 0x0600FCE9 RID: 64745 RVA: 0x005FFFF4 File Offset: 0x005FE1F4
		public void method_4()
		{
			if (string.IsNullOrEmpty(this.string_1))
			{
				foreach (KeyValuePair<string, RaidReadyPlayerPanel> keyValuePair in this.PlayerPanels)
				{
					keyValuePair.Value.ShowGameObject();
				}
				return;
			}
			foreach (KeyValuePair<string, RaidReadyPlayerPanel> keyValuePair2 in this.PlayerPanels)
			{
				if (this.method_3(keyValuePair2.Key).IndexOf(this.string_1, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					keyValuePair2.Value.ShowGameObject();
				}
				else
				{
					keyValuePair2.Value.HideGameObject();
				}
			}
		}

		// Token: 0x0600FCEA RID: 64746 RVA: 0x00222E52 File Offset: 0x00221052
		public override void Close()
		{
			this.PlayerPanels.Clear();
			base.Close();
		}

		// Token: 0x0600FCEC RID: 64748 RVA: 0x00222E78 File Offset: 0x00221078
		[CompilerGenerated]
		public void method_5(string arg)
		{
			this.string_1 = arg;
			this.method_4();
		}

		// Token: 0x0600FCED RID: 64749 RVA: 0x00222E87 File Offset: 0x00221087
		[CompilerGenerated]
		public bool method_6(KeyValuePair<string, RaidReadyPlayerPanel> x)
		{
			return this.ilist_0.Select(new Func<UpdatableChatMember, string>(RaidReadyList.Class3310.class3310_0.method_2)).Contains(x.Key);
		}

		// Token: 0x0400C218 RID: 49688
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass, Vector2> action_0;

		// Token: 0x0400C219 RID: 49689
		[SerializeField]
		private TMP_InputField _inputField;

		// Token: 0x0400C21A RID: 49690
		[SerializeField]
		private RectTransform _groupReadyPlayersContainer;

		// Token: 0x0400C21B RID: 49691
		[SerializeField]
		private RaidReadyPlayerPanel _playerPanelTemplate;

		// Token: 0x0400C21C RID: 49692
		public Dictionary<string, RaidReadyPlayerPanel> PlayerPanels = new Dictionary<string, RaidReadyPlayerPanel>();

		// Token: 0x0400C21D RID: 49693
		private GClass3823<GroupPlayerViewModelClass, RaidReadyPlayerPanel> gclass3823_0;

		// Token: 0x0400C21E RID: 49694
		private IList<UpdatableChatMember> ilist_0;

		// Token: 0x0400C21F RID: 49695
		private string string_0;

		// Token: 0x0400C220 RID: 49696
		private GClass1630<GroupPlayerViewModelClass> gclass1630_0;

		// Token: 0x0400C221 RID: 49697
		private string string_1;

		// Token: 0x02003732 RID: 14130
		public class GClass3929 : IComparer<GroupPlayerViewModelClass>
		{
			// Token: 0x060153F5 RID: 87029 RVA: 0x0070F794 File Offset: 0x0070D994
			public int Compare(GroupPlayerViewModelClass x, GroupPlayerViewModelClass y)
			{
				if (x == null || y == null || x.Info == null || y.Info == null)
				{
					return -1;
				}
				int num = this.method_0(x.Info.SelectedMemberCategory);
				int num2 = this.method_0(y.Info.SelectedMemberCategory);
				if (num == num2)
				{
					return string.CompareOrdinal(x.Info.Nickname, y.Info.Nickname);
				}
				return num - num2;
			}

			// Token: 0x060153F6 RID: 87030 RVA: 0x0070F800 File Offset: 0x0070DA00
			public int method_0(EMemberCategory memberCategory)
			{
				for (int i = 0; i < RaidReadyList.GClass3929.List_0.Count; i++)
				{
					if (memberCategory.HasFlagNoBox(RaidReadyList.GClass3929.List_0[i]))
					{
						return i;
					}
				}
				return int.MaxValue;
			}

			// Token: 0x04011FA6 RID: 73638
			public static readonly RaidReadyList.GClass3929 Instance = new RaidReadyList.GClass3929();

			// Token: 0x04011FA7 RID: 73639
			[NonSerialized]
			public static List<EMemberCategory> List_0 = new List<EMemberCategory>
			{
				EMemberCategory.Developer,
				EMemberCategory.Emissary,
				EMemberCategory.Sherpa,
				EMemberCategory.Unheard,
				EMemberCategory.UniqueId,
				EMemberCategory.Default
			};
		}

		// Token: 0x02003733 RID: 14131
		[CompilerGenerated]
		[Serializable]
		public class Class3310
		{
			// Token: 0x060153FB RID: 87035 RVA: 0x0025EED5 File Offset: 0x0025D0D5
			public string method_0(UpdatableChatMember x)
			{
				return x.AccountId;
			}

			// Token: 0x060153FC RID: 87036 RVA: 0x0025EEDD File Offset: 0x0025D0DD
			public GroupPlayerViewModelClass method_1(GroupPlayerViewModelClass x)
			{
				return x;
			}

			// Token: 0x060153FD RID: 87037 RVA: 0x0025EEE0 File Offset: 0x0025D0E0
			public string method_2(UpdatableChatMember y)
			{
				return y.AccountId;
			}

			// Token: 0x04011FA8 RID: 73640
			public static readonly RaidReadyList.Class3310 class3310_0 = new RaidReadyList.Class3310();

			// Token: 0x04011FA9 RID: 73641
			public static Func<UpdatableChatMember, string> func_0;

			// Token: 0x04011FAA RID: 73642
			public static Func<GroupPlayerViewModelClass, GroupPlayerViewModelClass> func_1;

			// Token: 0x04011FAB RID: 73643
			public static Func<UpdatableChatMember, string> func_2;
		}

		// Token: 0x02003734 RID: 14132
		[CompilerGenerated]
		public class Class3311
		{
			// Token: 0x060153FF RID: 87039 RVA: 0x0070F894 File Offset: 0x0070DA94
			public void method_0(GroupPlayerViewModelClass player, RaidReadyPlayerPanel playerPanel)
			{
				RaidReadyList.Class3312 @class = new RaidReadyList.Class3312();
				@class.class3311_0 = this;
				@class.playerPanel = playerPanel;
				bool friendPanel = this.friends.Select(new Func<UpdatableChatMember, string>(RaidReadyList.Class3310.class3310_0.method_0)).Contains(player.AccountId);
				@class.playerPanel.Show(player, player.AccountId == this.profileAid, friendPanel, this.invites);
				this.raidReadyList_0.PlayerPanels.Add(player.AccountId, @class.playerPanel);
				@class.playerPanel.OnPlayerClick += this.raidReadyList_0.method_0;
				this.raidReadyList_0.UI.AddDisposable(new Action(@class.method_0));
				this.raidReadyList_0.method_4();
			}

			// Token: 0x06015400 RID: 87040 RVA: 0x0025EEF0 File Offset: 0x0025D0F0
			public void method_1()
			{
				this.raidReadyList_0.gclass3823_0.OnRemove -= this.raidReadyList_0.method_1;
			}

			// Token: 0x04011FAC RID: 73644
			public IList<UpdatableChatMember> friends;

			// Token: 0x04011FAD RID: 73645
			public string profileAid;

			// Token: 0x04011FAE RID: 73646
			public GClass1628<GClass1413> invites;

			// Token: 0x04011FAF RID: 73647
			public RaidReadyList raidReadyList_0;
		}

		// Token: 0x02003735 RID: 14133
		[CompilerGenerated]
		public class Class3312
		{
			// Token: 0x06015402 RID: 87042 RVA: 0x0025EF1B File Offset: 0x0025D11B
			public void method_0()
			{
				this.playerPanel.OnPlayerClick -= this.class3311_0.raidReadyList_0.method_0;
			}

			// Token: 0x04011FB0 RID: 73648
			public RaidReadyPlayerPanel playerPanel;

			// Token: 0x04011FB1 RID: 73649
			public RaidReadyList.Class3311 class3311_0;
		}

		// Token: 0x02003736 RID: 14134
		[CompilerGenerated]
		public class Class3313
		{
			// Token: 0x06015404 RID: 87044 RVA: 0x0025EF46 File Offset: 0x0025D146
			public bool method_0(GroupPlayerViewModelClass x)
			{
				return x.AccountId == this.profileAid;
			}

			// Token: 0x04011FB2 RID: 73650
			public string profileAid;
		}
	}
}
