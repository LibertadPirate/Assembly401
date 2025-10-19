using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001D79 RID: 7545
	public abstract class AnswersContainerView<TBaseSurveyQuestion> : UIElement where TBaseSurveyQuestion : GClass2372
	{
		// Token: 0x0600E6E8 RID: 59112 RVA: 0x005AE440 File Offset: 0x005AC640
		public virtual void Show(TBaseSurveyQuestion question)
		{
			this.method_0();
			this._question = question;
			GClass2368[] answers = this._question.template.answers;
			if (answers.IsNullOrEmpty<GClass2368>())
			{
				Debug.LogError("There is no answers for question!");
				return;
			}
			for (int i = 0; i < answers.Length; i++)
			{
				AnswersContainerView<TBaseSurveyQuestion>.Class2754 @class = new AnswersContainerView<TBaseSurveyQuestion>.Class2754();
				@class.answersContainerView_0 = this;
				GClass2368 gclass = answers[i];
				if (!this._answerViews.IsNullOrEmpty<AnswerRawView>() && i < this._answerViews.Count)
				{
					@class.answerView = this._answerViews[i];
				}
				else
				{
					@class.answerView = UnityEngine.Object.Instantiate<AnswerRawView>(this._answerRawTemplate, base.transform);
				}
				@class.answerView.Show(gclass.localeKey);
				@class.answerView.MarkAsChosen(false);
				@class.answerView.Toggle.onValueChanged.AddListener(new UnityAction<bool>(@class.method_0));
				this.UI.AddDisposable(new Action(@class.method_1));
				if (!this._answerViews.Contains(@class.answerView))
				{
					this._answerViews.Add(@class.answerView);
				}
			}
			base.ShowGameObject();
		}

		// Token: 0x0600E6E9 RID: 59113 RVA: 0x00211BA1 File Offset: 0x0020FDA1
		public virtual void OnAnswerToggleValueChanged(AnswerRawView answerView)
		{
		}

		// Token: 0x0600E6EA RID: 59114 RVA: 0x005AE570 File Offset: 0x005AC770
		public void method_0()
		{
			foreach (AnswerRawView answerRawView in this._answerViews)
			{
				answerRawView.MarkAsChosen(false);
				answerRawView.HideGameObject();
			}
		}

		// Token: 0x0600E6EB RID: 59115
		public abstract void CollectAnswer();

		// Token: 0x0600E6EC RID: 59116 RVA: 0x00211BA3 File Offset: 0x0020FDA3
		public override void Close()
		{
			this.CollectAnswer();
			this._question = default(TBaseSurveyQuestion);
			base.Close();
		}

		// Token: 0x0600E6ED RID: 59117 RVA: 0x00211BBD File Offset: 0x0020FDBD
		public AnswersContainerView()
		{
		}

		// Token: 0x0400AED0 RID: 44752
		[SerializeField]
		protected AnswerRawView _answerRawTemplate;

		// Token: 0x0400AED1 RID: 44753
		[SerializeField]
		protected List<AnswerRawView> _answerViews;

		// Token: 0x0400AED2 RID: 44754
		protected TBaseSurveyQuestion _question;

		// Token: 0x020033C3 RID: 13251
		[CompilerGenerated]
		public class Class2754
		{
			// Token: 0x06014957 RID: 84311 RVA: 0x002577AC File Offset: 0x002559AC
			public void method_0(bool isOn)
			{
				this.answersContainerView_0.OnAnswerToggleValueChanged(this.answerView);
			}

			// Token: 0x06014958 RID: 84312 RVA: 0x006F3468 File Offset: 0x006F1668
			public void method_1()
			{
				UnityEvent<bool> onValueChanged = this.answerView.Toggle.onValueChanged;
				UnityAction<bool> call;
				if ((call = this.unityAction_0) == null)
				{
					call = (this.unityAction_0 = new UnityAction<bool>(this.method_2));
				}
				onValueChanged.RemoveListener(call);
			}

			// Token: 0x06014959 RID: 84313 RVA: 0x002577BF File Offset: 0x002559BF
			public void method_2(bool isOn)
			{
				this.answersContainerView_0.OnAnswerToggleValueChanged(this.answerView);
			}

			// Token: 0x040113FC RID: 70652
			public AnswerRawView answerView;

			// Token: 0x040113FD RID: 70653
			public AnswersContainerView<T> answersContainerView_0;

			// Token: 0x040113FE RID: 70654
			public UnityAction<bool> unityAction_0;
		}
	}
}
