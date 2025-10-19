using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C06 RID: 3078
	[RequireComponent(typeof(PerfectCullingBakingBehaviour))]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	public class ExcludeBorderSamplingProvider : SamplingProviderBase
	{
		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06005F44 RID: 24388 RVA: 0x001B795C File Offset: 0x001B5B5C
		public override string Name
		{
			get
			{
				return "Border";
			}
		}

		// Token: 0x06005F45 RID: 24389 RVA: 0x001B7963 File Offset: 0x001B5B63
		public override void InitializeSamplingProvider()
		{
			if (this._border == null)
			{
				throw new NullReferenceException("Border is not set");
			}
			this.gclass916_0 = this._border.CreateConcaveBorder();
		}

		// Token: 0x06005F46 RID: 24390 RVA: 0x001B798F File Offset: 0x001B5B8F
		public override bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
		{
			return this.gclass916_0.Contains(pos.x, pos.z);
		}

		// Token: 0x04005410 RID: 21520
		[SerializeField]
		private LevelBorder _border;

		// Token: 0x04005411 RID: 21521
		[NonSerialized]
		private GClass916 gclass916_0;
	}
}
