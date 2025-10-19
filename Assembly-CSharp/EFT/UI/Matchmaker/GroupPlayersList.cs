using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using ChatShared;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FE4 RID: 8164
	public class GroupPlayersList : UIElement
	{
		// Token: 0x14000430 RID: 1072
		// (add) Token: 0x0600FC68 RID: 64616 RVA: 0x005FF0BC File Offset: 0x005FD2BC
		// (remove) Token: 0x0600FC69 RID: 64617 RVA: 0x005FF0F4 File Offset: 0x005FD2F4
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

		// Token: 0x0600FC6A RID: 64618 RVA: 0x005FF12C File Offset: 0x005FD32C
		public void Show(GClass1628<GroupPlayerViewModelClass> playersList, BindableStateClass<GClass3928> group, IList<UpdatableChatMember> friends, string profileAid)
		{
			GroupPlayersList.Class3305 @class = new GroupPlayersList.Class3305();
			@class.friends = friends;
			@class.profileAid = profileAid;
			@class.group = group;
			@class.groupPlayersList_0 = this;
			base.ShowGameObject();
			this.gclass3823_0 = this.UI.AddDisposable<GClass3823<GroupPlayerViewModelClass, AbstractGroupPlayerPanel>>(new GClass3823<GroupPlayerViewModelClass, AbstractGroupPlayerPanel>(playersList, this._groupPlayerPanelTemplate, this._groupPlayersContainer, new Action<GroupPlayerViewModelClass, AbstractGroupPlayerPanel>(@class.method_0)));
			CompositeDisposableClass ui = this.UI;
			GClass3928 value = @class.group.Value;
			ui.AddDisposable((value != null) ? value.Owner.Bind(new Action<GroupPlayerViewModelClass>(this.method_0)) : null);
		}

		// Token: 0x0600FC6B RID: 64619 RVA: 0x005FF1C4 File Offset: 0x005FD3C4
		public void method_0(GroupPlayerViewModelClass leader)
		{
			foreach (KeyValuePair<GroupPlayerViewModelClass, AbstractGroupPlayerPanel> keyValuePair in this.gclass3823_0)
			{
				GroupPlayerViewModelClass groupPlayerViewModelClass;
				AbstractGroupPlayerPanel abstractGroupPlayerPanel;
				keyValuePair.Deconstruct(out groupPlayerViewModelClass, out abstractGroupPlayerPanel);
				GroupPlayerDataClass groupPlayerDataClass = groupPlayerViewModelClass;
				AbstractGroupPlayerPanel abstractGroupPlayerPanel2 = abstractGroupPlayerPanel;
				if (groupPlayerDataClass.AccountId == ((leader != null) ? leader.AccountId : null))
				{
					abstractGroupPlayerPanel2.transform.SetAsFirstSibling();
				}
			}
		}

		// Token: 0x0600FC6C RID: 64620 RVA: 0x00222997 File Offset: 0x00220B97
		public void method_1(GroupPlayerViewModelClass player, Vector2 position)
		{
			Action<GroupPlayerViewModelClass, Vector2> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(player, position);
		}

		// Token: 0x0400C1E3 RID: 49635
		[CompilerGenerated]
		private Action<GroupPlayerViewModelClass, Vector2> action_0;

		// Token: 0x0400C1E4 RID: 49636
		[SerializeField]
		private RectTransform _groupPlayersContainer;

		// Token: 0x0400C1E5 RID: 49637
		[SerializeField]
		private AbstractGroupPlayerPanel _groupPlayerPanelTemplate;

		// Token: 0x0400C1E6 RID: 49638
		private GClass3823<GroupPlayerViewModelClass, AbstractGroupPlayerPanel> gclass3823_0;

		// Token: 0x0200372B RID: 14123
		[CompilerGenerated]
		[Serializable]
		public class Class3304
		{
			// Token: 0x060153E8 RID: 87016 RVA: 0x0025EDF3 File Offset: 0x0025CFF3
			public string method_0(UpdatableChatMember x)
			{
				return x.AccountId;
			}

			// Token: 0x04011F91 RID: 73617
			public static readonly GroupPlayersList.Class3304 class3304_0 = new GroupPlayersList.Class3304();

			// Token: 0x04011F92 RID: 73618
			public static Func<UpdatableChatMember, string> func_0;
		}

		// Token: 0x0200372C RID: 14124
		[CompilerGenerated]
		public class Class3305
		{
			// Token: 0x060153EA RID: 87018 RVA: 0x0070F47C File Offset: 0x0070D67C
			public void method_0(GroupPlayerViewModelClass player, AbstractGroupPlayerPanel playerPanel)
			{
				GroupPlayersList.Class3306 @class = new GroupPlayersList.Class3306();
				@class.class3305_0 = this;
				@class.playerPanel = playerPanel;
				bool flag = this.friends.Select(new Func<UpdatableChatMember, string>(GroupPlayersList.Class3304.class3304_0.method_0)).Contains(player.AccountId);
				AbstractGroupPlayerPanel playerPanel2 = @class.playerPanel;
				bool friendPanel = flag;
				string text = this.profileAid;
				GClass3928 value = this.group.Value;
				playerPanel2.Show(player, friendPanel, text, (value != null) ? value.Owner : null);
				@class.playerPanel.OnPlayerClick += this.groupPlayersList_0.method_1;
				this.groupPlayersList_0.UI.AddDisposable(new Action(@class.method_0));
			}

			// Token: 0x04011F93 RID: 73619
			public IList<UpdatableChatMember> friends;

			// Token: 0x04011F94 RID: 73620
			public string profileAid;

			// Token: 0x04011F95 RID: 73621
			public BindableStateClass<GClass3928> group;

			// Token: 0x04011F96 RID: 73622
			public GroupPlayersList groupPlayersList_0;
		}

		// Token: 0x0200372D RID: 14125
		[CompilerGenerated]
		public class Class3306
		{
			// Token: 0x060153EC RID: 87020 RVA: 0x0025EE0B File Offset: 0x0025D00B
			public void method_0()
			{
				this.playerPanel.OnPlayerClick -= this.class3305_0.groupPlayersList_0.method_1;
			}

			// Token: 0x04011F97 RID: 73623
			public AbstractGroupPlayerPanel playerPanel;

			// Token: 0x04011F98 RID: 73624
			public GroupPlayersList.Class3305 class3305_0;
		}
	}
}
