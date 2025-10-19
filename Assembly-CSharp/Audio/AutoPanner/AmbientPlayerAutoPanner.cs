using System;
using Audio.AmbientSubsystem;
using UnityEngine;

namespace Audio.AutoPanner
{
	// Token: 0x02000B13 RID: 2835
	[RequireComponent(typeof(BaseAmbientSoundPlayer), typeof(AudioSource))]
	public class AmbientPlayerAutoPanner : MonoBehaviour
	{
		// Token: 0x06005A0A RID: 23050 RVA: 0x001B435C File Offset: 0x001B255C
		public void Awake()
		{
			this.method_2();
			this.ginterface92_0 = new GClass1181(this._source);
			this._soundPlayer.Played += this.method_0;
		}

		// Token: 0x06005A0B RID: 23051 RVA: 0x001B438C File Offset: 0x001B258C
		public void method_0()
		{
			this.ginterface92_0.SetPan(this.method_1());
		}

		// Token: 0x06005A0C RID: 23052 RVA: 0x001B439F File Offset: 0x001B259F
		public float method_1()
		{
			return ((UnityEngine.Random.value < 0.5f) ? this._lChannelPanRange : this._rChannelPanRange).Random(false);
		}

		// Token: 0x06005A0D RID: 23053 RVA: 0x001B43C3 File Offset: 0x001B25C3
		public void method_2()
		{
			if (this._soundPlayer == null)
			{
				this._soundPlayer = base.gameObject.GetOrAddComponent<BaseAmbientSoundPlayer>();
			}
			if (this._source == null)
			{
				this._source = base.gameObject.GetOrAddComponent<AudioSource>();
			}
		}

		// Token: 0x06005A0E RID: 23054 RVA: 0x001B4403 File Offset: 0x001B2603
		public void OnDestroy()
		{
			if (this._soundPlayer != null)
			{
				this._soundPlayer.Played -= this.method_0;
			}
		}

		// Token: 0x04004FD6 RID: 20438
		[SerializeField]
		private BaseAmbientSoundPlayer _soundPlayer;

		// Token: 0x04004FD7 RID: 20439
		[SerializeField]
		private AudioSource _source;

		// Token: 0x04004FD8 RID: 20440
		[Space]
		[Header("Settings")]
		[SerializeField]
		private Vector2 _lChannelPanRange = new Vector2(-1f, -0.3f);

		// Token: 0x04004FD9 RID: 20441
		[SerializeField]
		private Vector2 _rChannelPanRange = new Vector2(0.3f, 1f);

		// Token: 0x04004FDA RID: 20442
		private GInterface92 ginterface92_0;
	}
}
