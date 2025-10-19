using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x02001780 RID: 6016
	public class GrenadeAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E14 RID: 7700
		// (get) Token: 0x0600BD11 RID: 48401 RVA: 0x001F54CA File Offset: 0x001F36CA
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return GrenadeAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x040096E1 RID: 38625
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
				typeof(GClass2915),
				new Func<GInterface322>(GClass2915.CreateInstance)
			},
			{
				typeof(GClass2922),
				new Func<GInterface322>(GClass2922.CreateInstance)
			},
			{
				typeof(GClass2923),
				new Func<GInterface322>(GClass2923.CreateInstance)
			},
			{
				typeof(GClass2924),
				new Func<GInterface322>(GClass2924.CreateInstance)
			},
			{
				typeof(GClass2925),
				new Func<GInterface322>(GClass2925.CreateInstance)
			},
			{
				typeof(GClass2935),
				new Func<GInterface322>(GClass2935.CreateInstance)
			},
			{
				typeof(GClass2912),
				new Func<GInterface322>(GClass2912.CreateInstance)
			}
		};
	}
}
