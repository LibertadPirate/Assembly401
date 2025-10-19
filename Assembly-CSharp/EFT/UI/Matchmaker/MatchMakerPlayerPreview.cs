using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FE7 RID: 8167
	public class MatchMakerPlayerPreview : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x17002A24 RID: 10788
		// (get) Token: 0x0600FC9C RID: 64668 RVA: 0x002229FF File Offset: 0x00220BFF
		// (set) Token: 0x0600FC9D RID: 64669 RVA: 0x00222A07 File Offset: 0x00220C07
		public string PlayerAid { get; set; }

		// Token: 0x0600FC9E RID: 64670 RVA: 0x005FF43C File Offset: 0x005FD63C
		public Task Show(MatchmakerPlayerControllerClass matchmaker, RaidSettings raidSettings, GroupPlayerViewModelClass player, ContextInteractionsClass contextInteractions)
		{
			MatchMakerPlayerPreview.Struct1208 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.matchMakerPlayerPreview_0 = this;
			@struct.matchmaker = matchmaker;
			@struct.raidSettings = raidSettings;
			@struct.player = player;
			@struct.contextInteractions = contextInteractions;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MatchMakerPlayerPreview.Struct1208>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FC9F RID: 64671 RVA: 0x005FF4A0 File Offset: 0x005FD6A0
		public void method_0()
		{
			LastPlayerStateClass playerVisualRepresentation = this.groupPlayerViewModelClass.PlayerVisualRepresentation;
			bool flag = playerVisualRepresentation != null && !playerVisualRepresentation.IsEmpty();
			this._noVisualImage.gameObject.SetActive(!flag);
			this._playerVisualImage.gameObject.SetActive(flag);
			if (flag)
			{
				this._playerModelView.Show(this.groupPlayerViewModelClass.PlayerVisualRepresentation, null, null, 0f, null, true).HandleExceptions();
			}
		}

		// Token: 0x0600FCA0 RID: 64672 RVA: 0x00222A10 File Offset: 0x00220C10
		public void method_1(EMatchingType _)
		{
			this.method_2();
		}

		// Token: 0x0600FCA1 RID: 64673 RVA: 0x005FF51C File Offset: 0x005FD71C
		public void method_2()
		{
			EMatchingType matchingType = this.matchmakerPlayerControllerClass.GetMatchingType(this.PlayerAid);
			bool readyStatus = this.matchmakerPlayerControllerClass.GetReadyStatus(this.PlayerAid);
			switch (matchingType)
			{
			case EMatchingType.Single:
				this._groupStatusField.text = string.Empty;
				return;
			case EMatchingType.GroupPlayer:
				this._groupStatusField.text = (readyStatus ? ("<color=#36c393>" + "IN GROUP".Localized(EStringCase.Upper) + "</color>") : ("<color=#e73636>" + "GroupStatus/NotReady".Localized(EStringCase.Upper) + "</color>"));
				return;
			case EMatchingType.GroupLeader:
				this._groupStatusField.text = "<color=#36c393>" + "GROUP LEADER".Localized(null) + "</color>";
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600FCA2 RID: 64674 RVA: 0x00222A18 File Offset: 0x00220C18
		public void method_3(bool active)
		{
			if (this._isMainCharacter || this.contextInteractionsClass == null)
			{
				return;
			}
			if (active)
			{
				this._interactionButtons.Show<ERaidPlayerButton>(this.contextInteractionsClass, null, null, null, null, false);
				return;
			}
			this._interactionButtons.Close();
		}

		// Token: 0x0600FCA3 RID: 64675 RVA: 0x00222A50 File Offset: 0x00220C50
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.method_3(true);
		}

		// Token: 0x0600FCA4 RID: 64676 RVA: 0x00222A59 File Offset: 0x00220C59
		public void OnPointerExit(PointerEventData eventData)
		{
			this.method_3(false);
		}

		// Token: 0x0400C1EE RID: 49646
		private const int int_0 = 20;

		// Token: 0x0400C1EF RID: 49647
		private const int int_1 = 19;

		// Token: 0x0400C1F0 RID: 49648
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400C1F1 RID: 49649
		[SerializeField]
		private Image _noVisualImage;

		// Token: 0x0400C1F2 RID: 49650
		[SerializeField]
		private RawImage _playerVisualImage;

		// Token: 0x0400C1F3 RID: 49651
		[SerializeField]
		private PlayerNamePanel _namePanel;

		// Token: 0x0400C1F4 RID: 49652
		[SerializeField]
		private ChatSpecialIcon _scavName;

		// Token: 0x0400C1F5 RID: 49653
		[SerializeField]
		private TextMeshProUGUI _groupStatusField;

		// Token: 0x0400C1F6 RID: 49654
		[SerializeField]
		private InteractionButtonsContainer _interactionButtons;

		// Token: 0x0400C1F7 RID: 49655
		[SerializeField]
		private PlayerLevelPanel _levelPanel;

		// Token: 0x0400C1F8 RID: 49656
		[SerializeField]
		private bool _isMainCharacter;

		// Token: 0x0400C1F9 RID: 49657
		private GClass1410 gclass1410_0;

		// Token: 0x0400C1FA RID: 49658
		private MatchmakerPlayerControllerClass matchmakerPlayerControllerClass;

		// Token: 0x0400C1FB RID: 49659
		private GroupPlayerViewModelClass groupPlayerViewModelClass;

		// Token: 0x0400C1FC RID: 49660
		private ContextInteractionsClass contextInteractionsClass;

		// Token: 0x0400C1FD RID: 49661
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0200372E RID: 14126
		[CompilerGenerated]
		public class Class3307
		{
			// Token: 0x060153EE RID: 87022 RVA: 0x0025EE36 File Offset: 0x0025D036
			public void method_0()
			{
				this.matchmaker.OnMatchingTypeUpdate -= this.matchMakerPlayerPreview_0.method_1;
			}

			// Token: 0x04011F99 RID: 73625
			public MatchmakerPlayerControllerClass matchmaker;

			// Token: 0x04011F9A RID: 73626
			public MatchMakerPlayerPreview matchMakerPlayerPreview_0;
		}
	}
}
