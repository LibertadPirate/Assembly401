using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001219 RID: 4633
	public class HalloweenVisualContainer : MonoBehaviour
	{
		// Token: 0x06009166 RID: 37222 RVA: 0x001D97A6 File Offset: 0x001D79A6
		public void Initialize(Vector3 ritualPosition = default(Vector3))
		{
			this._sign.Initialize();
			this._pillar.Initialize(ritualPosition);
		}

		// Token: 0x06009167 RID: 37223 RVA: 0x001D97BF File Offset: 0x001D79BF
		public void SwitchLight(bool value)
		{
			this._pillar.SetValue(value);
			this._pillar.Process();
		}

		// Token: 0x06009168 RID: 37224 RVA: 0x001D97D8 File Offset: 0x001D79D8
		public void SwitchSight(bool value)
		{
			this._sign.SetValue(value);
			this._sign.Process();
		}

		// Token: 0x040079B4 RID: 31156
		[SerializeField]
		private CultistSignEffect _sign;

		// Token: 0x040079B5 RID: 31157
		[SerializeField]
		private LightPillarEffect _pillar;
	}
}
