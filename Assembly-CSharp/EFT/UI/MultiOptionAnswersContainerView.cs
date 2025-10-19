using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.UI
{
	// Token: 0x02001E60 RID: 7776
	public class MultiOptionAnswersContainerView : AnswersContainerView<GClass2374>
	{
		// Token: 0x0600EFD0 RID: 61392 RVA: 0x005D1340 File Offset: 0x005CF540
		public override void Show(GClass2374 question)
		{
			base.Show(question);
			if (this._question.HasAnswer())
			{
				using (List<int>.Enumerator enumerator = this._question.answer.value.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int index = enumerator.Current;
						this._answerViews[index].MarkAsChosen(true);
					}
					return;
				}
			}
			foreach (AnswerRawView answerRawView in this._answerViews)
			{
				answerRawView.SetInteractable(true);
			}
		}

		// Token: 0x0600EFD1 RID: 61393 RVA: 0x005D1400 File Offset: 0x005CF600
		public override void OnAnswerToggleValueChanged(AnswerRawView answerView)
		{
			int num = this._answerViews.Count(new Func<AnswerRawView, bool>(MultiOptionAnswersContainerView.Class2976.class2976_0.method_0));
			if (!answerView.Toggle.isOn)
			{
				if (this._answerViews.All(new Func<AnswerRawView, bool>(MultiOptionAnswersContainerView.Class2976.class2976_0.method_1)))
				{
					answerView.MarkAsChosen(true);
					goto IL_132;
				}
				answerView.MarkAsChosen(false);
				if (num >= this._question.template.answersLimit)
				{
					goto IL_132;
				}
				using (List<AnswerRawView>.Enumerator enumerator = this._answerViews.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						AnswerRawView answerRawView = enumerator.Current;
						answerRawView.SetInteractable(true);
					}
					goto IL_132;
				}
			}
			if (num >= this._question.template.answersLimit)
			{
				foreach (AnswerRawView answerRawView2 in this._answerViews.Where(new Func<AnswerRawView, bool>(MultiOptionAnswersContainerView.Class2976.class2976_0.method_2)))
				{
					answerRawView2.SetInteractable(false);
				}
			}
			answerView.MarkAsChosen(true);
			IL_132:
			this.CollectAnswer();
		}

		// Token: 0x0600EFD2 RID: 61394 RVA: 0x005D1564 File Offset: 0x005CF764
		public override void CollectAnswer()
		{
			if (this._question == null)
			{
				return;
			}
			this.list_0.Clear();
			for (int i = 0; i < this._answerViews.Count; i++)
			{
				if (this._answerViews[i].Toggle.isOn)
				{
					this.list_0.Add(i);
				}
			}
			this._question.SetAnswer(this.list_0);
		}

		// Token: 0x0400B6AD RID: 46765
		private List<int> list_0 = new List<int>();

		// Token: 0x0200353F RID: 13631
		[CompilerGenerated]
		[Serializable]
		public class Class2976
		{
			// Token: 0x06014E23 RID: 85539 RVA: 0x0025AC6A File Offset: 0x00258E6A
			public bool method_0(AnswerRawView v)
			{
				return v.Toggle.isOn;
			}

			// Token: 0x06014E24 RID: 85540 RVA: 0x0025AC77 File Offset: 0x00258E77
			public bool method_1(AnswerRawView a)
			{
				return !a.Toggle.isOn;
			}

			// Token: 0x06014E25 RID: 85541 RVA: 0x0025AC87 File Offset: 0x00258E87
			public bool method_2(AnswerRawView answerRawView)
			{
				return !answerRawView.Toggle.isOn;
			}

			// Token: 0x0401194D RID: 72013
			public static readonly MultiOptionAnswersContainerView.Class2976 class2976_0 = new MultiOptionAnswersContainerView.Class2976();

			// Token: 0x0401194E RID: 72014
			public static Func<AnswerRawView, bool> func_0;

			// Token: 0x0401194F RID: 72015
			public static Func<AnswerRawView, bool> func_1;

			// Token: 0x04011950 RID: 72016
			public static Func<AnswerRawView, bool> func_2;
		}
	}
}
