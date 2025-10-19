using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B2A RID: 2858
	public class EventRandomPlayer : BaseRandomAmbientSoundPlayer, GInterface104
	{
		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06005ABF RID: 23231 RVA: 0x001B4C4E File Offset: 0x001B2E4E
		// (set) Token: 0x06005AC0 RID: 23232 RVA: 0x001B4C56 File Offset: 0x001B2E56
		public override SoundBank CurrentBank { get; set; }

		// Token: 0x06005AC1 RID: 23233 RVA: 0x001B4C5F File Offset: 0x001B2E5F
		public override void OnPlay(float dt)
		{
			if (!this.bool_3)
			{
				return;
			}
			base.OnPlay(dt);
		}

		// Token: 0x06005AC2 RID: 23234 RVA: 0x003EF46C File Offset: 0x003ED66C
		public void ChangeSoundContent(EEventType eventType)
		{
			SoundBank currentBank;
			if (this._soundBanks.TryGetValue(eventType, out currentBank))
			{
				this.CurrentBank = currentBank;
				this.bool_3 = true;
				return;
			}
			Debug.Log(string.Format("No proposed bank for event: {0}", eventType));
		}

		// Token: 0x0400503E RID: 20542
		[SerializeField]
		private EventSoundBankChanger.EventSoundBanks _soundBanks;

		// Token: 0x0400503F RID: 20543
		private bool bool_3;

		// Token: 0x04005040 RID: 20544
		[CompilerGenerated]
		private SoundBank soundBank_0;
	}
}
