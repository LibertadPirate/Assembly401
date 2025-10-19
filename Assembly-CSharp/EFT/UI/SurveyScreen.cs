using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E9B RID: 7835
	public class SurveyScreen : UIElement
	{
		// Token: 0x0600F1A2 RID: 61858 RVA: 0x005D80F4 File Offset: 0x005D62F4
		public void Show(GClass2366 surveyTemplate, ISession session, Action completeAction, Action showAction)
		{
			this.method_10();
			base.ShowGameObject();
			if (surveyTemplate == null)
			{
				this._noAvailableSurveyPage.ShowGameObject();
				return;
			}
			this.iSession = session;
			this.gclass2366_0 = surveyTemplate;
			this.action_0 = completeAction;
			this.int_0 = 0;
			this.int_1 = this.gclass2366_0.pageQuestionsPresenceData.Count + 2;
			this.method_0();
			this.method_1(this.int_0);
			if (showAction != null)
			{
				showAction();
			}
		}

		// Token: 0x0600F1A3 RID: 61859 RVA: 0x005D8170 File Offset: 0x005D6370
		public void method_0()
		{
			if (!this.dictionary_0.IsNullOrEmpty<KeyValuePair<int, GClass2372>>())
			{
				return;
			}
			foreach (GClass2367 gclass in this.gclass2366_0.questions)
			{
				GClass2372 value;
				switch (gclass.answerType)
				{
				case GClass2367.EAnswerType.SingleOption:
					value = new GClass2373(gclass);
					break;
				case GClass2367.EAnswerType.MultiOption:
					value = new GClass2374(gclass);
					break;
				case GClass2367.EAnswerType.Text:
					value = new GClass2375(gclass);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				this.dictionary_0.Add(gclass.id, value);
			}
		}

		// Token: 0x0600F1A4 RID: 61860 RVA: 0x005D81FC File Offset: 0x005D63FC
		public void method_1(int pageIndex)
		{
			this.method_9();
			if (this.gclass2366_0 == null)
			{
				return;
			}
			if (pageIndex == 0)
			{
				this.method_5();
			}
			else if (pageIndex < this.int_1 - 1)
			{
				this.method_4(pageIndex);
			}
			else
			{
				this.method_3();
			}
			this.int_0 = pageIndex;
			this.method_2();
		}

		// Token: 0x0600F1A5 RID: 61861 RVA: 0x005D824C File Offset: 0x005D644C
		public void method_2()
		{
			this.ginterface485_0.backwardButtonPressed += this.method_6;
			this.ginterface485_0.forwardButtonPressed += this.method_7;
			this.UI.AddDisposable(new Action(this.method_11));
		}

		// Token: 0x0600F1A6 RID: 61862 RVA: 0x005D82A0 File Offset: 0x005D64A0
		public void method_3()
		{
			this.method_8();
			this._farewellPage.Show(this.gclass2366_0.farewellPageData);
			this._farewellPage.forwardButtonPressed += this.action_0;
			this.UI.AddDisposable(new Action(this.method_12));
			this.ginterface485_0 = this._farewellPage;
		}

		// Token: 0x0600F1A7 RID: 61863 RVA: 0x005D8300 File Offset: 0x005D6500
		public void method_4(int pageIndex)
		{
			List<GClass2372> sortedQuestionsToShow = this.gclass2366_0.pageQuestionsPresenceData[pageIndex - 1].Select(new Func<int, GClass2372>(this.method_13)).OrderBy(new Func<GClass2372, int>(SurveyScreen.Class3020.class3020_0.method_0)).ToList<GClass2372>();
			GStruct286 data = new GStruct286(this.dictionary_0.Count, sortedQuestionsToShow, pageIndex + 1 == this.int_1 - 1);
			this._questionsPage.Show(data);
			this.ginterface485_0 = this._questionsPage;
		}

		// Token: 0x0600F1A8 RID: 61864 RVA: 0x0021A47C File Offset: 0x0021867C
		public void method_5()
		{
			this._welcomePage.Show(this.gclass2366_0.welcomePageData);
			this.ginterface485_0 = this._welcomePage;
		}

		// Token: 0x0600F1A9 RID: 61865 RVA: 0x0021A4A0 File Offset: 0x002186A0
		public void method_6()
		{
			this.method_1(this.int_0 - 1);
		}

		// Token: 0x0600F1AA RID: 61866 RVA: 0x0021A4B0 File Offset: 0x002186B0
		public void method_7()
		{
			this.method_1(this.int_0 + 1);
		}

		// Token: 0x0600F1AB RID: 61867 RVA: 0x005D8394 File Offset: 0x005D6594
		public void method_8()
		{
			List<QuestionAnswer> list = new List<QuestionAnswer>();
			foreach (KeyValuePair<int, GClass2372> keyValuePair in this.dictionary_0)
			{
				int num;
				GClass2372 gclass;
				keyValuePair.Deconstruct(out num, out gclass);
				int questionId = num;
				GClass2372 gclass2 = gclass;
				list.Add(new QuestionAnswer(questionId, gclass2.template.answerType, gclass2.SurveyAnswer));
			}
			SurveyAnswersData answerData = new SurveyAnswersData(this.gclass2366_0.id, list);
			this.iSession.SendSurveyResult(answerData);
			this.dictionary_0.Clear();
		}

		// Token: 0x0600F1AC RID: 61868 RVA: 0x005D8444 File Offset: 0x005D6644
		public void method_9()
		{
			if (this.ginterface485_0 == null)
			{
				return;
			}
			this.ginterface485_0.backwardButtonPressed -= this.method_6;
			this.ginterface485_0.forwardButtonPressed -= this.method_7;
			this.ginterface485_0.Close();
			this.ginterface485_0 = null;
		}

		// Token: 0x0600F1AD RID: 61869 RVA: 0x0021A4C0 File Offset: 0x002186C0
		public void method_10()
		{
			this._noAvailableSurveyPage.Close();
			this._welcomePage.Close();
			this._questionsPage.Close();
			this._farewellPage.Close();
		}

		// Token: 0x0600F1AE RID: 61870 RVA: 0x0021A4EE File Offset: 0x002186EE
		public override void Close()
		{
			base.Close();
			this.method_9();
			this.method_10();
			this.gclass2366_0 = null;
		}

		// Token: 0x0600F1B0 RID: 61872 RVA: 0x0021A51C File Offset: 0x0021871C
		[CompilerGenerated]
		public void method_11()
		{
			if (this.ginterface485_0 == null)
			{
				return;
			}
			this.ginterface485_0.backwardButtonPressed -= this.method_6;
			this.ginterface485_0.forwardButtonPressed -= this.method_7;
		}

		// Token: 0x0600F1B1 RID: 61873 RVA: 0x0021A555 File Offset: 0x00218755
		[CompilerGenerated]
		public void method_12()
		{
			this._farewellPage.forwardButtonPressed -= this.action_0;
		}

		// Token: 0x0600F1B2 RID: 61874 RVA: 0x0021A568 File Offset: 0x00218768
		[CompilerGenerated]
		public GClass2372 method_13(int questionId)
		{
			return this.dictionary_0[questionId];
		}

		// Token: 0x0400B845 RID: 47173
		private ISession iSession;

		// Token: 0x0400B846 RID: 47174
		private GClass2366 gclass2366_0;

		// Token: 0x0400B847 RID: 47175
		[SerializeField]
		private UIElement _noAvailableSurveyPage;

		// Token: 0x0400B848 RID: 47176
		[SerializeField]
		private SurveyWelcomePage _welcomePage;

		// Token: 0x0400B849 RID: 47177
		[SerializeField]
		private SurveyQuestionsPage _questionsPage;

		// Token: 0x0400B84A RID: 47178
		[SerializeField]
		private SurveyFarewellPage _farewellPage;

		// Token: 0x0400B84B RID: 47179
		private int int_0;

		// Token: 0x0400B84C RID: 47180
		private int int_1;

		// Token: 0x0400B84D RID: 47181
		private GInterface485 ginterface485_0;

		// Token: 0x0400B84E RID: 47182
		private Action action_0;

		// Token: 0x0400B84F RID: 47183
		private readonly Dictionary<int, GClass2372> dictionary_0 = new Dictionary<int, GClass2372>();

		// Token: 0x0200358F RID: 13711
		public class GClass3801 : GClass3800<SurveyScreen>
		{
			// Token: 0x06014F0A RID: 85770 RVA: 0x0025B545 File Offset: 0x00259745
			public GClass3801(SurveyScreen surveyScreen, GClass2366 survey, ISession session, Action showAction, Action completeAction) : base(surveyScreen)
			{
				this.ISession = session;
				this.Gclass2366_0 = survey;
				this.Action_0 = completeAction;
				this.Action_1 = showAction;
			}

			// Token: 0x06014F0B RID: 85771 RVA: 0x0025B56C File Offset: 0x0025976C
			public override void Show()
			{
				this.Gparam_0.Show(this.Gclass2366_0, this.ISession, this.Action_0, this.Action_1);
			}

			// Token: 0x04011A44 RID: 72260
			[NonSerialized]
			public ISession ISession;

			// Token: 0x04011A45 RID: 72261
			[NonSerialized]
			public GClass2366 Gclass2366_0;

			// Token: 0x04011A46 RID: 72262
			[NonSerialized]
			public Action Action_0;

			// Token: 0x04011A47 RID: 72263
			[NonSerialized]
			public Action Action_1;
		}

		// Token: 0x02003590 RID: 13712
		[CompilerGenerated]
		[Serializable]
		public class Class3020
		{
			// Token: 0x06014F0E RID: 85774 RVA: 0x0025B5A5 File Offset: 0x002597A5
			public int method_0(GClass2372 question)
			{
				return question.template.id;
			}

			// Token: 0x04011A48 RID: 72264
			public static readonly SurveyScreen.Class3020 class3020_0 = new SurveyScreen.Class3020();

			// Token: 0x04011A49 RID: 72265
			public static Func<GClass2372, int> func_0;
		}
	}
}
