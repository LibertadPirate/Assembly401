using System;
using EFT.MovingPlatforms;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC7 RID: 7367
	public class ProxyTransportee : MonoBehaviour, MovingPlatform.GInterface459
	{
		// Token: 0x0600E139 RID: 57657 RVA: 0x0020DE06 File Offset: 0x0020C006
		public void Board(MovingPlatform platform)
		{
			this.Parent.Board(platform);
		}

		// Token: 0x0600E13A RID: 57658 RVA: 0x0020DE14 File Offset: 0x0020C014
		public void GetOff(MovingPlatform platform)
		{
			this.Parent.GetOff(platform);
		}

		// Token: 0x0400AA12 RID: 43538
		public MovingPlatform.GInterface459 Parent;
	}
}
