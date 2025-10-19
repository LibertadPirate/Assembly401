using System;
using UnityEngine;

namespace EFT.UI.Tutorial
{
	// Token: 0x02001F8E RID: 8078
	public class KeyBindingBannerView : MonoBehaviour
	{
		// Token: 0x0600F8EB RID: 63723 RVA: 0x005F2D24 File Offset: 0x005F0F24
		public void method_0(GClass3845[] keyBindings)
		{
			Transform transform = this.VerticalLayoutTransform;
			for (int i = 0; i < keyBindings.Length; i++)
			{
				if (i % this.int_0 == 0)
				{
					transform = UnityEngine.Object.Instantiate<Transform>(this.VerticalLayoutTransform, base.transform);
					transform.gameObject.SetActive(true);
				}
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._keyBindingView.gameObject, transform);
				gameObject.SetActive(true);
				gameObject.GetComponent<KeyBindingView>().method_0(keyBindings[i]);
			}
		}

		// Token: 0x0400BED9 RID: 48857
		public Transform VerticalLayoutTransform;

		// Token: 0x0400BEDA RID: 48858
		[SerializeField]
		private KeyBindingView _keyBindingView;

		// Token: 0x0400BEDB RID: 48859
		private readonly int int_0 = 4;
	}
}
