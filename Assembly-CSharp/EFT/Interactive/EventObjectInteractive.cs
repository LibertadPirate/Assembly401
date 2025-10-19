using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D10 RID: 7440
	public class EventObjectInteractive : MonoBehaviour, GInterface177
	{
		// Token: 0x1700275F RID: 10079
		// (get) Token: 0x0600E3ED RID: 58349 RVA: 0x0020F871 File Offset: 0x0020DA71
		public int Id
		{
			get
			{
				return this._object.id;
			}
		}

		// Token: 0x0600E3EE RID: 58350 RVA: 0x0020F87E File Offset: 0x0020DA7E
		public bool DistanceCheck(Vector3 position)
		{
			return this._object.Controller != null && Vector3.SqrMagnitude(base.transform.position - position) <= this._object.Controller.InteractionDistanceSqr;
		}

		// Token: 0x0400AC22 RID: 44066
		[SerializeField]
		private EventObject _object;
	}
}
