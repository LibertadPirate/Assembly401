using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.ProfileEditor.UI
{
	// Token: 0x0200153F RID: 5439
	public class ProfileButton : UIElement
	{
		// Token: 0x0600ACA9 RID: 44201 RVA: 0x005038B4 File Offset: 0x00501AB4
		public void Awake()
		{
			this._inventoryButton.OnClick.AddListener(new UnityAction(this.method_0));
			this._dressRoomButton.OnClick.AddListener(new UnityAction(this.method_1));
			this._dressRoomButton.SetRawText(string.Empty, 42);
		}

		// Token: 0x0600ACAA RID: 44202 RVA: 0x001EAC1E File Offset: 0x001E8E1E
		public void Show(string profileName, Action onInventoryClick, Action onDressRoomClick)
		{
			base.ShowGameObject();
			this._inventoryButton.SetRawText(profileName, 42);
			this.action_0 = onInventoryClick;
			this.action_1 = onDressRoomClick;
		}

		// Token: 0x0600ACAC RID: 44204 RVA: 0x001EAC4A File Offset: 0x001E8E4A
		[CompilerGenerated]
		public void method_0()
		{
			this.action_0();
		}

		// Token: 0x0600ACAD RID: 44205 RVA: 0x001EAC57 File Offset: 0x001E8E57
		[CompilerGenerated]
		public void method_1()
		{
			this.action_1();
		}

		// Token: 0x04008AE3 RID: 35555
		[SerializeField]
		private DefaultUIButton _inventoryButton;

		// Token: 0x04008AE4 RID: 35556
		[SerializeField]
		private DefaultUIButton _dressRoomButton;

		// Token: 0x04008AE5 RID: 35557
		private Action action_0;

		// Token: 0x04008AE6 RID: 35558
		private Action action_1;
	}
}
