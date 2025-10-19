using System;
using System.Collections.Generic;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B24 RID: 2852
	[RequireComponent(typeof(BaseAmbientSoundPlayer))]
	public class SoundPlayerRandomPointComponent : MonoBehaviour
	{
		// Token: 0x06005A97 RID: 23191 RVA: 0x003EEF90 File Offset: 0x003ED190
		public void Awake()
		{
			this.method_0();
			foreach (SoundPoint soundPoint in this._worldSoundPoints)
			{
				int instanceID = soundPoint.GetInstanceID();
				this.dictionary_0[instanceID] = soundPoint;
				soundPoint.Occupied += this.method_3;
				soundPoint.Released += this.method_4;
				this.list_0.Add(instanceID);
			}
			this.isoundPlayer_0 = base.GetComponent<ISoundPlayer>();
			this.isoundPlayer_0.Played += this.method_1;
		}

		// Token: 0x06005A98 RID: 23192 RVA: 0x003EF04C File Offset: 0x003ED24C
		public void method_0()
		{
			for (int i = this._worldSoundPoints.Count - 1; i >= 0; i--)
			{
				if (this._worldSoundPoints[i] == null)
				{
					this._worldSoundPoints.RemoveAt(i);
				}
			}
		}

		// Token: 0x06005A99 RID: 23193 RVA: 0x003EF094 File Offset: 0x003ED294
		public void method_1()
		{
			SoundPoint soundPoint;
			if (this.method_2(out soundPoint))
			{
				if (this.soundPoint_0 != null)
				{
					this.soundPoint_0.Release();
				}
				this.soundPoint_0 = soundPoint;
				this.soundPoint_0.Occupy();
				this.isoundPlayer_0.Position = soundPoint.transform.position;
			}
		}

		// Token: 0x06005A9A RID: 23194 RVA: 0x003EF0EC File Offset: 0x003ED2EC
		public bool method_2(out SoundPoint point)
		{
			point = null;
			if (this.list_0.Count == 0)
			{
				return false;
			}
			int index = UnityEngine.Random.Range(0, this.list_0.Count);
			int key = this.list_0[index];
			SoundPoint soundPoint;
			if (this.dictionary_0.TryGetValue(key, out soundPoint) && !soundPoint.IsOccupied)
			{
				point = soundPoint;
				return true;
			}
			return false;
		}

		// Token: 0x06005A9B RID: 23195 RVA: 0x001B4AC2 File Offset: 0x001B2CC2
		public void method_3(int pointInstanceID)
		{
			this.list_0.Remove(pointInstanceID);
		}

		// Token: 0x06005A9C RID: 23196 RVA: 0x001B4AD1 File Offset: 0x001B2CD1
		public void method_4(int pointInstanceID)
		{
			this.list_0.Add(pointInstanceID);
		}

		// Token: 0x06005A9D RID: 23197 RVA: 0x003EF148 File Offset: 0x003ED348
		public void OnDestroy()
		{
			foreach (SoundPoint soundPoint in this._worldSoundPoints)
			{
				if (!(soundPoint == null))
				{
					soundPoint.Occupied -= this.method_3;
					soundPoint.Released -= this.method_4;
				}
			}
			if (this.isoundPlayer_0 != null)
			{
				this.isoundPlayer_0.Played -= this.method_1;
			}
		}

		// Token: 0x0400502C RID: 20524
		[SerializeField]
		[HideInInspector]
		private List<SoundPoint> _worldSoundPoints = new List<SoundPoint>();

		// Token: 0x0400502D RID: 20525
		private ISoundPlayer isoundPlayer_0;

		// Token: 0x0400502E RID: 20526
		private readonly Dictionary<int, SoundPoint> dictionary_0 = new Dictionary<int, SoundPoint>();

		// Token: 0x0400502F RID: 20527
		private readonly List<int> list_0 = new List<int>();

		// Token: 0x04005030 RID: 20528
		private SoundPoint soundPoint_0;
	}
}
