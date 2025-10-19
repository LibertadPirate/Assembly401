using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B32 RID: 2866
	public class SeasonAmbientSoundPlayer : BaseRandomAmbientSoundPlayer, GInterface98
	{
		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06005AED RID: 23277 RVA: 0x001B4D89 File Offset: 0x001B2F89
		// (set) Token: 0x06005AEE RID: 23278 RVA: 0x001B4D91 File Offset: 0x001B2F91
		public override SoundBank CurrentBank
		{
			get
			{
				return this.soundBank_0;
			}
			set
			{
				this.soundBank_0 = value;
			}
		}

		// Token: 0x06005AEF RID: 23279 RVA: 0x003EF81C File Offset: 0x003EDA1C
		public override float GetRandomDelay()
		{
			Vector2 vector;
			if (this._seasonRandomTimeRange.TryGetValue(this.eseasonStatus_0, out vector))
			{
				return UnityEngine.Random.Range(vector.x, vector.y);
			}
			return base.GetRandomDelay();
		}

		// Token: 0x06005AF0 RID: 23280 RVA: 0x001B4D9A File Offset: 0x001B2F9A
		public bool method_5(ESeasonStatus seasonStatus, out SoundBank bank)
		{
			bank = null;
			if (this._seasonAmbientBanks.TryGetValue(seasonStatus, out bank))
			{
				this.soundBank_0 = bank;
				return true;
			}
			return false;
		}

		// Token: 0x06005AF1 RID: 23281 RVA: 0x001B4DB9 File Offset: 0x001B2FB9
		public override void OnDestroy()
		{
			Action action = this.action_3;
			if (action != null)
			{
				action();
			}
			this.action_3 = null;
			base.OnDestroy();
		}

		// Token: 0x06005AF2 RID: 23282 RVA: 0x003EF858 File Offset: 0x003EDA58
		public void SetSeasonStatus(ESeasonStatus targetSeasonStatus)
		{
			SoundBank newSoundBank;
			if (!this.method_5(targetSeasonStatus, out newSoundBank))
			{
				Debug.LogWarning("sound bank is null on GO: " + base.gameObject.name);
				return;
			}
			this.ChangeSoundBank(newSoundBank);
			this.eseasonStatus_0 = targetSeasonStatus;
			this.bool_3 = true;
		}

		// Token: 0x06005AF3 RID: 23283 RVA: 0x001B4DD9 File Offset: 0x001B2FD9
		public override bool CanPlay()
		{
			return this.bool_3 && base.CanPlay();
		}

		// Token: 0x0400504C RID: 20556
		[HideInInspector]
		[SerializeField]
		private SeasonAmbientSoundPlayer.SeasonSoundBanks _seasonAmbientBanks;

		// Token: 0x0400504D RID: 20557
		[HideInInspector]
		[SerializeField]
		private SeasonAmbientSoundPlayer.SeasonRandomTimeRange _seasonRandomTimeRange;

		// Token: 0x0400504E RID: 20558
		private SoundBank soundBank_0;

		// Token: 0x0400504F RID: 20559
		private Action action_3;

		// Token: 0x04005050 RID: 20560
		private bool bool_3;

		// Token: 0x04005051 RID: 20561
		private ESeasonStatus eseasonStatus_0;

		// Token: 0x020026C5 RID: 9925
		[Serializable]
		public class SeasonSoundBanks : SerializableEnumDictionary<ESeasonStatus, SoundBank>
		{
		}

		// Token: 0x020026C6 RID: 9926
		[Serializable]
		public class SeasonRandomTimeRange : SerializableEnumDictionary<ESeasonStatus, Vector2>
		{
		}
	}
}
