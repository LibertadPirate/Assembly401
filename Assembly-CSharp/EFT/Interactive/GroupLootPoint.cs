using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D03 RID: 7427
	public class GroupLootPoint : MonoBehaviour
	{
		// Token: 0x1700274C RID: 10060
		// (get) Token: 0x0600E396 RID: 58262 RVA: 0x0020F4C7 File Offset: 0x0020D6C7
		// (set) Token: 0x0600E397 RID: 58263 RVA: 0x0020F4CF File Offset: 0x0020D6CF
		public float Weight
		{
			get
			{
				return this._weight;
			}
			set
			{
				this._weight = value;
				this.method_0();
			}
		}

		// Token: 0x0600E398 RID: 58264 RVA: 0x005A18B4 File Offset: 0x0059FAB4
		public WeightedLootPointSpawnPosition AsWeightedLootPointSpawnPosition()
		{
			return new WeightedLootPointSpawnPosition
			{
				Name = base.gameObject.name,
				Weight = this.Weight,
				Position = ClassVector3.FromUnityVector3(base.transform.position),
				Rotation = ClassVector3.FromUnityVector3(base.transform.rotation.eulerAngles)
			};
		}

		// Token: 0x0600E399 RID: 58265 RVA: 0x0020F4DE File Offset: 0x0020D6DE
		public void method_0()
		{
		}

		// Token: 0x0600E39A RID: 58266 RVA: 0x0020F4E0 File Offset: 0x0020D6E0
		public void ApplyParameters(WeightedLootPointSpawnPosition parameters)
		{
			this._weight = parameters.Weight;
			base.transform.position = parameters.Position.ToUnityVector3();
			base.transform.rotation = Quaternion.Euler(parameters.Rotation.ToUnityVector3());
		}

		// Token: 0x0400ABF5 RID: 44021
		[SerializeField]
		private float _weight;
	}
}
