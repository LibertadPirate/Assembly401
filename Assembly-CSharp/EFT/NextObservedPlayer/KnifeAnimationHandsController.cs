using System;
using System.Collections.Generic;

namespace EFT.NextObservedPlayer
{
	// Token: 0x02001781 RID: 6017
	public class KnifeAnimationHandsController : BaseAnimationHandsController
	{
		// Token: 0x17001E15 RID: 7701
		// (get) Token: 0x0600BD14 RID: 48404 RVA: 0x001F54D9 File Offset: 0x001F36D9
		public override Dictionary<Type, Func<GInterface322>> HandsOperationFactories
		{
			get
			{
				return KnifeAnimationHandsController.dictionary_0;
			}
		}

		// Token: 0x0600BD15 RID: 48405 RVA: 0x0052FE50 File Offset: 0x0052E050
		public override void OnFireEnd()
		{
			base.OnFireEnd();
			base.HandsAnimator.SetFire(false);
			base.HandsAnimator.SetAlternativeFire(false);
			base.HandsAnimator.SetQuickFire(false);
			if (this._handsControllerType == EHandsControllerType.QuickKnife)
			{
				Action onWeapOut = base.CurrentHandsOperationCallbacks.OnWeapOut;
				if (onWeapOut == null)
				{
					return;
				}
				onWeapOut();
			}
		}

		// Token: 0x040096E2 RID: 38626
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
				typeof(GClass2934),
				new Func<GInterface322>(GClass2934.CreateInstance)
			},
			{
				typeof(GClass2926),
				new Func<GInterface322>(GClass2926.CreateInstance)
			},
			{
				typeof(GClass2920),
				new Func<GInterface322>(GClass2920.CreateInstance)
			},
			{
				typeof(GClass2911),
				new Func<GInterface322>(GClass2911.CreateInstance)
			},
			{
				typeof(GClass2952),
				new Func<GInterface322>(GClass2952.CreateInstance)
			}
		};
	}
}
