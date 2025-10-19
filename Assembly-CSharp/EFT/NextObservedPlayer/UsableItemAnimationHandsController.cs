using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x02001788 RID: 6024
	public class UsableItemAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E19 RID: 7705
		// (get) Token: 0x0600BD33 RID: 48435 RVA: 0x001F55E7 File Offset: 0x001F37E7
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return UsableItemAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x040096E9 RID: 38633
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
