using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF5 RID: 3061
	[RequireComponent(typeof(ScreenDistanceSwitcher))]
	public class BakedLodContent : PerfectCullingCrossSceneContent
	{
		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06005EE5 RID: 24293 RVA: 0x001B76C5 File Offset: 0x001B58C5
		public ScreenDistanceSwitcher Switcher
		{
			get
			{
				return this._screenDistanceSwitcher;
			}
		}

		// Token: 0x06005EE6 RID: 24294 RVA: 0x001B76CD File Offset: 0x001B58CD
		public override void OnBakedLODVisbilityChanged(ScreenDistanceSwitcher bakeLOD, bool isVisible)
		{
		}

		// Token: 0x040053F2 RID: 21490
		[SerializeField]
		private ScreenDistanceSwitcher _screenDistanceSwitcher;
	}
}
