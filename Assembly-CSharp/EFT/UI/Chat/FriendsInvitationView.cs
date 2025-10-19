using System;
using ChatShared;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x0200204B RID: 8267
	public class FriendsInvitationView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x06010153 RID: 65875 RVA: 0x00612A30 File Offset: 0x00610C30
		public void Show(GClass1070 invitation, Action<GClass1070, Vector2> onClick)
		{
			base.ShowGameObject();
			this.gclass1070_0 = invitation;
			this.action_0 = onClick;
			this._playerNameLabel.text = invitation.Profile.LocalizedNickname;
			UpdatableChatMember.UpdatableChatMemberInfo info = invitation.Profile.Info;
			this._icon.Show(info.SelectedMemberCategory, null, true, info.PrestigeLevel);
			this._friendIcon.sprite = (invitation.InputInvitation ? this._inputInvitation : this._outputInvitation);
		}

		// Token: 0x06010154 RID: 65876 RVA: 0x00226978 File Offset: 0x00224B78
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._backgroundImage.color = this._selectedImageColor;
		}

		// Token: 0x06010155 RID: 65877 RVA: 0x0022698B File Offset: 0x00224B8B
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._backgroundImage.color = this._defaultImageColor;
		}

		// Token: 0x06010156 RID: 65878 RVA: 0x0022699E File Offset: 0x00224B9E
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.action_0(this.gclass1070_0, eventData.position);
		}

		// Token: 0x0400C565 RID: 50533
		[SerializeField]
		private TextMeshProUGUI _playerNameLabel;

		// Token: 0x0400C566 RID: 50534
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C567 RID: 50535
		[SerializeField]
		private Image _friendIcon;

		// Token: 0x0400C568 RID: 50536
		[SerializeField]
		private ChatSpecialIcon _icon;

		// Token: 0x0400C569 RID: 50537
		[SerializeField]
		private Sprite _inputInvitation;

		// Token: 0x0400C56A RID: 50538
		[SerializeField]
		private Sprite _outputInvitation;

		// Token: 0x0400C56B RID: 50539
		[SerializeField]
		private Color _defaultImageColor;

		// Token: 0x0400C56C RID: 50540
		[SerializeField]
		private Color _selectedImageColor;

		// Token: 0x0400C56D RID: 50541
		private GClass1070 gclass1070_0;

		// Token: 0x0400C56E RID: 50542
		private Action<GClass1070, Vector2> action_0;
	}
}
