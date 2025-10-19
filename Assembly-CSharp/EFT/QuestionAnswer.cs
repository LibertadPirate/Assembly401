using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x020012EC RID: 4844
	[Serializable]
	public struct QuestionAnswer
	{
		// Token: 0x06009C2C RID: 39980 RVA: 0x001DF953 File Offset: 0x001DDB53
		public QuestionAnswer(int questionId, GClass2367.EAnswerType answerType, GInterface235 answer)
		{
			this.QuestionId = questionId;
			this.AnswerType = answerType;
			this.Answer = answer;
		}

		// Token: 0x04007EBF RID: 32447
		[JsonProperty("questionId")]
		public int QuestionId;

		// Token: 0x04007EC0 RID: 32448
		[JsonProperty("answerType")]
		public GClass2367.EAnswerType AnswerType;

		// Token: 0x04007EC1 RID: 32449
		[JsonProperty("answers")]
		public GInterface235 Answer;
	}
}
