using System;

// Token: 0x020012F4 RID: 4852
public class GClass2375 : GClass2372
{
	// Token: 0x17001736 RID: 5942
	// (get) Token: 0x06009C40 RID: 40000 RVA: 0x001DFA57 File Offset: 0x001DDC57
	public override GInterface235 SurveyAnswer
	{
		get
		{
			return this.answer;
		}
	}

	// Token: 0x06009C41 RID: 40001 RVA: 0x001DFA5F File Offset: 0x001DDC5F
	public GClass2375(GClass2367 questionTemplate) : base(questionTemplate)
	{
		this.answer = new GClass2371();
	}

	// Token: 0x06009C42 RID: 40002 RVA: 0x001DFA73 File Offset: 0x001DDC73
	public void SetAnswer(string value)
	{
		this.answer.value = value;
		base.method_0();
	}

	// Token: 0x04007EC9 RID: 32457
	public readonly GClass2371 answer;
}
