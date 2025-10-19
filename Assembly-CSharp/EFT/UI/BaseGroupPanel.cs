using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DF2 RID: 7666
	public abstract class BaseGroupPanel : UIElement
	{
		// Token: 0x140003CE RID: 974
		// (add) Token: 0x0600EAEF RID: 60143 RVA: 0x005BBF88 File Offset: 0x005BA188
		// (remove) Token: 0x0600EAF0 RID: 60144 RVA: 0x005BBFC0 File Offset: 0x005BA1C0
		public event Action RaidReadyButtonPressed
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002830 RID: 10288
		// (get) Token: 0x0600EAF1 RID: 60145 RVA: 0x00214FDA File Offset: 0x002131DA
		public virtual bool CanShowInRaidButton
		{
			get
			{
				return !this._onForbiddenScreenForGoInRaid && this.bool_0 && this._matchmaker.Enabled && !this._matchmaker.IsSearchingForGame;
			}
		}

		// Token: 0x0600EAF2 RID: 60146 RVA: 0x00215009 File Offset: 0x00213209
		public virtual void Awake()
		{
			this._inRaidButton.onClick.AddListener(new UnityAction(this.method_6));
		}

		// Token: 0x0600EAF3 RID: 60147 RVA: 0x005BBFF8 File Offset: 0x005BA1F8
		public virtual void Show(IMatchmakerPlayersController matchmakerPlayersController, SocialNetworkClass socialNetwork)
		{
			BaseGroupPanel.Class2838 @class = new BaseGroupPanel.Class2838();
			@class.baseGroupPanel_0 = this;
			this.UI.Dispose();
			base.ShowGameObject();
			this._matchmaker = matchmakerPlayersController;
			this._socialNetwork = socialNetwork;
			this.gclass1628_0 = new GClass1628<GroupPlayerViewModelClass>(this._matchmaker.GroupPlayers);
			@class.groupPlayers = matchmakerPlayersController.GroupPlayers;
			@class.group = matchmakerPlayersController.GroupState;
			this.gclass3823_0 = this.UI.AddDisposable<GClass3823<GroupPlayerViewModelClass, GroupMemberView>>(new GClass3823<GroupPlayerViewModelClass, GroupMemberView>(this.gclass1628_0, this._groupMemberTemplate, this._groupListContainer, new Action<GroupPlayerViewModelClass, GroupMemberView>(@class.method_0)));
			CompositeDisposableClass ui = this.UI;
			GClass3928 value = @class.group.Value;
			ui.AddDisposable((value != null) ? value.Owner.Bind(new Action<GroupPlayerViewModelClass>(this.method_0)) : null);
			this.method_7();
			this._matchmaker.OnRaidReadyStatusChanged += this.method_5;
			this._matchmaker.OnMatchingTypeUpdate += this.method_4;
			@class.groupPlayers.ItemAdded += this.method_2;
			@class.groupPlayers.ItemRemoved += this.method_3;
			@class.groupPlayers.AllItemsRemoved += this.method_1;
			GClass3928 group = this._matchmaker.Group;
			this.method_5((group != null) ? group.Owner.Value : null, this._matchmaker.LeaderRaidReadyStatus);
			this.UI.BindEvent(this._matchmaker.GroupPlayers.ItemsChanged, new Action(this.UpdateRaidReadyButton));
			this.UI.AddDisposable(new Action(@class.method_1));
		}

		// Token: 0x0600EAF4 RID: 60148 RVA: 0x005BC1AC File Offset: 0x005BA3AC
		public void method_0(GroupPlayerViewModelClass leader)
		{
			foreach (KeyValuePair<GroupPlayerViewModelClass, GroupMemberView> keyValuePair in this.gclass3823_0)
			{
				GroupPlayerViewModelClass groupPlayerViewModelClass;
				GroupMemberView groupMemberView;
				keyValuePair.Deconstruct(out groupPlayerViewModelClass, out groupMemberView);
				GroupPlayerDataClass groupPlayerDataClass = groupPlayerViewModelClass;
				GroupMemberView groupMemberView2 = groupMemberView;
				if (groupPlayerDataClass.AccountId == ((leader != null) ? leader.AccountId : null))
				{
					groupMemberView2.transform.SetAsFirstSibling();
				}
			}
		}

		// Token: 0x0600EAF5 RID: 60149 RVA: 0x00215027 File Offset: 0x00213227
		public void SetGroupViewsActive(bool active)
		{
			this._groupListContainer.gameObject.SetActive(active);
			this._emptyMemberContainer.gameObject.SetActive(active);
		}

		// Token: 0x0600EAF6 RID: 60150 RVA: 0x0021504B File Offset: 0x0021324B
		public virtual void SetGroupsAvailability(bool available, string tooltip)
		{
			this.bool_1 = !available;
			this._groupPanelBlocker.SetActive(!available);
			if (this._blockerTooltip != null)
			{
				this._blockerTooltip.SetMessageText(tooltip, false);
			}
		}

		// Token: 0x0600EAF7 RID: 60151 RVA: 0x00215081 File Offset: 0x00213281
		public void method_1()
		{
			this.gclass1628_0.Clear();
		}

		// Token: 0x0600EAF8 RID: 60152 RVA: 0x005BC228 File Offset: 0x005BA428
		public void method_2(GroupPlayerViewModelClass raidPlayer)
		{
			BaseGroupPanel.Class2840 @class = new BaseGroupPanel.Class2840();
			@class.raidPlayer = raidPlayer;
			if (this.gclass1628_0.Count > 5)
			{
				return;
			}
			if (this.gclass1628_0.All(new Func<GroupPlayerViewModelClass, bool>(@class.method_0)))
			{
				this.gclass1628_0.Add(@class.raidPlayer);
			}
		}

		// Token: 0x0600EAF9 RID: 60153 RVA: 0x0021508E File Offset: 0x0021328E
		public void method_3(GroupPlayerViewModelClass raidPlayer)
		{
			this.gclass1628_0.Remove(raidPlayer);
		}

		// Token: 0x0600EAFA RID: 60154 RVA: 0x0021509D File Offset: 0x0021329D
		public void method_4(EMatchingType _)
		{
			this.UpdateRaidReadyButton();
		}

		// Token: 0x0600EAFB RID: 60155 RVA: 0x002150A5 File Offset: 0x002132A5
		public void method_5(GroupPlayerViewModelClass player, bool _)
		{
			this.UpdateRaidReadyButton();
		}

		// Token: 0x0600EAFC RID: 60156 RVA: 0x005BC27C File Offset: 0x005BA47C
		public virtual void UpdateRaidReadyButton()
		{
			BindableStateClass<GroupPlayerViewModelClass> owner = this._matchmaker.Group.Owner;
			GroupPlayerViewModelClass groupPlayerViewModelClass = (owner != null) ? owner.Value : null;
			if (groupPlayerViewModelClass == null)
			{
				this.bool_0 = false;
				this._inRaidButton.gameObject.SetActive(this.CanShowInRaidButton);
				return;
			}
			this.bool_0 = groupPlayerViewModelClass.IsReady;
			this._inRaidButton.gameObject.SetActive(this.CanShowInRaidButton);
			this._inRaidButtonLabel.SetText(string.Format("{0} ({1}/{2})", this._buttonLabel.Localized(EStringCase.Upper), this._matchmaker.TotalReadyGroupPlayers, this._matchmaker.GroupPlayers.Count), true);
		}

		// Token: 0x0600EAFD RID: 60157 RVA: 0x002150AD File Offset: 0x002132AD
		public void method_6()
		{
			if (this.bool_1)
			{
				return;
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600EAFE RID: 60158 RVA: 0x005BC330 File Offset: 0x005BA530
		public void method_7()
		{
			foreach (EmptyMemberView emptyMemberView in this.list_0)
			{
				UnityEngine.Object.Destroy(emptyMemberView.gameObject);
			}
			this.list_0.Clear();
			for (int i = 0; i < 5; i++)
			{
				BaseGroupPanel.Class2841 @class = new BaseGroupPanel.Class2841();
				@class.baseGroupPanel_0 = this;
				@class.emptyView = UnityEngine.Object.Instantiate<EmptyMemberView>(this._emptyMemberTemplate, this._emptyMemberContainer);
				@class.emptyView.Show();
				@class.emptyView.OnClick += this.OnEmptyViewClickHandler;
				this.UI.AddDisposable(new Action(@class.method_0));
				this.list_0.Add(@class.emptyView);
			}
		}

		// Token: 0x0600EAFF RID: 60159
		public abstract void OnEmptyViewClickHandler(PointerEventData eventData);

		// Token: 0x0600EB00 RID: 60160
		public abstract void ShowContextMenu(GroupPlayerDataClass player, PointerEventData eventData);

		// Token: 0x0600EB01 RID: 60161 RVA: 0x002150C8 File Offset: 0x002132C8
		public BaseGroupPanel()
		{
		}

		// Token: 0x0400B291 RID: 45713
		protected const string IN_RAID_LABEL = "InRaidButton";

		// Token: 0x0400B292 RID: 45714
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B293 RID: 45715
		[SerializeField]
		protected SimpleContextMenu _contextMenu;

		// Token: 0x0400B294 RID: 45716
		[SerializeField]
		private Transform _groupListContainer;

		// Token: 0x0400B295 RID: 45717
		[SerializeField]
		private Transform _emptyMemberContainer;

		// Token: 0x0400B296 RID: 45718
		[SerializeField]
		private GroupMemberView _groupMemberTemplate;

		// Token: 0x0400B297 RID: 45719
		[SerializeField]
		private EmptyMemberView _emptyMemberTemplate;

		// Token: 0x0400B298 RID: 45720
		[SerializeField]
		protected Button _inRaidButton;

		// Token: 0x0400B299 RID: 45721
		[SerializeField]
		private TextMeshProUGUI _inRaidButtonLabel;

		// Token: 0x0400B29A RID: 45722
		[SerializeField]
		private GameObject _groupPanelBlocker;

		// Token: 0x0400B29B RID: 45723
		[SerializeField]
		private HoverTooltipArea _blockerTooltip;

		// Token: 0x0400B29C RID: 45724
		private readonly List<EmptyMemberView> list_0 = new List<EmptyMemberView>();

		// Token: 0x0400B29D RID: 45725
		protected IMatchmakerPlayersController _matchmaker;

		// Token: 0x0400B29E RID: 45726
		private GClass1628<GroupPlayerViewModelClass> gclass1628_0;

		// Token: 0x0400B29F RID: 45727
		private bool bool_0;

		// Token: 0x0400B2A0 RID: 45728
		protected bool _onForbiddenScreenForGoInRaid;

		// Token: 0x0400B2A1 RID: 45729
		private GClass3823<GroupPlayerViewModelClass, GroupMemberView> gclass3823_0;

		// Token: 0x0400B2A2 RID: 45730
		protected SocialNetworkClass _socialNetwork;

		// Token: 0x0400B2A3 RID: 45731
		private bool bool_1;

		// Token: 0x0400B2A4 RID: 45732
		protected string _buttonLabel = "InRaidButton";

		// Token: 0x02003470 RID: 13424
		[CompilerGenerated]
		public class Class2838
		{
			// Token: 0x06014B94 RID: 84884 RVA: 0x006FA85C File Offset: 0x006F8A5C
			public void method_0(GroupPlayerViewModelClass player, GroupMemberView playerPanel)
			{
				BaseGroupPanel.Class2839 @class = new BaseGroupPanel.Class2839();
				@class.class2838_0 = this;
				@class.playerPanel = playerPanel;
				@class.playerPanel.Show(player, this.group.Value.Owner);
				@class.playerPanel.OnGroupMemberClick += this.baseGroupPanel_0.ShowContextMenu;
				this.baseGroupPanel_0.UI.AddDisposable(new Action(@class.method_0));
			}

			// Token: 0x06014B95 RID: 84885 RVA: 0x006FA8D4 File Offset: 0x006F8AD4
			public void method_1()
			{
				this.baseGroupPanel_0._matchmaker.OnRaidReadyStatusChanged -= this.baseGroupPanel_0.method_5;
				this.baseGroupPanel_0._matchmaker.OnMatchingTypeUpdate -= this.baseGroupPanel_0.method_4;
				this.groupPlayers.ItemAdded -= this.baseGroupPanel_0.method_2;
				this.groupPlayers.ItemRemoved -= this.baseGroupPanel_0.method_3;
				this.groupPlayers.AllItemsRemoved -= this.baseGroupPanel_0.method_1;
			}

			// Token: 0x040116A3 RID: 71331
			public BindableStateClass<GClass3928> group;

			// Token: 0x040116A4 RID: 71332
			public BaseGroupPanel baseGroupPanel_0;

			// Token: 0x040116A5 RID: 71333
			public GClass1628<GroupPlayerViewModelClass> groupPlayers;
		}

		// Token: 0x02003471 RID: 13425
		[CompilerGenerated]
		public class Class2839
		{
			// Token: 0x06014B97 RID: 84887 RVA: 0x00258E7F File Offset: 0x0025707F
			public void method_0()
			{
				this.playerPanel.OnGroupMemberClick -= this.class2838_0.baseGroupPanel_0.ShowContextMenu;
			}

			// Token: 0x040116A6 RID: 71334
			public GroupMemberView playerPanel;

			// Token: 0x040116A7 RID: 71335
			public BaseGroupPanel.Class2838 class2838_0;
		}

		// Token: 0x02003472 RID: 13426
		[CompilerGenerated]
		public class Class2840
		{
			// Token: 0x06014B99 RID: 84889 RVA: 0x00258EAB File Offset: 0x002570AB
			public bool method_0(GroupPlayerViewModelClass p)
			{
				return p.AccountId != this.raidPlayer.AccountId;
			}

			// Token: 0x040116A8 RID: 71336
			public GroupPlayerViewModelClass raidPlayer;
		}

		// Token: 0x02003473 RID: 13427
		[CompilerGenerated]
		public class Class2841
		{
			// Token: 0x06014B9B RID: 84891 RVA: 0x00258ECB File Offset: 0x002570CB
			public void method_0()
			{
				this.emptyView.OnClick -= this.baseGroupPanel_0.OnEmptyViewClickHandler;
			}

			// Token: 0x040116A9 RID: 71337
			public EmptyMemberView emptyView;

			// Token: 0x040116AA RID: 71338
			public BaseGroupPanel baseGroupPanel_0;
		}
	}
}
