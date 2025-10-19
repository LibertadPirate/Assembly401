using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x0200177E RID: 6014
	public class EmptyAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x0600BD0A RID: 48394 RVA: 0x001F548F File Offset: 0x001F368F
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return EmptyAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x0600BD0B RID: 48395 RVA: 0x001F5496 File Offset: 0x001F3696
		public override void OnWeapIn()
		{
			base.OnWeapIn();
			base.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x040096DF RID: 38623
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
