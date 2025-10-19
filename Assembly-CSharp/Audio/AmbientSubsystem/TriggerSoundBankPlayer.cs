using System;
using System.Collections.Generic;
using System.Linq;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B58 RID: 2904
	public class TriggerSoundBankPlayer : MonoBehaviour
	{
		// Token: 0x06005BC7 RID: 23495 RVA: 0x001B5860 File Offset: 0x001B3A60
		public void Awake()
		{
			this._audioTriggerArea.OnTriggerArea += this.method_0;
		}

		// Token: 0x06005BC8 RID: 23496 RVA: 0x003F1B44 File Offset: 0x003EFD44
		public void method_0(object sender, GEventArgs0 e)
		{
			IPlayer player = e.Player;
			if (e.Player == null)
			{
				return;
			}
			if (e.TriggerEventType == GEventArgs0.ETriggerEventType.TriggerEnter)
			{
				this.dictionary_0[player.Id] = new TriggerSoundBankPlayer.Struct220
				{
					NextPLayingTime = Time.realtimeSinceStartup,
					Position = player.Position
				};
				this.list_0.Add(player);
				player.OnIPlayerDeadOrUnspawn += this.method_1;
				return;
			}
			if (e.TriggerEventType == GEventArgs0.ETriggerEventType.TriggerExit)
			{
				player.OnIPlayerDeadOrUnspawn -= this.method_1;
				this.dictionary_0.Remove(player.Id);
				this.list_0.Remove(player);
			}
		}

		// Token: 0x06005BC9 RID: 23497 RVA: 0x001B5879 File Offset: 0x001B3A79
		public void method_1(IPlayer player)
		{
			player.OnIPlayerDeadOrUnspawn -= this.method_1;
			this.list_0.Remove(player);
			this.dictionary_0.Remove(player.Id);
		}

		// Token: 0x06005BCA RID: 23498 RVA: 0x003F1BF8 File Offset: 0x003EFDF8
		public void Update()
		{
			if (this.list_0.Count == 0)
			{
				return;
			}
			for (int i = this.list_0.Count - 1; i >= 0; i--)
			{
				IPlayer player = this.list_0[i];
				if (player != null && player.HealthController.IsAlive)
				{
					TriggerSoundBankPlayer.Struct220 @struct = this.dictionary_0[player.Id];
					if (Time.realtimeSinceStartup >= @struct.NextPLayingTime && !GClass940.IsPositionIdentical(@struct.Position, player.Position, 0.2f))
					{
						this.dictionary_0[player.Id] = new TriggerSoundBankPlayer.Struct220
						{
							NextPLayingTime = Time.realtimeSinceStartup + this._cooldown,
							Position = player.Position
						};
						this.method_2(player);
					}
				}
				else
				{
					this.dictionary_0.Remove(this.dictionary_0.ElementAt(i).Key);
					this.list_0.RemoveAt(i);
				}
			}
		}

		// Token: 0x06005BCB RID: 23499 RVA: 0x003F1CFC File Offset: 0x003EFEFC
		public void method_2(IPlayer player)
		{
			AudioClip clip = this._soundBank.PickSingleClip((int)this._environmentType);
			BetterSource source;
			if (MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out source, player.Position, clip, this._groupType, this._rolloff, this._volume, EOcclusionTest.None, this._mixerGroup, !player.IsYourPlayer, true, true, true) && !player.IsYourPlayer && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(player, source, false);
			}
		}

		// Token: 0x06005BCC RID: 23500 RVA: 0x003F1D74 File Offset: 0x003EFF74
		public void OnDestroy()
		{
			if (this._audioTriggerArea != null)
			{
				this._audioTriggerArea.OnTriggerArea -= this.method_0;
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				IPlayer player = this.list_0[i];
				if (player != null)
				{
					player.OnIPlayerDeadOrUnspawn -= this.method_1;
				}
			}
			this.list_0.Clear();
			this.dictionary_0.Clear();
		}

		// Token: 0x04005118 RID: 20760
		[SerializeField]
		private AudioTriggerArea _audioTriggerArea;

		// Token: 0x04005119 RID: 20761
		[SerializeField]
		private SoundBank _soundBank;

		// Token: 0x0400511A RID: 20762
		[SerializeField]
		private float _volume = 1f;

		// Token: 0x0400511B RID: 20763
		[SerializeField]
		private int _rolloff = 1;

		// Token: 0x0400511C RID: 20764
		[SerializeField]
		private EnvironmentType _environmentType;

		// Token: 0x0400511D RID: 20765
		[SerializeField]
		private BetterAudio.AudioSourceGroupType _groupType;

		// Token: 0x0400511E RID: 20766
		[SerializeField]
		private AudioMixerGroup _mixerGroup;

		// Token: 0x0400511F RID: 20767
		[SerializeField]
		private float _cooldown = 0.1f;

		// Token: 0x04005120 RID: 20768
		private readonly Dictionary<int, TriggerSoundBankPlayer.Struct220> dictionary_0 = new Dictionary<int, TriggerSoundBankPlayer.Struct220>();

		// Token: 0x04005121 RID: 20769
		private readonly List<IPlayer> list_0 = new List<IPlayer>();

		// Token: 0x020026CF RID: 9935
		public struct Struct220
		{
			// Token: 0x0400E222 RID: 57890
			public float NextPLayingTime;

			// Token: 0x0400E223 RID: 57891
			public Vector3 Position;
		}
	}
}
