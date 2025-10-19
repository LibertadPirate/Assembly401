using System;
using System.Collections.Generic;
using uLipSync;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009F5 RID: 2549
	[Serializable]
	public class AnimationTrack
	{
		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06005309 RID: 21257 RVA: 0x001AF6A8 File Offset: 0x001AD8A8
		public bool HaveData
		{
			get
			{
				return this.lipSyncBackedData != null || this.lipSyncBackedDataRandomRange != null;
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x003D70B8 File Offset: 0x003D52B8
		public float duration
		{
			get
			{
				if (this.SelectedLipSyncData != null)
				{
					return this.SelectedLipSyncData.duration;
				}
				if (this.lipSyncBackedData != null)
				{
					return this.lipSyncBackedData.duration;
				}
				if (this.lipSyncBackedDataRandomRange != null)
				{
					return this.lipSyncBackedDataRandomRange.BakedData[0].duration;
				}
				return 0f;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x003D7120 File Offset: 0x003D5320
		public string hint
		{
			get
			{
				if (this.lipSyncBackedData != null)
				{
					return "lb:" + this.lipSyncBackedData.name;
				}
				if (this.lipSyncBackedDataRandomRange != null)
				{
					return "lbr:" + this.lipSyncBackedDataRandomRange.name;
				}
				return "(null)";
			}
		}

		// Token: 0x0600530C RID: 21260 RVA: 0x003D717C File Offset: 0x003D537C
		public BakedData GetBackedDataForPlay()
		{
			if (this.lipSyncBackedData != null)
			{
				return this.lipSyncBackedData;
			}
			if (this.lipSyncBackedDataRandomRange != null)
			{
				if (this.RandomLipSyncData == null || this.RandomLipSyncData.Count == 0)
				{
					this.RandomLipSyncData = new List<BakedData>(this.lipSyncBackedDataRandomRange.BakedData);
				}
				this.SelectedLipSyncData = this.RandomLipSyncData[UnityEngine.Random.Range(0, this.RandomLipSyncData.Count)];
				if (this.RandomLipSyncData.Count == 1)
				{
					this.RandomLipSyncData = new List<BakedData>(this.lipSyncBackedDataRandomRange.BakedData);
				}
				this.RandomLipSyncData.Remove(this.SelectedLipSyncData);
				return this.SelectedLipSyncData;
			}
			return null;
		}

		// Token: 0x0400499B RID: 18843
		public BakedData lipSyncBackedData;

		// Token: 0x0400499C RID: 18844
		public LipSyncBackedDataRandomVariants lipSyncBackedDataRandomRange;

		// Token: 0x0400499D RID: 18845
		[NonSerialized]
		public List<BakedData> RandomLipSyncData;

		// Token: 0x0400499E RID: 18846
		[NonSerialized]
		public BakedData SelectedLipSyncData;
	}
}
