using System;
using UnityEngine;

namespace EFT.UI.Chat
{
	// Token: 0x0200203F RID: 8255
	public class ChatFriendsListElement : UIElement
	{
		// Token: 0x060100DF RID: 65759 RVA: 0x002262C9 File Offset: 0x002244C9
		public void Show(string nickname)
		{
			this._nicknameLabel.text = nickname;
		}

		// Token: 0x0400C4C2 RID: 50370
		[SerializeField]
		private CustomTextMeshProUGUI _nicknameLabel;
	}
}
