using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E61 RID: 7777
	[UsedImplicitly]
	public class NewsHubScreen : EftScreen<NewsHubScreen.GClass3882, NewsHubScreen>
	{
		// Token: 0x0600EFD4 RID: 61396 RVA: 0x005D15D0 File Offset: 0x005CF7D0
		public void Awake()
		{
			this.dictionary_0 = new Dictionary<NewsHubScreen.ENewsHubTab, Tab>
			{
				{
					NewsHubScreen.ENewsHubTab.Questionnaire,
					this._surveyTab
				},
				{
					NewsHubScreen.ENewsHubTab.News,
					this._newsTab
				}
			};
			this.gclass3808_0 = new GClass3808(this.dictionary_0.Values.ToArray<Tab>(), this._surveyTab, true);
			this._backButton.OnClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x0600EFD5 RID: 61397 RVA: 0x00218D1C File Offset: 0x00216F1C
		public override void Show(NewsHubScreen.GClass3882 controller)
		{
			this.Show(controller.newsHub, controller.session);
		}

		// Token: 0x0600EFD6 RID: 61398 RVA: 0x005D1640 File Offset: 0x005CF840
		public void Show(NewsHubClass newsHub, ISession session)
		{
			this.newsHubClass = newsHub;
			this.iSession = session;
			this.UI.Dispose();
			this.newsHubClass.UpdateCurrentLocale();
			this.ShowGameObject(false);
			this._surveyTab.Init(new SurveyScreen.GClass3801(this.SurveyScreen, this.newsHubClass.GetSurveyTemplate(), this.iSession, new Action(this.method_4), new Action(this.method_5)));
			this.gclass3808_0.Show(this._surveyTab, true);
		}

		// Token: 0x0600EFD7 RID: 61399 RVA: 0x00218D30 File Offset: 0x00216F30
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.ToggleInventory))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EFD8 RID: 61400 RVA: 0x00218D66 File Offset: 0x00216F66
		public override void Close()
		{
			GClass3808 gclass = this.gclass3808_0;
			if (gclass != null)
			{
				gclass.TryHide().HandleExceptions();
			}
			base.Close();
			this.iSession = null;
		}

		// Token: 0x0600EFDA RID: 61402 RVA: 0x00218D93 File Offset: 0x00216F93
		[CompilerGenerated]
		public void method_3()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600EFDB RID: 61403 RVA: 0x00218DA0 File Offset: 0x00216FA0
		[CompilerGenerated]
		public void method_4()
		{
			this.newsHubClass.OnSurveyViewed();
		}

		// Token: 0x0600EFDC RID: 61404 RVA: 0x00218DAD File Offset: 0x00216FAD
		[CompilerGenerated]
		public void method_5()
		{
			this.newsHubClass.OnSurveyCompleted();
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400B6AE RID: 46766
		[SerializeField]
		private Tab _surveyTab;

		// Token: 0x0400B6AF RID: 46767
		[SerializeField]
		private Tab _newsTab;

		// Token: 0x0400B6B0 RID: 46768
		[SerializeField]
		private SurveyScreen SurveyScreen;

		// Token: 0x0400B6B1 RID: 46769
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B6B2 RID: 46770
		private GClass3808 gclass3808_0;

		// Token: 0x0400B6B3 RID: 46771
		private Dictionary<NewsHubScreen.ENewsHubTab, Tab> dictionary_0;

		// Token: 0x0400B6B4 RID: 46772
		private NewsHubClass newsHubClass;

		// Token: 0x0400B6B5 RID: 46773
		private ISession iSession;

		// Token: 0x02003540 RID: 13632
		public enum ENewsHubTab
		{
			// Token: 0x04011952 RID: 72018
			Questionnaire,
			// Token: 0x04011953 RID: 72019
			News,
			// Token: 0x04011954 RID: 72020
			Events
		}

		// Token: 0x02003541 RID: 13633
		public class GClass3882 : CurrentScreenSingletonClass.GClass3861<NewsHubScreen.GClass3882, NewsHubScreen>
		{
			// Token: 0x1700343D RID: 13373
			// (get) Token: 0x06014E26 RID: 85542 RVA: 0x0025AC97 File Offset: 0x00258E97
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.NewsHub;
				}
			}

			// Token: 0x1700343E RID: 13374
			// (get) Token: 0x06014E27 RID: 85543 RVA: 0x0025AC9B File Offset: 0x00258E9B
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x1700343F RID: 13375
			// (get) Token: 0x06014E28 RID: 85544 RVA: 0x0025AC9E File Offset: 0x00258E9E
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x06014E29 RID: 85545 RVA: 0x0025ACA1 File Offset: 0x00258EA1
			public GClass3882(NewsHubClass newsHub, ISession session)
			{
				this.session = session;
				this.newsHub = newsHub;
			}

			// Token: 0x04011955 RID: 72021
			public readonly ISession session;

			// Token: 0x04011956 RID: 72022
			public NewsHubClass newsHub;
		}
	}
}
