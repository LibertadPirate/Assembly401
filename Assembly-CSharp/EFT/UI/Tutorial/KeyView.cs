using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Tutorial
{
	// Token: 0x02001F90 RID: 8080
	public class KeyView : MonoBehaviour
	{
		// Token: 0x0600F8EF RID: 63727 RVA: 0x0022008F File Offset: 0x0021E28F
		public void method_0(Sprite imageSprite)
		{
			this._keyImage.sprite = imageSprite;
			this._keyImage.SetNativeSize();
		}

		// Token: 0x0600F8F0 RID: 63728 RVA: 0x002200A8 File Offset: 0x0021E2A8
		public void method_1(string text)
		{
			this._keyText.text = text;
		}

		// Token: 0x0600F8F1 RID: 63729 RVA: 0x002200B6 File Offset: 0x0021E2B6
		public void method_2(GClass3844 key)
		{
			this.method_0(key.Sprite_0);
			this.method_1(key.String_0);
		}

		// Token: 0x0400BEDF RID: 48863
		[SerializeField]
		private Image _keyImage;

		// Token: 0x0400BEE0 RID: 48864
		[SerializeField]
		private CustomTextMeshProUGUI _keyText;
	}
}
