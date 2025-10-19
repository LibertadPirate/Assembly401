using System;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B27 RID: 2855
	public class SoundPointsManager : MonoBehaviour
	{
		// Token: 0x06005AAF RID: 23215 RVA: 0x001B4B60 File Offset: 0x001B2D60
		public void Awake()
		{
			this.CollectPoints();
		}

		// Token: 0x06005AB0 RID: 23216 RVA: 0x001B4B68 File Offset: 0x001B2D68
		public void CollectPoints()
		{
			this._allSoundPoints = base.GetComponentsInChildren<SoundPoint>();
		}

		// Token: 0x04005034 RID: 20532
		[SerializeField]
		private SoundPoint[] _allSoundPoints = Array.Empty<SoundPoint>();
	}
}
