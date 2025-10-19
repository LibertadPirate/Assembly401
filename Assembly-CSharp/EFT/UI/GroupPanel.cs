using System;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DF5 RID: 7669
	public class GroupPanel : BaseGroupPanel
	{
		// Token: 0x17002831 RID: 10289
		// (get) Token: 0x0600EB14 RID: 60180 RVA: 0x0021518D File Offset: 0x0021338D
		public bool Boolean_0
		{
			get
			{
				return !this.bool_2 && this._matchmaker.Enabled && this._matchmaker.IsSearchingForGame;
			}
		}

		// Token: 0x0600EB15 RID: 60181 RVA: 0x002151B1 File Offset: 0x002133B1
		public override void Awake()
		{
			base.Awake();
			this._backToMatchingButton.onClick.AddListener(new UnityAction(this.method_8));
		}

		// Token: 0x0600EB16 RID: 60182 RVA: 0x005BC760 File Offset: 0x005BA960
		public void Update()
		{
			DateTime now = EFTDateTimeClass.Now;
			this.timeSpan_0 = now - this.dateTime_0;
			if ((now - this.dateTime_1).TotalSeconds < 1.0)
			{
				return;
			}
			this.dateTime_1 = now;
			IMatchmakerPlayersController matchmaker = this._matchmaker;
			if (matchmaker != null && matchmaker.IsSearchingForGame)
			{
				this._matchingTimeLabel.SetMonospaceText(string.Format("({0:D2}:{1:D2})", (int)this.timeSpan_0.TotalMinutes, this.timeSpan_0.Seconds), true);
			}
		}

		// Token: 0x0600EB17 RID: 60183 RVA: 0x005BC7F8 File Offset: 0x005BA9F8
		public void Show(MatchmakerPlayerControllerClass matchmakerPlayersController, SocialNetworkClass socialNetwork)
		{
			GroupPanel.Class2843 @class = new GroupPanel.Class2843();
			@class.groupPanel_0 = this;
			@class.matchmakerPlayersController = matchmakerPlayersController;
			base.Show(@class.matchmakerPlayersController, socialNetwork);
			this._contextMenu = ItemUiContext.Instance.ContextMenu;
			this.matchmakerPlayerControllerClass = @class.matchmakerPlayersController;
			CurrentScreenSingletonClass.Instance.OnScreenChanged += this.method_10;
			this.UI.AddDisposable(new Action(@class.method_0));
			@class.matchmakerPlayersController.OnMatchingProgressChanged += this.method_9;
			this.UI.AddDisposable(new Action(@class.method_1));
			ValueTuple<string, float?> currentMatchingStatus = @class.matchmakerPlayersController.CurrentMatchingStatus;
			string item = currentMatchingStatus.Item1;
			float? item2 = currentMatchingStatus.Item2;
			string status = item ?? "Deploying in progress".Localized(null);
			this._inRaidButton.gameObject.SetActive(true);
			this.method_9(status, item2);
		}

		// Token: 0x0600EB18 RID: 60184 RVA: 0x002151D5 File Offset: 0x002133D5
		public void method_8()
		{
			CurrentScreenSingletonClass.Instance.TryReturnToRootScreen();
		}

		// Token: 0x0600EB19 RID: 60185 RVA: 0x005BC8E0 File Offset: 0x005BAAE0
		public void method_9(string status, float? progress = null)
		{
			string str = (progress == null) ? "" : string.Format(" ({0}%)", Mathf.RoundToInt(progress.Value * 100f));
			string sourceText = status.Localized(null) + str;
			this._matchingStatusLabel.SetText(sourceText, true);
		}

		// Token: 0x0600EB1A RID: 60186 RVA: 0x002151E2 File Offset: 0x002133E2
		public void method_10(EEftScreenType eftScreen)
		{
			this._onForbiddenScreenForGoInRaid = (eftScreen == EEftScreenType.Insurance);
			this._inRaidButton.gameObject.SetActive(this.CanShowInRaidButton);
			this.bool_2 = (eftScreen == EEftScreenType.TimeHasCome);
			this.method_11();
		}

		// Token: 0x0600EB1B RID: 60187 RVA: 0x00215216 File Offset: 0x00213416
		public void method_11()
		{
			if (this.Boolean_0)
			{
				this.dateTime_0 = this.matchmakerPlayerControllerClass.MatchingStartTime;
				this.dateTime_1 = DateTime.MinValue;
			}
			this._backToMatchingButton.gameObject.SetActive(this.Boolean_0);
		}

		// Token: 0x0600EB1C RID: 60188 RVA: 0x00215252 File Offset: 0x00213452
		public override void OnEmptyViewClickHandler(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			this.method_12(eventData, this._matchmaker.CurrentProfileAid, this._socialNetwork.FriendsList, this._matchmaker);
		}

		// Token: 0x0600EB1D RID: 60189 RVA: 0x005BC93C File Offset: 0x005BAB3C
		public override void ShowContextMenu(GroupPlayerDataClass player, PointerEventData eventData)
		{
			PointerEventData.InputButton button = eventData.button;
			if (button == PointerEventData.InputButton.Left)
			{
				this.method_12(eventData, this._matchmaker.CurrentProfileAid, this._socialNetwork.FriendsList, this._matchmaker);
				return;
			}
			if (button != PointerEventData.InputButton.Right)
			{
				return;
			}
			this._contextMenu.Show<ERaidPlayerButton>(eventData.position, this._matchmaker.GetContextInteractions(player, true, false), null, null);
		}

		// Token: 0x0600EB1E RID: 60190 RVA: 0x005BC9A0 File Offset: 0x005BABA0
		public void method_12(PointerEventData eventData, string profileId, GClass1628<UpdatableChatMember> friendsList, IMatchmakerPlayersController matchmakerPlayersController)
		{
			Rect rect = eventData.pointerPress.RectTransform().rect;
			Vector3 position = eventData.pointerPress.transform.position;
			ItemUiContext.Instance.ShowPlayersInviteWindow(profileId, friendsList, matchmakerPlayersController, position.x - rect.width / 2f + -4f, position.y + rect.height / 2f + 25f);
		}

		// Token: 0x0400B2BE RID: 45758
		private const float float_0 = -4f;

		// Token: 0x0400B2BF RID: 45759
		private const float float_1 = 25f;

		// Token: 0x0400B2C0 RID: 45760
		private const double double_0 = 1.0;

		// Token: 0x0400B2C1 RID: 45761
		[SerializeField]
		private Button _backToMatchingButton;

		// Token: 0x0400B2C2 RID: 45762
		[SerializeField]
		private TextMeshProUGUI _matchingStatusLabel;

		// Token: 0x0400B2C3 RID: 45763
		[SerializeField]
		private TextMeshProUGUI _matchingTimeLabel;

		// Token: 0x0400B2C4 RID: 45764
		private bool bool_2;

		// Token: 0x0400B2C5 RID: 45765
		private DateTime dateTime_0;

		// Token: 0x0400B2C6 RID: 45766
		private DateTime dateTime_1;

		// Token: 0x0400B2C7 RID: 45767
		private TimeSpan timeSpan_0;

		// Token: 0x0400B2C8 RID: 45768
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x02003475 RID: 13429
		[CompilerGenerated]
		public class Class2843
		{
			// Token: 0x06014B9F RID: 84895 RVA: 0x00258EFA File Offset: 0x002570FA
			public void method_0()
			{
				CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.groupPanel_0.method_10;
			}

			// Token: 0x06014BA0 RID: 84896 RVA: 0x00258F17 File Offset: 0x00257117
			public void method_1()
			{
				this.matchmakerPlayersController.OnMatchingProgressChanged -= this.groupPanel_0.method_9;
			}

			// Token: 0x040116AD RID: 71341
			public GroupPanel groupPanel_0;

			// Token: 0x040116AE RID: 71342
			public MatchmakerPlayerControllerClass matchmakerPlayersController;
		}
	}
}
