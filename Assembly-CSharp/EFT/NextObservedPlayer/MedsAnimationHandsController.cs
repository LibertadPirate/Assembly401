using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x02001782 RID: 6018
	public class MedsAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E16 RID: 7702
		// (get) Token: 0x0600BD18 RID: 48408 RVA: 0x001F54E8 File Offset: 0x001F36E8
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return MedsAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x040096E3 RID: 38627
		private static readonly Dictionary<Type, Func<GInterface322>> dictionary_0 = new Dictionary<Type, Func<GInterface322>>
		{
			{
				typeof(GClass2949),
				new Func<GInterface322>(GClass2949.CreateInstance)
			},
			{
				typeof(GClass2944),
				new Func<GInterface322>(GClass2944.CreateInstance)
			}
		};
	}
}
