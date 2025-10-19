using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E88 RID: 7816
	public class ExperienceSectionView : UIElement
	{
		// Token: 0x0600F11E RID: 61726 RVA: 0x005D65DC File Offset: 0x005D47DC
		public void Show(GClass3855 section)
		{
			base.ShowGameObject();
			this._caption.text = section.Name;
			this._value.text = section.Sum.ToThousandsString();
			if (this._icon != null && section.Icon != null)
			{
				this._icon.sprite = section.Icon;
			}
			this.UI.AddViewList<GStruct447, ExperienceArticleView>(section.Articles, this._articleTemplate, this._articlesContainer, new Action<GStruct447, ExperienceArticleView>(ExperienceSectionView.Class3006.class3006_0.method_0));
		}

		// Token: 0x0400B7DD RID: 47069
		[SerializeField]
		private CustomTextMeshProUGUI _caption;

		// Token: 0x0400B7DE RID: 47070
		[SerializeField]
		private CustomTextMeshProUGUI _value;

		// Token: 0x0400B7DF RID: 47071
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B7E0 RID: 47072
		[SerializeField]
		[Space]
		private Transform _articlesContainer;

		// Token: 0x0400B7E1 RID: 47073
		[SerializeField]
		private ExperienceArticleView _articleTemplate;

		// Token: 0x02003577 RID: 13687
		[CompilerGenerated]
		[Serializable]
		public class Class3006
		{
			// Token: 0x06014ED0 RID: 85712 RVA: 0x0025B2FE File Offset: 0x002594FE
			public void method_0(GStruct447 article, ExperienceArticleView view)
			{
				view.Show(article);
			}

			// Token: 0x04011A0A RID: 72202
			public static readonly ExperienceSectionView.Class3006 class3006_0 = new ExperienceSectionView.Class3006();

			// Token: 0x04011A0B RID: 72203
			public static Action<GStruct447, ExperienceArticleView> action_0;
		}
	}
}
