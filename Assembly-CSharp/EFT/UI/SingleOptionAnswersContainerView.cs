using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.UI
{
	// Token: 0x02001E8F RID: 7823
	public class SingleOptionAnswersContainerView : AnswersContainerView<GClass2373>
	{
		// Token: 0x0600F15E RID: 61790 RVA: 0x0021A0BB File Offset: 0x002182BB
		public override void Show(GClass2373 question)
		{
			base.Show(question);
			if (this._question.HasAnswer())
			{
				this._answerViews[this._question.answer.value.Value].MarkAsChosen(true);
			}
		}

		// Token: 0x0600F15F RID: 61791 RVA: 0x005D7758 File Offset: 0x005D5958
		public override void OnAnswerToggleValueChanged(AnswerRawView answerView)
		{
			if (!answerView.Toggle.isOn)
			{
				if (this._answerViews.All(new Func<AnswerRawView, bool>(SingleOptionAnswersContainerView.Class3012.class3012_0.method_0)))
				{
					answerView.MarkAsChosen(true);
				}
				else
				{
					answerView.MarkAsChosen(false);
				}
			}
			else
			{
				foreach (AnswerRawView answerRawView in this._answerViews)
				{
					if (answerRawView != answerView)
					{
						answerRawView.MarkAsChosen(false);
					}
					else
					{
						answerView.MarkAsChosen(true);
					}
				}
			}
			this.CollectAnswer();
		}

		// Token: 0x0600F160 RID: 61792 RVA: 0x005D7810 File Offset: 0x005D5A10
		public override void CollectAnswer()
		{
			if (this._question == null)
			{
				return;
			}
			for (int i = 0; i < this._answerViews.Count; i++)
			{
				if (this._answerViews[i].Toggle.isOn)
				{
					this._question.SetAnswer(i);
					return;
				}
			}
		}

		// Token: 0x02003585 RID: 13701
		[CompilerGenerated]
		[Serializable]
		public class Class3012
		{
			// Token: 0x06014EEB RID: 85739 RVA: 0x0025B42B File Offset: 0x0025962B
			public bool method_0(AnswerRawView a)
			{
				return !a.Toggle.isOn;
			}

			// Token: 0x04011A28 RID: 72232
			public static readonly SingleOptionAnswersContainerView.Class3012 class3012_0 = new SingleOptionAnswersContainerView.Class3012();

			// Token: 0x04011A29 RID: 72233
			public static Func<AnswerRawView, bool> func_0;
		}
	}
}
