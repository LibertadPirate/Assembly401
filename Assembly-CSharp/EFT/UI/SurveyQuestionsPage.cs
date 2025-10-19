using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E9A RID: 7834
	public class SurveyQuestionsPage : SurveyPage<GStruct286>
	{
		// Token: 0x0600F19C RID: 61852 RVA: 0x005D7EA4 File Offset: 0x005D60A4
		public override void Show(GStruct286 data)
		{
			this.list_1 = data.sortedQuestionsToShow;
			this._forwardButton.SetHeaderText(data.isLastPage ? "SEND" : "CONTINUE");
			this.method_2();
			for (int i = 0; i < this.list_1.Count; i++)
			{
				SurveyQuestionsPage.Class3019 @class = new SurveyQuestionsPage.Class3019();
				@class.surveyQuestionsPage_0 = this;
				@class.question = this.list_1[i];
				QuestionView questionView;
				if (!this.list_0.IsNullOrEmpty<QuestionView>() && i < this.list_0.Count)
				{
					questionView = this.list_0[i];
				}
				else
				{
					questionView = UnityEngine.Object.Instantiate<QuestionView>(this._questionViewTemplate, this._questionsRoot);
				}
				questionView.Show(@class.question);
				if (!this.list_0.Contains(questionView))
				{
					this.list_0.Add(questionView);
				}
				@class.question.answerChanged += this.method_2;
				this.UI.AddDisposable(new Action(@class.method_0));
			}
			base.ShowGameObject();
			this._scrollbar.value = 1f;
			GClass3825.OnResolutionChanged += this.method_3;
			this.UI.AddDisposable(new Action(this.method_4));
			this.method_3();
		}

		// Token: 0x0600F19D RID: 61853 RVA: 0x005D7FF4 File Offset: 0x005D61F4
		public void method_2()
		{
			bool flag = this.list_1.Any(new Func<GClass2372, bool>(SurveyQuestionsPage.Class3018.class3018_0.method_0));
			this._sendButtonBlocker.SetBlock(flag, "Survey/HasUncompletedQuestions".Localized(null));
			this._forwardButton.Interactable = !flag;
		}

		// Token: 0x0600F19E RID: 61854 RVA: 0x005D8054 File Offset: 0x005D6254
		public void method_3()
		{
			if (this._questionsContent != null && this._questionsViewport != null)
			{
				this._questionsContent.minHeight = this._questionsViewport.rect.height;
			}
		}

		// Token: 0x0600F19F RID: 61855 RVA: 0x005D809C File Offset: 0x005D629C
		public override void Close()
		{
			base.Close();
			foreach (QuestionView questionView in this.list_0)
			{
				questionView.Close();
			}
		}

		// Token: 0x0600F1A1 RID: 61857 RVA: 0x0021A469 File Offset: 0x00218669
		[CompilerGenerated]
		public void method_4()
		{
			GClass3825.OnResolutionChanged -= this.method_3;
		}

		// Token: 0x0400B83D RID: 47165
		[SerializeField]
		private QuestionView _questionViewTemplate;

		// Token: 0x0400B83E RID: 47166
		[SerializeField]
		private Transform _questionsRoot;

		// Token: 0x0400B83F RID: 47167
		[SerializeField]
		private RectTransform _questionsViewport;

		// Token: 0x0400B840 RID: 47168
		[SerializeField]
		private LayoutElement _questionsContent;

		// Token: 0x0400B841 RID: 47169
		[SerializeField]
		private Scrollbar _scrollbar;

		// Token: 0x0400B842 RID: 47170
		[SerializeField]
		private UiElementBlocker _sendButtonBlocker;

		// Token: 0x0400B843 RID: 47171
		private readonly List<QuestionView> list_0 = new List<QuestionView>();

		// Token: 0x0400B844 RID: 47172
		private List<GClass2372> list_1;

		// Token: 0x0200358D RID: 13709
		[CompilerGenerated]
		[Serializable]
		public class Class3018
		{
			// Token: 0x06014F07 RID: 85767 RVA: 0x0025B514 File Offset: 0x00259714
			public bool method_0(GClass2372 q)
			{
				return !q.HasAnswer();
			}

			// Token: 0x04011A40 RID: 72256
			public static readonly SurveyQuestionsPage.Class3018 class3018_0 = new SurveyQuestionsPage.Class3018();

			// Token: 0x04011A41 RID: 72257
			public static Func<GClass2372, bool> func_0;
		}

		// Token: 0x0200358E RID: 13710
		[CompilerGenerated]
		public class Class3019
		{
			// Token: 0x06014F09 RID: 85769 RVA: 0x0025B527 File Offset: 0x00259727
			public void method_0()
			{
				this.question.answerChanged -= this.surveyQuestionsPage_0.method_2;
			}

			// Token: 0x04011A42 RID: 72258
			public GClass2372 question;

			// Token: 0x04011A43 RID: 72259
			public SurveyQuestionsPage surveyQuestionsPage_0;
		}
	}
}
