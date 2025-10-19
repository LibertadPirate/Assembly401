using System;
using UnityEngine;

namespace EFT.UI.Tutorial
{
	// Token: 0x02001F8F RID: 8079
	public class KeyBindingView : MonoBehaviour
	{
		// Token: 0x0600F8ED RID: 63725 RVA: 0x005F2D94 File Offset: 0x005F0F94
		public void method_0(GClass3845 keyBinding)
		{
			this._keyBindingDescriptionText.text = keyBinding.String_0;
			foreach (GClass3844 key in keyBinding.Gclass3844_0)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._keyView.gameObject, this._keyCombinationContainer);
				gameObject.SetActive(true);
				gameObject.GetComponent<KeyView>().method_2(key);
			}
		}

		// Token: 0x0400BEDC RID: 48860
		[SerializeField]
		private Transform _keyCombinationContainer;

		// Token: 0x0400BEDD RID: 48861
		[SerializeField]
		private KeyView _keyView;

		// Token: 0x0400BEDE RID: 48862
		[SerializeField]
		private CustomTextMeshProUGUI _keyBindingDescriptionText;
	}
}
