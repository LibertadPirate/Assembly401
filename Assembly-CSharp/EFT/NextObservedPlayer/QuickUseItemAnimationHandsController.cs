using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x02001787 RID: 6023
	public class QuickUseItemAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E18 RID: 7704
		// (get) Token: 0x0600BD30 RID: 48432 RVA: 0x001F55D8 File Offset: 0x001F37D8
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return QuickUseItemAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x040096E8 RID: 38632
		private static readonly Dictionary<Type, Func<GInterface322>> dictionary_0 = new Dictionary<Type, Func<GInterface322>>
		{
			{
				typeof(GClass2949),
				new Func<GInterface322>(GClass2949.CreateInstance)
			},
			{
				typeof(GClass2944),
				new Func<GInterface322>(GClass2944.CreateInstance)
			},
			{
				typeof(GClass2937),
				new Func<GInterface322>(GClass2937.CreateInstance)
			}
		};
	}
}
