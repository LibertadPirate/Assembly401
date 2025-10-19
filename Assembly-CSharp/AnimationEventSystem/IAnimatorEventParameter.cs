using System;

namespace AnimationEventSystem
{
	// Token: 0x02000D7E RID: 3454
	public interface IAnimatorEventParameter
	{
		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06006A0A RID: 27146
		bool BoolParam { get; }

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06006A0B RID: 27147
		float FloatParam { get; }

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06006A0C RID: 27148
		int IntParam { get; }

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06006A0D RID: 27149
		string StringParam { get; }

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06006A0E RID: 27150
		EAnimationEventParamType ParamType { get; }
	}
}
