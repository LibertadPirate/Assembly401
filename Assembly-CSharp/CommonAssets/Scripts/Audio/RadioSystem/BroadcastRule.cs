using System;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem
{
	// Token: 0x02000E52 RID: 3666
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/BroadcastRule", fileName = "BroadcastRule")]
	[Serializable]
	public class BroadcastRule : ScriptableObject
	{
		// Token: 0x060071C6 RID: 29126 RVA: 0x0044DBE4 File Offset: 0x0044BDE4
		public float GetCrossfadeDuration(EBroadcastItemType type)
		{
			float result;
			if (!this._crossFadeDurationByType.TryGetValue(type, out result))
			{
				return 1f;
			}
			return result;
		}

		// Token: 0x04006293 RID: 25235
		public int broadcastItemsCount = 30;

		// Token: 0x04006294 RID: 25236
		public Vector2 tracksBeforeJingle = new Vector2(3f, 8f);

		// Token: 0x04006295 RID: 25237
		public Vector2 adsAfterTracks = new Vector2(7f, 10f);

		// Token: 0x04006296 RID: 25238
		public Vector2 showAfterTracks = new Vector2(12f, 15f);

		// Token: 0x04006297 RID: 25239
		public Vector2 showsCount = new Vector2(0f, 2f);

		// Token: 0x04006298 RID: 25240
		public bool includeShow = true;

		// Token: 0x04006299 RID: 25241
		public bool restartBroadcastAfterFinished = true;

		// Token: 0x0400629A RID: 25242
		[SerializeField]
		private BroadcastRule.CrossfadeDurationByType _crossFadeDurationByType = new BroadcastRule.CrossfadeDurationByType
		{
			{
				EBroadcastItemType.Music,
				5f
			},
			{
				EBroadcastItemType.Ad,
				1f
			},
			{
				EBroadcastItemType.Jingle,
				1f
			},
			{
				EBroadcastItemType.SFX,
				1f
			},
			{
				EBroadcastItemType.Show,
				3f
			}
		};

		// Token: 0x02002825 RID: 10277
		[Serializable]
		public class CrossfadeDurationByType : SerializableEnumDictionary<EBroadcastItemType, float>
		{
		}
	}
}
