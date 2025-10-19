using System;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B5A RID: 7002
	[Serializable]
	public class BTRPlace
	{
		// Token: 0x1700245B RID: 9307
		// (get) Token: 0x0600D4D2 RID: 54482 RVA: 0x00204E55 File Offset: 0x00203055
		// (set) Token: 0x0600D4D3 RID: 54483 RVA: 0x00204E5D File Offset: 0x0020305D
		public BTRPlace.EState State { get; set; }

		// Token: 0x0600D4D4 RID: 54484 RVA: 0x00572BF4 File Offset: 0x00570DF4
		public void SyncStateFromServer(byte state)
		{
			byte state2 = (byte)this.State;
			this.State = (BTRPlace.EState)state;
			if (state != state2)
			{
				Action onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged();
			}
		}

		// Token: 0x14000387 RID: 903
		// (add) Token: 0x0600D4D5 RID: 54485 RVA: 0x00572C24 File Offset: 0x00570E24
		// (remove) Token: 0x0600D4D6 RID: 54486 RVA: 0x00572C5C File Offset: 0x00570E5C
		public event Action OnStateChanged;

		// Token: 0x0400A414 RID: 42004
		public Transform Point;

		// Token: 0x0200325B RID: 12891
		public enum EState : byte
		{
			// Token: 0x04010EBE RID: 69310
			Free,
			// Token: 0x04010EBF RID: 69311
			Occupied
		}
	}
}
