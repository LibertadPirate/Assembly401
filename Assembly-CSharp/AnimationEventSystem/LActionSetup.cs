using System;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D86 RID: 3462
	[Serializable]
	public class LActionSetup
	{
		// Token: 0x06006A3D RID: 27197 RVA: 0x001BEC5C File Offset: 0x001BCE5C
		public LActionSetup(AnimationCurve animationCurve, float startThreshold)
		{
			this.LayerWeight = ((animationCurve == null) ? new AnimationCurve() : new AnimationCurve(animationCurve.keys));
			this.StartThreshold = startThreshold;
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06006A3E RID: 27198 RVA: 0x001BEC91 File Offset: 0x001BCE91
		// (set) Token: 0x06006A3F RID: 27199 RVA: 0x001BEC99 File Offset: 0x001BCE99
		public int StateHash
		{
			get
			{
				return this._stateHash;
			}
			set
			{
				this._stateHash = value;
			}
		}

		// Token: 0x04005D6E RID: 23918
		public float StartThreshold = 0.9f;

		// Token: 0x04005D6F RID: 23919
		public AnimationCurve LayerWeight;

		// Token: 0x04005D70 RID: 23920
		[SerializeField]
		public int _stateHash;
	}
}
