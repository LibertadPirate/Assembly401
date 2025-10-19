using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020012F1 RID: 4849
public abstract class GClass2372
{
	// Token: 0x14000250 RID: 592
	// (add) Token: 0x06009C34 RID: 39988 RVA: 0x004D4930 File Offset: 0x004D2B30
	// (remove) Token: 0x06009C35 RID: 39989 RVA: 0x004D4968 File Offset: 0x004D2B68
	public event Action answerChanged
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

	// Token: 0x17001733 RID: 5939
	// (get) Token: 0x06009C36 RID: 39990
	public abstract GInterface235 SurveyAnswer { get; }

	// Token: 0x06009C37 RID: 39991 RVA: 0x001DF9BA File Offset: 0x001DDBBA
	public GClass2372(GClass2367 questionTemplate)
	{
		this.template = questionTemplate;
	}

	// Token: 0x06009C38 RID: 39992 RVA: 0x001DF9C9 File Offset: 0x001DDBC9
	public bool HasAnswer()
	{
		return this.SurveyAnswer != null && this.SurveyAnswer.HasValue();
	}

	// Token: 0x06009C39 RID: 39993 RVA: 0x001DF9E0 File Offset: 0x001DDBE0
	public void method_0()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x04007EC5 RID: 32453
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04007EC6 RID: 32454
	public readonly GClass2367 template;
}
