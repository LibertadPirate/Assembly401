using System;

// Token: 0x020012F2 RID: 4850
public class GClass2373 : GClass2372
{
	// Token: 0x17001734 RID: 5940
	// (get) Token: 0x06009C3A RID: 39994 RVA: 0x001DF9F2 File Offset: 0x001DDBF2
	public override GInterface235 SurveyAnswer
	{
		get
		{
			return this.answer;
		}
	}

	// Token: 0x06009C3B RID: 39995 RVA: 0x001DF9FA File Offset: 0x001DDBFA
	public GClass2373(GClass2367 questionTemplate) : base(questionTemplate)
	{
		this.answer = new GClass2369();
	}

	// Token: 0x06009C3C RID: 39996 RVA: 0x001DFA0E File Offset: 0x001DDC0E
	public void SetAnswer(int value)
	{
		this.answer.value = new int?(value);
		base.method_0();
	}

	// Token: 0x04007EC7 RID: 32455
	public readonly GClass2369 answer;
}
