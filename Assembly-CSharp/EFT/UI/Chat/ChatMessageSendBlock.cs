using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ChatShared;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002043 RID: 8259
	public class ChatMessageSendBlock : UIElement
	{
		// Token: 0x060100F2 RID: 65778 RVA: 0x002263CE File Offset: 0x002245CE
		public void Awake()
		{
			this._receiveAllButton.OnClick.AddListener(new UnityAction(this.method_6));
			this.method_1();
		}

		// Token: 0x060100F3 RID: 65779 RVA: 0x00610D00 File Offset: 0x0060EF00
		public void Show(SocialNetworkClass social, DialogueClass dialogue, Action onTransferAll)
		{
			this.UI.Dispose();
			this.socialNetworkClass = social;
			this.dialogueClass = dialogue;
			this.float_0 = 0f;
			this.UI.AddDisposable(social.OnLastMessageUpdatedGlobal.Subscribe(new Action<KeyValuePair<DialogueClass, ChatMessageClass>>(this.method_4)));
			if (social.SelectedDialogue != this.dialogueClass)
			{
				return;
			}
			if (this.dialogueClass.Type == EMessageType.GlobalChat)
			{
				this._messageSendBlockPanel.SetActive(false);
				this._enterMessagePanel.SetActive(true);
				return;
			}
			this.action_0 = onTransferAll;
			this.UI.AddDisposable(this.dialogueClass.ChatMessages.ItemsChanged.Bind(new Action(this.method_2)));
			this.UI.AddDisposable(this.dialogueClass.OnDialogueAttachmentsChanged.Subscribe(new Action(this.method_2)));
			this.method_3();
			this.dialogueClass.Profile.OnIgnoreStatusChanged.Bind(new Action(this.method_3));
		}

		// Token: 0x060100F4 RID: 65780 RVA: 0x002263F2 File Offset: 0x002245F2
		public void CloseMessageSendBlock(DialogueClass dialogue)
		{
			if (dialogue != null && this.dialogueClass != dialogue)
			{
				return;
			}
			this._messageSendBlockPanel.SetActive(false);
			this._enterMessagePanel.SetActive(false);
			this.method_1();
		}

		// Token: 0x060100F5 RID: 65781 RVA: 0x0022641F File Offset: 0x0022461F
		public void method_0()
		{
			base.enabled = true;
			this._backgroundImage.enabled = true;
		}

		// Token: 0x060100F6 RID: 65782 RVA: 0x00226434 File Offset: 0x00224634
		public void method_1()
		{
			base.enabled = false;
			this._backgroundImage.enabled = false;
		}

		// Token: 0x060100F7 RID: 65783 RVA: 0x00610E0C File Offset: 0x0060F00C
		public void method_2()
		{
			bool anyRewardMessage = this.dialogueClass.AnyRewardMessage;
			this._receiveAllButton.gameObject.SetActive(anyRewardMessage);
			if (anyRewardMessage)
			{
				ChatMessageClass message = this.dialogueClass.ChatMessages.Where(new Func<ChatMessageClass, bool>(ChatMessageSendBlock.Class3375.class3375_0.method_0)).OrderByDescending(new Func<ChatMessageClass, DateTime>(ChatMessageSendBlock.Class3375.class3375_0.method_1)).FirstOrDefault<ChatMessageClass>();
				this.method_5(message);
				this.method_0();
				return;
			}
			this.method_1();
		}

		// Token: 0x060100F8 RID: 65784 RVA: 0x00610EA8 File Offset: 0x0060F0A8
		public void method_3()
		{
			string id;
			bool flag = this.dialogueClass.CanSendMessage(this.socialNetworkClass, out id);
			this._messageSendBlockPanel.SetActive(!flag);
			this._enterMessagePanel.SetActive(flag);
			if (!flag)
			{
				this._messageBlockLabel.text = id.Localized(null);
			}
		}

		// Token: 0x060100F9 RID: 65785 RVA: 0x00610EFC File Offset: 0x0060F0FC
		public void method_4(KeyValuePair<DialogueClass, ChatMessageClass> dialogue)
		{
			KeyValuePair<DialogueClass, ChatMessageClass> keyValuePair = dialogue;
			DialogueClass dialogueClass;
			ChatMessageClass chatMessageClass;
			keyValuePair.Deconstruct(out dialogueClass, out chatMessageClass);
			DialogueClass dialogueClass2 = dialogueClass;
			ChatMessageClass chatMessageClass2 = chatMessageClass;
			if (dialogueClass2 != this.dialogueClass)
			{
				return;
			}
			if (!chatMessageClass2.DisplayRewardStatus)
			{
				return;
			}
			this.method_5(chatMessageClass2);
			if (!base.enabled)
			{
				this.method_0();
			}
			if (this._receiveAllButton.gameObject.activeSelf)
			{
				return;
			}
			this._receiveAllButton.gameObject.SetActive(true);
		}

		// Token: 0x060100FA RID: 65786 RVA: 0x00610F64 File Offset: 0x0060F164
		public void method_5([CanBeNull] ChatMessageClass message)
		{
			float num = Time.time + 1f;
			if (message != null)
			{
				float num2 = (float)(message.UtcDateTime.AddSeconds((double)message.MaxStorageTime) - EFTDateTimeClass.UtcNow).TotalSeconds + 1f;
				num = Time.time + num2;
			}
			if (num > this.float_0)
			{
				this.float_0 = num;
			}
		}

		// Token: 0x060100FB RID: 65787 RVA: 0x00610FC4 File Offset: 0x0060F1C4
		public void Update()
		{
			if (Time.time < this.float_0)
			{
				return;
			}
			if (this.dialogueClass != null && this.dialogueClass.AnyRewardMessage)
			{
				this.float_0 = Time.time + 1f;
			}
			else
			{
				this.method_1();
				if (this._receiveAllButton != null)
				{
					this._receiveAllButton.gameObject.SetActive(false);
					return;
				}
			}
		}

		// Token: 0x060100FD RID: 65789 RVA: 0x00226451 File Offset: 0x00224651
		[CompilerGenerated]
		public void method_6()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400C4DE RID: 50398
		[SerializeField]
		private DefaultUIButton _receiveAllButton;

		// Token: 0x0400C4DF RID: 50399
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C4E0 RID: 50400
		[SerializeField]
		private GameObject _enterMessagePanel;

		// Token: 0x0400C4E1 RID: 50401
		[SerializeField]
		private GameObject _messageSendBlockPanel;

		// Token: 0x0400C4E2 RID: 50402
		[SerializeField]
		private CustomTextMeshProUGUI _messageBlockLabel;

		// Token: 0x0400C4E3 RID: 50403
		private DialogueClass dialogueClass;

		// Token: 0x0400C4E4 RID: 50404
		private Action action_0;

		// Token: 0x0400C4E5 RID: 50405
		private float float_0;

		// Token: 0x0400C4E6 RID: 50406
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x02003794 RID: 14228
		[CompilerGenerated]
		[Serializable]
		public class Class3375
		{
			// Token: 0x06015545 RID: 87365 RVA: 0x0025FFF9 File Offset: 0x0025E1F9
			public bool method_0(ChatMessageClass message)
			{
				return message.DisplayRewardStatus;
			}

			// Token: 0x06015546 RID: 87366 RVA: 0x00260001 File Offset: 0x0025E201
			public DateTime method_1(ChatMessageClass message)
			{
				return message.UtcDateTime.AddSeconds((double)message.MaxStorageTime);
			}

			// Token: 0x04012107 RID: 73991
			public static readonly ChatMessageSendBlock.Class3375 class3375_0 = new ChatMessageSendBlock.Class3375();

			// Token: 0x04012108 RID: 73992
			public static Func<ChatMessageClass, bool> func_0;

			// Token: 0x04012109 RID: 73993
			public static Func<ChatMessageClass, DateTime> func_1;
		}
	}
}
