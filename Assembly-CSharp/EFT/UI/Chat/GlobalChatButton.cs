using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Chat
{
	// Token: 0x0200204D RID: 8269
	public class GlobalChatButton : UIElement
	{
		// Token: 0x06010159 RID: 65881 RVA: 0x002269D2 File Offset: 0x00224BD2
		public void Awake()
		{
			this._runChatClientButton.onClick.AddListener(new UnityAction(this.method_3));
			this.method_2();
		}

		// Token: 0x0601015A RID: 65882 RVA: 0x002269F6 File Offset: 0x00224BF6
		public void Show(SocialNetworkClass social)
		{
			this.socialNetworkClass = social;
			this._runChatClientButton.interactable = true;
			base.ShowGameObject();
		}

		// Token: 0x0601015B RID: 65883 RVA: 0x00226A11 File Offset: 0x00224C11
		public IEnumerator method_0()
		{
			GlobalChatButton.Class3385 @class = new GlobalChatButton.Class3385(0);
			@class.globalChatButton_0 = this;
			return @class;
		}

		// Token: 0x0601015C RID: 65884 RVA: 0x00226A20 File Offset: 0x00224C20
		public void method_1()
		{
			this._runChatClientLabel.text = "DISCONNECT FROM GLOBAL CHAT".Localized(null);
			this._runChatClientImage.color = this._disconnectColor;
			this.bool_0 = true;
		}

		// Token: 0x0601015D RID: 65885 RVA: 0x00226A50 File Offset: 0x00224C50
		public void method_2()
		{
			this._runChatClientLabel.text = "CONNECT TO GLOBAL CHAT".Localized(null);
			this._runChatClientImage.color = this._connectColor;
			this.bool_0 = false;
		}

		// Token: 0x0601015E RID: 65886 RVA: 0x00226A80 File Offset: 0x00224C80
		public override void Close()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			base.Close();
		}

		// Token: 0x06010160 RID: 65888 RVA: 0x00226AAB File Offset: 0x00224CAB
		[CompilerGenerated]
		public void method_3()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = base.StartCoroutine(this.method_0());
			if (!this.bool_0)
			{
				this.method_1();
				return;
			}
			this.method_2();
		}

		// Token: 0x0400C572 RID: 50546
		[SerializeField]
		private Button _runChatClientButton;

		// Token: 0x0400C573 RID: 50547
		[SerializeField]
		private CustomTextMeshProUGUI _runChatClientLabel;

		// Token: 0x0400C574 RID: 50548
		[SerializeField]
		private Image _runChatClientImage;

		// Token: 0x0400C575 RID: 50549
		[SerializeField]
		private Color _connectColor;

		// Token: 0x0400C576 RID: 50550
		[SerializeField]
		private Color _disconnectColor;

		// Token: 0x0400C577 RID: 50551
		private const int int_0 = 5;

		// Token: 0x0400C578 RID: 50552
		private bool bool_0;

		// Token: 0x0400C579 RID: 50553
		private SocialNetworkClass socialNetworkClass;

		// Token: 0x0400C57A RID: 50554
		private Coroutine coroutine_0;
	}
}
