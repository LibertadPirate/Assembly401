using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200147B RID: 5243
	[Serializable]
	public class RailCameraMoveSettings
	{
		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x0600A7FA RID: 43002 RVA: 0x001E7B24 File Offset: 0x001E5D24
		public float Delta
		{
			get
			{
				return this._delta;
			}
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x0600A7FB RID: 43003 RVA: 0x001E7B2C File Offset: 0x001E5D2C
		public float DefaultNormalizedTime
		{
			get
			{
				return this._defaultNormalizedTime;
			}
		}

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x0600A7FC RID: 43004 RVA: 0x001E7B34 File Offset: 0x001E5D34
		public Animation Animation
		{
			get
			{
				return this._animation;
			}
		}

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x0600A7FD RID: 43005 RVA: 0x001E7B3C File Offset: 0x001E5D3C
		public float AnimationSpeed
		{
			get
			{
				return this._animationSpeed;
			}
		}

		// Token: 0x040087D1 RID: 34769
		[SerializeField]
		public float _delta = 30f;

		// Token: 0x040087D2 RID: 34770
		[SerializeField]
		public float _defaultNormalizedTime;

		// Token: 0x040087D3 RID: 34771
		[SerializeField]
		public Animation _animation;

		// Token: 0x040087D4 RID: 34772
		[SerializeField]
		public float _animationSpeed;
	}
}
