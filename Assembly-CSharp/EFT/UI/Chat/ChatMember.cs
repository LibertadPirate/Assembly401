using System;
using ChatShared;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002041 RID: 8257
	public class ChatMember : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x060100E7 RID: 65767 RVA: 0x00610B04 File Offset: 0x0060ED04
		public void Show(UpdatableChatMember member, UpdatableChatMember playerMember, bool active, Action<Vector2> onClick)
		{
			base.ShowGameObject();
			this.updatableChatMember_0 = member;
			this.action_0 = onClick;
			if (member.Info == null)
			{
				this._playerNameLabel.text = ">ERROR";
			}
			else
			{
				this._playerNameLabel.text = member.LocalizedNickname + " [" + member.Info.Level.ToString() + "]";
				if (member.Id == playerMember.Id)
				{
					this._playerNameLabel.text = "<b> " + this._playerNameLabel.text + " </b>";
				}
				UpdatableChatMember.UpdatableChatMemberInfo info = member.Info;
				this._specialIcon.Show(info.SelectedMemberCategory, null, true, info.PrestigeLevel);
				this.method_0(member.Info.Banned);
				this.UI.AddDisposable(this.updatableChatMember_0.OnPlayerBanStatusChanged.Subscribe(new Action<bool>(this.method_0)));
			}
			this.UpdateIgnoreStatus();
			this.UI.BindEvent(member.OnIgnoreStatusChanged, new Action(this.UpdateIgnoreStatus));
			this._canvasGroup.SetUnlockStatus(active, true);
		}

		// Token: 0x060100E8 RID: 65768 RVA: 0x00226307 File Offset: 0x00224507
		public void MarkAsChosen(bool state)
		{
			this.bool_0 = state;
			this._backgroundImage.color = (state ? this._chosenImageColor : this._defaultImageColor);
		}

		// Token: 0x060100E9 RID: 65769 RVA: 0x0022632C File Offset: 0x0022452C
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._backgroundImage.color = (this.bool_0 ? this._chosenHoverImageColor : this._hoveredImageColor);
		}

		// Token: 0x060100EA RID: 65770 RVA: 0x0022634F File Offset: 0x0022454F
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._backgroundImage.color = (this.bool_0 ? this._chosenImageColor : this._defaultImageColor);
		}

		// Token: 0x060100EB RID: 65771 RVA: 0x00226372 File Offset: 0x00224572
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.action_0(eventData.position);
		}

		// Token: 0x060100EC RID: 65772 RVA: 0x00226385 File Offset: 0x00224585
		public void UpdateIgnoreStatus()
		{
			this._muteIcon.SetActive(this.updatableChatMember_0.Info.Ignored);
		}

		// Token: 0x060100ED RID: 65773 RVA: 0x002263A2 File Offset: 0x002245A2
		public void method_0(bool value)
		{
			if (this._banIcon != null)
			{
				this._banIcon.SetActive(value);
			}
		}

		// Token: 0x0400C4CB RID: 50379
		[SerializeField]
		private TextMeshProUGUI _playerNameLabel;

		// Token: 0x0400C4CC RID: 50380
		[SerializeField]
		private ChatSpecialIcon _specialIcon;

		// Token: 0x0400C4CD RID: 50381
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C4CE RID: 50382
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C4CF RID: 50383
		[SerializeField]
		private GameObject _muteIcon;

		// Token: 0x0400C4D0 RID: 50384
		[SerializeField]
		private GameObject _banIcon;

		// Token: 0x0400C4D1 RID: 50385
		[SerializeField]
		private Color _defaultImageColor;

		// Token: 0x0400C4D2 RID: 50386
		[SerializeField]
		private Color _hoveredImageColor;

		// Token: 0x0400C4D3 RID: 50387
		[SerializeField]
		private Color _chosenHoverImageColor;

		// Token: 0x0400C4D4 RID: 50388
		[SerializeField]
		private Color _chosenImageColor;

		// Token: 0x0400C4D5 RID: 50389
		private UpdatableChatMember updatableChatMember_0;

		// Token: 0x0400C4D6 RID: 50390
		private Action<Vector2> action_0;

		// Token: 0x0400C4D7 RID: 50391
		private bool bool_0;
	}
}
