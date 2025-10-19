using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x02002049 RID: 8265
	public class ChatFriendsPanel : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x06010140 RID: 65856 RVA: 0x00612610 File Offset: 0x00610810
		public void Awake()
		{
			this._captionPanel.AddComponent<UIDragComponent>().Init(base.RectTransform, true);
			this._friendsButton.onClick.AddListener(new UnityAction(this.method_2));
			this._requestsButton.onClick.AddListener(new UnityAction(this.method_3));
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			this._friendsInputField.onValueChanged.AddListener(new UnityAction<string>(this.method_4));
			this._friendsButton.onClick.Invoke();
		}

		// Token: 0x06010141 RID: 65857 RVA: 0x00226851 File Offset: 0x00224A51
		public void Show(SocialNetworkClass social)
		{
			base.ShowGameObject();
			this.method_1();
			this.socialNetworkClass = social;
			this._chatFriendsListPanel.Show(social);
			this._chatFriendsRequestsPanel.Show(social);
			this._chatMembersPanel.Show(social, social.SearchedFriendsList);
		}

		// Token: 0x06010142 RID: 65858 RVA: 0x006126B8 File Offset: 0x006108B8
		public void Update()
		{
			if (!this.bool_0)
			{
				return;
			}
			if (this._friendsInputField.HasError)
			{
				this.socialNetworkClass.SearchedFriendsList.Clear();
				this.method_0(false);
				return;
			}
			this.float_0 += Time.deltaTime;
			this.method_0(true);
			if (this.float_0 < 1f)
			{
				return;
			}
			this.bool_0 = false;
			this.socialNetworkClass.FindAccountByNickname(this._friendsInputField.text, new Action(this.method_5));
		}

		// Token: 0x06010143 RID: 65859 RVA: 0x00226890 File Offset: 0x00224A90
		public void method_0(bool status)
		{
			this._loader.SetActive(status);
			this._searchIcon.SetActive(!status);
		}

		// Token: 0x06010144 RID: 65860 RVA: 0x002268AD File Offset: 0x00224AAD
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.method_1();
		}

		// Token: 0x06010145 RID: 65861 RVA: 0x002268B5 File Offset: 0x00224AB5
		public void method_1()
		{
			base.transform.SetAsLastSibling();
		}

		// Token: 0x06010146 RID: 65862 RVA: 0x00612748 File Offset: 0x00610948
		public override void Close()
		{
			base.Close();
			if (this._chatFriendsListPanel.gameObject.activeSelf)
			{
				this._chatFriendsListPanel.Close();
			}
			if (this._chatFriendsRequestsPanel.gameObject.activeSelf)
			{
				this._chatFriendsRequestsPanel.Close();
			}
			if (this._chatMembersPanel.gameObject.activeSelf)
			{
				this._chatMembersPanel.Close();
			}
			this._friendsInputField.text = string.Empty;
			this.float_0 = 0f;
		}

		// Token: 0x06010148 RID: 65864 RVA: 0x002268CA File Offset: 0x00224ACA
		[CompilerGenerated]
		public void method_2()
		{
			this._friendsButton.UpdateStatus(true);
			this._requestsButton.UpdateStatus(false);
		}

		// Token: 0x06010149 RID: 65865 RVA: 0x002268E4 File Offset: 0x00224AE4
		[CompilerGenerated]
		public void method_3()
		{
			this._requestsButton.UpdateStatus(true);
			this._friendsButton.UpdateStatus(false);
		}

		// Token: 0x0601014A RID: 65866 RVA: 0x002268FE File Offset: 0x00224AFE
		[CompilerGenerated]
		public void method_4(string arg)
		{
			this.float_0 = 0f;
			this.bool_0 = true;
		}

		// Token: 0x0601014B RID: 65867 RVA: 0x00226912 File Offset: 0x00224B12
		[CompilerGenerated]
		public void method_5()
		{
			this.method_0(false);
		}

		// Token: 0x0400C54E RID: 50510
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400C54F RID: 50511
		[SerializeField]
		private FriendsListContentButton _friendsButton;

		// Token: 0x0400C550 RID: 50512
		[SerializeField]
		private FriendsListContentButton _requestsButton;

		// Token: 0x0400C551 RID: 50513
		[SerializeField]
		private ChatFriendsListPanel _chatFriendsListPanel;

		// Token: 0x0400C552 RID: 50514
		[SerializeField]
		private ChatFriendsRequestsPanel _chatFriendsRequestsPanel;

		// Token: 0x0400C553 RID: 50515
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400C554 RID: 50516
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400C555 RID: 50517
		[SerializeField]
		private GameObject _searchIcon;

		// Token: 0x0400C556 RID: 50518
		[SerializeField]
		private ValidationInputField _friendsInputField;

		// Token: 0x0400C557 RID: 50519
		[SerializeField]
		private ChatMembersPanel _chatMembersPanel;

		// Token: 0x0400C558 RID: 50520
		private const int int_0 = 1;

		// Token: 0x0400C559 RID: 50521
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C55A RID: 50522
		private bool bool_0;

		// Token: 0x0400C55B RID: 50523
		private float float_0;
	}
}
