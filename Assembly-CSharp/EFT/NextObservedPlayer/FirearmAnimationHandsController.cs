using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x0200177F RID: 6015
	public class FirearmAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E13 RID: 7699
		// (get) Token: 0x0600BD0E RID: 48398 RVA: 0x001F54BB File Offset: 0x001F36BB
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return FirearmAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x040096E0 RID: 38624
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
				typeof(GClass2943),
				new Func<GInterface322>(GClass2943.CreateInstance)
			},
			{
				typeof(GClass2946),
				new Func<GInterface322>(GClass2946.CreateInstance)
			},
			{
				typeof(GClass2920),
				new Func<GInterface322>(GClass2920.CreateInstance)
			},
			{
				typeof(GClass2912),
				new Func<GInterface322>(GClass2912.CreateInstance)
			},
			{
				typeof(GClass2906),
				new Func<GInterface322>(GClass2906.CreateInstance)
			},
			{
				typeof(GClass2939),
				new Func<GInterface322>(GClass2939.CreateInstance)
			},
			{
				typeof(GClass2947),
				new Func<GInterface322>(GClass2947.CreateInstance)
			},
			{
				typeof(GClass2938),
				new Func<GInterface322>(GClass2938.CreateInstance)
			},
			{
				typeof(GClass2930),
				new Func<GInterface322>(GClass2930.CreateInstance)
			},
			{
				typeof(GClass2917),
				new Func<GInterface322>(GClass2917.CreateInstance)
			},
			{
				typeof(GClass2929),
				new Func<GInterface322>(GClass2929.CreateInstance)
			},
			{
				typeof(GClass2916),
				new Func<GInterface322>(GClass2916.CreateInstance)
			},
			{
				typeof(GClass2910),
				new Func<GInterface322>(GClass2910.CreateInstance)
			},
			{
				typeof(GClass2926),
				new Func<GInterface322>(GClass2926.CreateInstance)
			},
			{
				typeof(GClass2940),
				new Func<GInterface322>(GClass2940.CreateInstance)
			},
			{
				typeof(GClass2928),
				new Func<GInterface322>(GClass2928.CreateInstance)
			},
			{
				typeof(GClass2913),
				new Func<GInterface322>(GClass2913.CreateInstance)
			},
			{
				typeof(GClass2921),
				new Func<GInterface322>(GClass2921.CreateInstance)
			},
			{
				typeof(GClass2927),
				new Func<GInterface322>(GClass2927.CreateInstance)
			},
			{
				typeof(GClass2936),
				new Func<GInterface322>(GClass2936.CreateInstance)
			},
			{
				typeof(GClass2933),
				new Func<GInterface322>(GClass2933.CreateInstance)
			},
			{
				typeof(GClass2945),
				new Func<GInterface322>(GClass2945.CreateInstance)
			},
			{
				typeof(GClass2907),
				new Func<GInterface322>(GClass2907.CreateInstance)
			},
			{
				typeof(GClass2932),
				new Func<GInterface322>(GClass2932.CreateInstance)
			},
			{
				typeof(GClass2919),
				new Func<GInterface322>(GClass2919.CreateInstance)
			},
			{
				typeof(GClass2914),
				new Func<GInterface322>(GClass2914.CreateInstance)
			},
			{
				typeof(GClass2951),
				new Func<GInterface322>(GClass2951.CreateInstance)
			},
			{
				typeof(GClass2950),
				new Func<GInterface322>(GClass2950.CreateInstance)
			},
			{
				typeof(GClass2931),
				new Func<GInterface322>(GClass2931.CreateInstance)
			},
			{
				typeof(GClass2918),
				new Func<GInterface322>(GClass2918.CreateInstance)
			},
			{
				typeof(GClass2909),
				new Func<GInterface322>(GClass2909.CreateInstance)
			},
			{
				typeof(GClass2908),
				new Func<GInterface322>(GClass2908.CreateInstance)
			},
			{
				typeof(GClass2941),
				new Func<GInterface322>(GClass2941.CreateInstance)
			},
			{
				typeof(GClass2948),
				new Func<GInterface322>(GClass2948.CreateInstance)
			},
			{
				typeof(GClass2942),
				new Func<GInterface322>(GClass2942.CreateInstance)
			}
		};
	}
}
