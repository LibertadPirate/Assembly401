using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using EFT.UI.Utilities.LightScroller;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002046 RID: 8262
	public class DialoguesContainer : UIElement
	{
		// Token: 0x0601011C RID: 65820 RVA: 0x006119BC File Offset: 0x0060FBBC
		public void Show(SocialNetworkClass social, Action<DialogueClass> onTransferAll, Action<DialogueClass, DialogueView> onSelected, Action<DialogueClass> onRemoved)
		{
			DialoguesContainer.Class3378 @class = new DialoguesContainer.Class3378();
			@class.dialoguesContainer_0 = this;
			this.UI.Dispose();
			this.toggleGroup_0 = base.gameObject.GetOrAddComponent<ToggleGroup>();
			this.toggleGroup_0.allowSwitchOff = false;
			base.ShowGameObject();
			this.socialNetworkClass = social;
			this.action_0 = onTransferAll;
			this.action_1 = onSelected;
			this.action_2 = onRemoved;
			@class.dialogsList = new GClass1629<DialogueClass, GClass3933>(social.PinnedDialogues, new GClass1629<DialogueClass, GClass3933>.GDelegate63(this.method_0), new Comparison<GClass3933>(GClass3933.Comparer));
			@class.dialogsList.AddSource(social.UnpinnedDialogues);
			this.UI.AddDisposable<GClass1629<DialogueClass, GClass3933>>(@class.dialogsList);
			this.UI.AddDisposable<LightScroller>(this._scroller);
			this.UI.AddDisposable(@class.dialogsList.ItemsChanged.Bind(new Action(@class.method_0)));
			this._scroller.Show<GClass3933, DialogueView>(@class.dialogsList, new LightScroller.GDelegate86<GClass3933, DialogueView>(@class.method_1), new LightScroller.GDelegate87<GClass3933, Enum>(DialoguesContainer.Class3377.class3377_0.method_0), new Action<GClass3933, DialogueView>(@class.method_2));
		}

		// Token: 0x0601011D RID: 65821 RVA: 0x00611AF0 File Offset: 0x0060FCF0
		public bool method_0(DialogueClass dialogue, out GClass3933 dialogueData)
		{
			DialoguesContainer.Class3379 @class = new DialoguesContainer.Class3379();
			@class.dialoguesContainer_0 = this;
			@class.dialogue = dialogue;
			dialogueData = new GClass3933
			{
				UsersCountLabel = this._dialogueUsersCountLabel,
				Pinned = @class.dialogue.Pinned,
				LocalDateTime = @class.dialogue.Message.LocalDateTime,
				OnDialogueSelected = new Action<bool, DialogueClass, DialogueView>(this.method_1),
				OnDialogueRemoved = new Action<DialogueClass>(this.method_2),
				ChatMessageSendBlock = this._chatMessageSendBlock,
				SocialNetwork = this.socialNetworkClass,
				Dialogue = @class.dialogue,
				OnPinned = new Action<bool, DialogueClass>(this.method_3),
				OnTransferAll = this.action_0,
				OnContextMenuCalled = new Action<DialogueClass, Vector2>(@class.method_0),
				OnChannelListCalled = new Action<Vector2>(@class.method_1)
			};
			return true;
		}

		// Token: 0x0601011E RID: 65822 RVA: 0x00611BD8 File Offset: 0x0060FDD8
		public void Update()
		{
			if (this.socialNetworkClass != null && !this.socialNetworkClass.FullyRead && !this.socialNetworkClass.MessageListUpdating && this._scroller.NormalizedScrollPosition <= 0f)
			{
				this._loader.SetActive(true);
				this.socialNetworkClass.UpdateDialogueList(new Action(this.method_4));
				return;
			}
		}

		// Token: 0x0601011F RID: 65823 RVA: 0x00611C40 File Offset: 0x0060FE40
		public void method_1(bool arg, DialogueClass dialogue, DialogueView view)
		{
			if (!arg)
			{
				return;
			}
			if (this._showForGroupDialogue != null)
			{
				this._showForGroupDialogue.SetActive(dialogue.Type == EMessageType.GroupChatMessage);
			}
			Action<DialogueClass, DialogueView> action = this.action_1;
			if (action != null)
			{
				action(dialogue, view);
			}
			this._dialogueHeaderLabel.text = this.socialNetworkClass.GetDialogueHeaderByType(dialogue).SubstringIfNecessary(50);
		}

		// Token: 0x06010120 RID: 65824 RVA: 0x002265C5 File Offset: 0x002247C5
		public void method_2(DialogueClass dialogue)
		{
			Action<DialogueClass> action = this.action_2;
			if (action != null)
			{
				action(dialogue);
			}
			this._dialogueHeaderLabel.text = "Dialog is not selected yet".Localized(null);
		}

		// Token: 0x06010121 RID: 65825 RVA: 0x002265EF File Offset: 0x002247EF
		public void method_3(bool status, DialogueClass item)
		{
			if (status)
			{
				this.socialNetworkClass.PinDialog(item);
				return;
			}
			this.socialNetworkClass.UnpinDialog(item);
		}

		// Token: 0x06010122 RID: 65826 RVA: 0x0022660D File Offset: 0x0022480D
		public override void Close()
		{
			if (this.toggleGroup_0)
			{
				this.toggleGroup_0.allowSwitchOff = true;
			}
			base.Close();
		}

		// Token: 0x06010124 RID: 65828 RVA: 0x00226636 File Offset: 0x00224836
		[CompilerGenerated]
		public void method_4()
		{
			if (this == null)
			{
				return;
			}
			this._loader.SetActive(false);
		}

		// Token: 0x0400C511 RID: 50449
		[SerializeField]
		private LightScroller _scroller;

		// Token: 0x0400C512 RID: 50450
		[SerializeField]
		private DialogueView _cellViewPrefab;

		// Token: 0x0400C513 RID: 50451
		[SerializeField]
		private ChatMessageSendBlock _chatMessageSendBlock;

		// Token: 0x0400C514 RID: 50452
		[SerializeField]
		private ChatInvitePlayersPanel _invitePlayersPanel;

		// Token: 0x0400C515 RID: 50453
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C516 RID: 50454
		[SerializeField]
		private GameObject _noDialogsPlaceholder;

		// Token: 0x0400C517 RID: 50455
		[SerializeField]
		private SimpleContextMenu _dialogueListContextMenu;

		// Token: 0x0400C518 RID: 50456
		[SerializeField]
		private SimpleContextMenu _channelContextMenu;

		// Token: 0x0400C519 RID: 50457
		[SerializeField]
		private CustomTextMeshProUGUI _dialogueHeaderLabel;

		// Token: 0x0400C51A RID: 50458
		[SerializeField]
		private CustomTextMeshProUGUI _dialogueUsersCountLabel;

		// Token: 0x0400C51B RID: 50459
		[SerializeField]
		private GameObject _showForGroupDialogue;

		// Token: 0x0400C51C RID: 50460
		private ToggleGroup toggleGroup_0;

		// Token: 0x0400C51D RID: 50461
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C51E RID: 50462
		private Action<DialogueClass> action_0;

		// Token: 0x0400C51F RID: 50463
		private Action<DialogueClass, DialogueView> action_1;

		// Token: 0x0400C520 RID: 50464
		private Action<DialogueClass> action_2;

		// Token: 0x02003798 RID: 14232
		public enum EDialogType
		{
			// Token: 0x0401212A RID: 74026
			None,
			// Token: 0x0401212B RID: 74027
			Trader,
			// Token: 0x0401212C RID: 74028
			User
		}

		// Token: 0x02003799 RID: 14233
		[CompilerGenerated]
		[Serializable]
		public class Class3377
		{
			// Token: 0x06015558 RID: 87384 RVA: 0x002600E1 File Offset: 0x0025E2E1
			public Enum method_0(GClass3933 dialog)
			{
				return DialoguesContainer.EDialogType.None;
			}

			// Token: 0x0401212D RID: 74029
			public static readonly DialoguesContainer.Class3377 class3377_0 = new DialoguesContainer.Class3377();

			// Token: 0x0401212E RID: 74030
			public static LightScroller.GDelegate87<GClass3933, Enum> gdelegate87_0;
		}

		// Token: 0x0200379A RID: 14234
		[CompilerGenerated]
		public class Class3378
		{
			// Token: 0x0601555A RID: 87386 RVA: 0x002600F1 File Offset: 0x0025E2F1
			public void method_0()
			{
				this.dialoguesContainer_0._noDialogsPlaceholder.SetActive(!this.dialogsList.Any<GClass3933>());
			}

			// Token: 0x0601555B RID: 87387 RVA: 0x00260111 File Offset: 0x0025E311
			public DialogueView method_1(GClass3933 dialog)
			{
				return this.dialoguesContainer_0._cellViewPrefab;
			}

			// Token: 0x0601555C RID: 87388 RVA: 0x0026011E File Offset: 0x0025E31E
			public void method_2(GClass3933 item, DialogueView view)
			{
				view.Show(item, this.dialoguesContainer_0.toggleGroup_0);
			}

			// Token: 0x0401212F RID: 74031
			public DialoguesContainer dialoguesContainer_0;

			// Token: 0x04012130 RID: 74032
			public GClass1629<DialogueClass, GClass3933> dialogsList;
		}

		// Token: 0x0200379B RID: 14235
		[CompilerGenerated]
		public class Class3379
		{
			// Token: 0x0601555E RID: 87390 RVA: 0x0026013A File Offset: 0x0025E33A
			public void method_0(DialogueClass view, Vector2 pos)
			{
				this.dialoguesContainer_0._dialogueListContextMenu.Show<EDialogueInteractionButton>(pos, new GClass3784(this.dialoguesContainer_0.socialNetworkClass, this.dialoguesContainer_0._invitePlayersPanel, this.dialogue), null, null);
			}

			// Token: 0x0601555F RID: 87391 RVA: 0x00260170 File Offset: 0x0025E370
			public void method_1(Vector2 pos)
			{
				this.dialoguesContainer_0._channelContextMenu.Show<GClass3775.EEmptyEnum>(GClass3825.ScaledPosition(pos), new GClass3776(this.dialoguesContainer_0.socialNetworkClass), null, null);
			}

			// Token: 0x04012131 RID: 74033
			public DialoguesContainer dialoguesContainer_0;

			// Token: 0x04012132 RID: 74034
			public DialogueClass dialogue;
		}
	}
}
