using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02001230 RID: 4656
public class NewsHubClass
{
	// Token: 0x1400022C RID: 556
	// (add) Token: 0x060092E7 RID: 37607 RVA: 0x004B5F3C File Offset: 0x004B413C
	// (remove) Token: 0x060092E8 RID: 37608 RVA: 0x004B5F74 File Offset: 0x004B4174
	public event Action surveyViewed
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060092E9 RID: 37609 RVA: 0x001DA620 File Offset: 0x001D8820
	public NewsHubClass(ISession session)
	{
		this.ISession = session;
	}

	// Token: 0x060092EA RID: 37610 RVA: 0x004B5FAC File Offset: 0x004B41AC
	public Task Init()
	{
		NewsHubClass.Struct452 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.NewsHubClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<NewsHubClass.Struct452>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060092EB RID: 37611 RVA: 0x001DA62F File Offset: 0x001D882F
	public void OnSurveyViewed()
	{
		this.ISession.MarkSurveyAsViewed(this.Gclass2365_0.template.id);
		this.Gclass2365_0.template.isNew = false;
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060092EC RID: 37612 RVA: 0x001DA66D File Offset: 0x001D886D
	public void OnSurveyCompleted()
	{
		this.Gclass2365_0 = null;
	}

	// Token: 0x060092ED RID: 37613 RVA: 0x001DA676 File Offset: 0x001D8876
	public GClass2366 GetSurveyTemplate()
	{
		GClass2365 gclass2365_ = this.Gclass2365_0;
		if (gclass2365_ == null)
		{
			return null;
		}
		return gclass2365_.template;
	}

	// Token: 0x060092EE RID: 37614 RVA: 0x004B5FF0 File Offset: 0x004B41F0
	public void UpdateCurrentLocale()
	{
		if (this.Gclass2365_0 == null)
		{
			return;
		}
		string string_ = LocaleManagerClass.LocaleManagerClass.String_0;
		Dictionary<string, string> newLocale;
		if (!this.Gclass2365_0.localization.TryGetValue(string_, out newLocale) && !this.Gclass2365_0.localization.TryGetValue("en", out newLocale))
		{
			Debug.LogError("Unable to set locale. No default english locale found.");
			return;
		}
		LocaleManagerClass.LocaleManagerClass.UpdateLocales(string_, newLocale);
	}

	// Token: 0x060092EF RID: 37615 RVA: 0x004B6058 File Offset: 0x004B4258
	public void method_0()
	{
		GClass2366 template = new GClass2366
		{
			pageQuestionsPresenceData = new List<int[]>
			{
				new int[]
				{
					0,
					1,
					2
				}
			},
			questions = new GClass2367[]
			{
				new GClass2367
				{
					id = 0,
					titleLocaleKey = "Question/TitleText0",
					hintLocaleKey = "Question/HintText0",
					answerType = GClass2367.EAnswerType.SingleOption,
					answers = new GClass2368[]
					{
						new GClass2368
						{
							localeKey = "AnswerText00"
						},
						new GClass2368
						{
							localeKey = "AnswerText01"
						},
						new GClass2368
						{
							localeKey = "AnswerText02"
						},
						new GClass2368
						{
							localeKey = "AnswerText03"
						}
					}
				},
				new GClass2367
				{
					id = 1,
					titleLocaleKey = "Question/TitleText1",
					hintLocaleKey = "Question/HintText1",
					answerType = GClass2367.EAnswerType.MultiOption,
					answers = new GClass2368[]
					{
						new GClass2368
						{
							localeKey = "AnswerText10"
						},
						new GClass2368
						{
							localeKey = "AnswerText11"
						},
						new GClass2368
						{
							localeKey = "AnswerText12"
						},
						new GClass2368
						{
							localeKey = "AnswerText13"
						}
					},
					answersLimit = 3
				},
				new GClass2367
				{
					id = 2,
					titleLocaleKey = "Question/TitleText2",
					hintLocaleKey = "Question/HintText2",
					answerType = GClass2367.EAnswerType.Text,
					answersLimit = 1000
				}
			}
		};
		this.Gclass2365_0 = new GClass2365
		{
			template = template
		};
	}

	// Token: 0x04007A5A RID: 31322
	[NonSerialized]
	public ISession ISession;

	// Token: 0x04007A5B RID: 31323
	[NonSerialized]
	public GClass2365 Gclass2365_0;

	// Token: 0x04007A5C RID: 31324
	[CompilerGenerated]
	private Action action_0;
}
