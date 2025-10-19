using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E87 RID: 7815
	public class ExperienceArticleView : UIElement
	{
		// Token: 0x0600F11C RID: 61724 RVA: 0x00219DB7 File Offset: 0x00217FB7
		public void Show(GStruct447 article)
		{
			base.ShowGameObject();
			this._caption.text = article.Name;
			this._value.text = article.Value.ToThousandsString();
		}

		// Token: 0x0400B7DB RID: 47067
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B7DC RID: 47068
		[SerializeField]
		private CustomTextMeshProUGUI _value;
	}
}
