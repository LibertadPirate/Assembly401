using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x020012EB RID: 4843
	[Serializable]
	public struct SurveyAnswersData
	{
		// Token: 0x06009C2B RID: 39979 RVA: 0x001DF943 File Offset: 0x001DDB43
		public SurveyAnswersData(int surveyId, List<QuestionAnswer> answers)
		{
			this.SurveyId = surveyId;
			this.Answers = answers;
		}

		// Token: 0x04007EBD RID: 32445
		[JsonProperty("surveyId")]
		public int SurveyId;

		// Token: 0x04007EBE RID: 32446
		[JsonProperty("answers")]
		public List<QuestionAnswer> Answers;
	}
}
