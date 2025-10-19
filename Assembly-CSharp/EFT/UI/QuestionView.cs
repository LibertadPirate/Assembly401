using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E7A RID: 7802
	public class QuestionView : UIElement
	{
		// Token: 0x0600F0C4 RID: 61636 RVA: 0x005D459C File Offset: 0x005D279C
		public void Show(GClass2372 baseSurveyQuestion)
		{
			this.SingleOptionAnswerView.HideGameObject();
			this.MultiOptionAnswerView.HideGameObject();
			this.TextAnswerView.HideGameObject();
			this._label.text = baseSurveyQuestion.template.titleLocaleKey.Localized(null);
			string hintLocaleKey = baseSurveyQuestion.template.hintLocaleKey;
			this._hintGameObject.SetActive(!hintLocaleKey.IsNullOrEmpty());
			this._subLabel.text = hintLocaleKey.Localized(null);
			GClass2373 gclass = baseSurveyQuestion as GClass2373;
			if (gclass == null)
			{
				GClass2374 gclass2 = baseSurveyQuestion as GClass2374;
				if (gclass2 == null)
				{
					GClass2375 gclass3 = baseSurveyQuestion as GClass2375;
					if (gclass3 == null)
					{
						throw new ArgumentOutOfRangeException();
					}
					this.TextAnswerView.Show(gclass3);
				}
				else
				{
					this.MultiOptionAnswerView.Show(gclass2);
				}
			}
			else
			{
				this.SingleOptionAnswerView.Show(gclass);
			}
			base.ShowGameObject();
		}

		// Token: 0x0600F0C5 RID: 61637 RVA: 0x002198AB File Offset: 0x00217AAB
		public override void Close()
		{
			this.SingleOptionAnswerView.Close();
			this.MultiOptionAnswerView.Close();
			this.TextAnswerView.Close();
			base.Close();
		}

		// Token: 0x0400B790 RID: 46992
		[SerializeField]
		private TMP_Text _label;

		// Token: 0x0400B791 RID: 46993
		[SerializeField]
		private TMP_Text _subLabel;

		// Token: 0x0400B792 RID: 46994
		[SerializeField]
		private GameObject _hintGameObject;

		// Token: 0x0400B793 RID: 46995
		[SerializeField]
		private SingleOptionAnswersContainerView SingleOptionAnswerView;

		// Token: 0x0400B794 RID: 46996
		[SerializeField]
		private MultiOptionAnswersContainerView MultiOptionAnswerView;

		// Token: 0x0400B795 RID: 46997
		[SerializeField]
		private TextAnswerView TextAnswerView;
	}
}
