using System;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BC3 RID: 3011
	public abstract class SamplingProviderBase : MonoBehaviour, GInterface115
	{
		// Token: 0x06005DE2 RID: 24034 RVA: 0x001B6BA6 File Offset: 0x001B4DA6
		public virtual void OnEnable()
		{
			if (this.ginterface111_0 == null)
			{
				this.ginterface111_0 = base.GetComponent<GInterface111>();
			}
			this.ginterface111_0.AddSamplingProvider(this);
		}

		// Token: 0x06005DE3 RID: 24035 RVA: 0x001B6BC8 File Offset: 0x001B4DC8
		public virtual void OnDisable()
		{
			if (this.ginterface111_0 == null)
			{
				this.ginterface111_0 = base.GetComponent<GInterface111>();
			}
			this.ginterface111_0.RemoveSamplingProvider(this);
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06005DE4 RID: 24036
		public abstract string Name { get; }

		// Token: 0x06005DE5 RID: 24037
		public abstract void InitializeSamplingProvider();

		// Token: 0x06005DE6 RID: 24038
		public abstract bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos);

		// Token: 0x06005DE7 RID: 24039 RVA: 0x001B6BEA File Offset: 0x001B4DEA
		public SamplingProviderBase()
		{
		}

		// Token: 0x04005337 RID: 21303
		private GInterface111 ginterface111_0;
	}
}
