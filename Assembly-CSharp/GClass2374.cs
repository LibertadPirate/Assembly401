using System;
using System.Collections.Generic;

// Token: 0x020012F3 RID: 4851
public class GClass2374 : GClass2372
{
	// Token: 0x17001735 RID: 5941
	// (get) Token: 0x06009C3D RID: 39997 RVA: 0x001DFA27 File Offset: 0x001DDC27
	public override GInterface235 SurveyAnswer
	{
		get
		{
			return this.answer;
		}
	}

	// Token: 0x06009C3E RID: 39998 RVA: 0x001DFA2F File Offset: 0x001DDC2F
	public GClass2374(GClass2367 questionTemplate) : base(questionTemplate)
	{
		this.answer = new GClass2370();
	}

	// Token: 0x06009C3F RID: 39999 RVA: 0x001DFA43 File Offset: 0x001DDC43
	public void SetAnswer(List<int> value)
	{
		this.answer.value = value;
		base.method_0();
	}

	// Token: 0x04007EC8 RID: 32456
	public readonly GClass2370 answer;
}
