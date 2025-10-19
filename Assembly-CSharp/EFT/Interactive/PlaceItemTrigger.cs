using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CEB RID: 7403
	public class PlaceItemTrigger : TriggerWithId
	{
		// Token: 0x170026FC RID: 9980
		// (get) Token: 0x0600E26F RID: 57967 RVA: 0x0020E9E4 File Offset: 0x0020CBE4
		public GameObject BeaconDummy
		{
			get
			{
				return this._beaconDummy;
			}
		}

		// Token: 0x0600E270 RID: 57968 RVA: 0x0020E9EC File Offset: 0x0020CBEC
		public void SetBeaconDummy(GameObject dummy)
		{
			this._beaconDummy = dummy;
		}

		// Token: 0x0600E271 RID: 57969 RVA: 0x0020E9F5 File Offset: 0x0020CBF5
		public override void TriggerEnter(Player player)
		{
			player.OnPlaceItemTriggerChanged(this);
		}

		// Token: 0x0600E272 RID: 57970 RVA: 0x0020E9FE File Offset: 0x0020CBFE
		public override void TriggerExit(Player player)
		{
			player.OnPlaceItemTriggerChanged(null);
		}

		// Token: 0x0400AB20 RID: 43808
		[SerializeField]
		private GameObject _beaconDummy;
	}
}
