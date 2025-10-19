using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.SpatialSystem;
using Comfort.Common;
using Dissonance;
using UnityEngine;

namespace EFT.NextObservedPlayer
{
	// Token: 0x020017B5 RID: 6069
	public class ObservedPlayerVoIP : MonoBehaviour, IDissonancePlayer
	{
		// Token: 0x17001ECF RID: 7887
		// (get) Token: 0x0600C09C RID: 49308 RVA: 0x001F7B7E File Offset: 0x001F5D7E
		// (set) Token: 0x0600C09D RID: 49309 RVA: 0x001F7B86 File Offset: 0x001F5D86
		public AudioSource VoipAudioSource
		{
			get
			{
				return this.audioSource_0;
			}
			set
			{
				this.audioSource_0 = value;
				if (value != null)
				{
					Action<AudioSource> action = this.action_0;
					if (action == null)
					{
						return;
					}
					action(value);
				}
			}
		}

		// Token: 0x17001ED0 RID: 7888
		// (get) Token: 0x0600C09E RID: 49310 RVA: 0x001F7BA9 File Offset: 0x001F5DA9
		public string PlayerId
		{
			get
			{
				return this.observedPlayerView_0.ProfileId;
			}
		}

		// Token: 0x17001ED1 RID: 7889
		// (get) Token: 0x0600C09F RID: 49311 RVA: 0x001F7BB6 File Offset: 0x001F5DB6
		public Vector3 Position
		{
			get
			{
				return this.observedPlayerView_0.Transform.Original.position;
			}
		}

		// Token: 0x17001ED2 RID: 7890
		// (get) Token: 0x0600C0A0 RID: 49312 RVA: 0x001F7BCD File Offset: 0x001F5DCD
		public Quaternion Rotation
		{
			get
			{
				return this.observedPlayerView_0.Transform.Original.rotation;
			}
		}

		// Token: 0x17001ED3 RID: 7891
		// (get) Token: 0x0600C0A1 RID: 49313 RVA: 0x001F7BE4 File Offset: 0x001F5DE4
		public NetworkPlayerType Type
		{
			get
			{
				return NetworkPlayerType.Remote;
			}
		}

		// Token: 0x17001ED4 RID: 7892
		// (get) Token: 0x0600C0A2 RID: 49314 RVA: 0x001F7BE7 File Offset: 0x001F5DE7
		public bool IsTracking
		{
			get
			{
				return !this.bool_0 && this.observedPlayerView_0.HealthController.IsAlive;
			}
		}

		// Token: 0x17001ED5 RID: 7893
		// (get) Token: 0x0600C0A3 RID: 49315 RVA: 0x001F7C03 File Offset: 0x001F5E03
		// (set) Token: 0x0600C0A4 RID: 49316 RVA: 0x001F7C0B File Offset: 0x001F5E0B
		public BetterSource VoipEftSource { get; set; }

		// Token: 0x17001ED6 RID: 7894
		// (get) Token: 0x0600C0A5 RID: 49317 RVA: 0x001F7C14 File Offset: 0x001F5E14
		// (set) Token: 0x0600C0A6 RID: 49318 RVA: 0x001F7C1C File Offset: 0x001F5E1C
		public IPlayerVoipController VoipController { get; set; }

		// Token: 0x17001ED7 RID: 7895
		// (get) Token: 0x0600C0A7 RID: 49319 RVA: 0x001F7C25 File Offset: 0x001F5E25
		// (set) Token: 0x0600C0A8 RID: 49320 RVA: 0x001F7C2D File Offset: 0x001F5E2D
		public DissonanceComms DissonanceComms_0 { get; set; }

		// Token: 0x17001ED8 RID: 7896
		// (get) Token: 0x0600C0A9 RID: 49321 RVA: 0x001F7C36 File Offset: 0x001F5E36
		// (set) Token: 0x0600C0AA RID: 49322 RVA: 0x001F7C3E File Offset: 0x001F5E3E
		public Player.EVoipState EVoipState_0 { get; set; }

		// Token: 0x140002FE RID: 766
		// (add) Token: 0x0600C0AB RID: 49323 RVA: 0x0053C384 File Offset: 0x0053A584
		// (remove) Token: 0x0600C0AC RID: 49324 RVA: 0x0053C3BC File Offset: 0x0053A5BC
		public event Action<AudioSource> OnVoipSourceCreated
		{
			[CompilerGenerated]
			add
			{
				Action<AudioSource> action = this.action_0;
				Action<AudioSource> action2;
				do
				{
					action2 = action;
					Action<AudioSource> value2 = (Action<AudioSource>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<AudioSource>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<AudioSource> action = this.action_0;
				Action<AudioSource> action2;
				do
				{
					action2 = action;
					Action<AudioSource> value2 = (Action<AudioSource>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<AudioSource>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600C0AD RID: 49325 RVA: 0x001F7C47 File Offset: 0x001F5E47
		public void OnDestroy()
		{
			this.Dispose();
			this.compositeDisposableClass.Dispose();
		}

		// Token: 0x0600C0AE RID: 49326 RVA: 0x0053C3F4 File Offset: 0x0053A5F4
		public void InitVoip(ObservedPlayerView player, Player.EVoipState voipState)
		{
			this.bool_1 = false;
			this.observedPlayerView_0 = player;
			this.EVoipState_0 = voipState;
			if (voipState == Player.EVoipState.NotAvailable)
			{
				return;
			}
			this.OnVoipSourceCreated += this.method_4;
			this.method_2();
			this.DissonanceComms_0 = DissonanceComms.Instance;
			this.method_3();
		}

		// Token: 0x0600C0AF RID: 49327 RVA: 0x0053C444 File Offset: 0x0053A644
		public ValueTuple<bool, bool> IsHeard(in Vector3 voicePos, float sqrDistance)
		{
			if (this.DissonanceComms_0 == null)
			{
				return new ValueTuple<bool, bool>(false, false);
			}
			bool flag = this.method_5(voicePos, sqrDistance);
			return new ValueTuple<bool, bool>(flag, flag && (this.EVoipState_0 == Player.EVoipState.Available || this.EVoipState_0 == Player.EVoipState.MicrophoneFail));
		}

		// Token: 0x0600C0B0 RID: 49328 RVA: 0x001F7C5A File Offset: 0x001F5E5A
		public void Execute(ICommandMessage command)
		{
			if (command.Type == CommandMessageType.VoIP)
			{
				this.method_0(command as GClass2849);
			}
		}

		// Token: 0x0600C0B1 RID: 49329 RVA: 0x001F7C71 File Offset: 0x001F5E71
		public void Dispose()
		{
			this.bool_0 = true;
			this.OnVoipSourceCreated -= this.method_4;
			this.bool_1 = false;
		}

		// Token: 0x0600C0B2 RID: 49330 RVA: 0x001F7C93 File Offset: 0x001F5E93
		public void method_0(GClass2849 voIPCommandMessage)
		{
			this.method_1(voIPCommandMessage.VoIPState);
		}

		// Token: 0x0600C0B3 RID: 49331 RVA: 0x001F7CA1 File Offset: 0x001F5EA1
		public void method_1(Player.EVoipState voipState)
		{
			this.EVoipState_0 = voipState;
		}

		// Token: 0x0600C0B4 RID: 49332 RVA: 0x0053C490 File Offset: 0x0053A690
		public void method_2()
		{
			this.voiceBroadcastTrigger_0 = this.observedPlayerView_0.gameObject.AddComponent<VoiceBroadcastTrigger>();
			this.voiceBroadcastTrigger_0.ChannelType = CommTriggerTarget.Self;
			this.soundSettingsControllerClass = Singleton<SharedGameSettingsClass>.Instance.Sound.Settings;
			this.voiceBroadcastTrigger_0.ActivationFader.FadeIn = TimeSpan.FromMilliseconds(50.0);
			this.voiceBroadcastTrigger_0.ActivationFader.FadeOut = TimeSpan.FromMilliseconds(150.0);
			this.compositeDisposableClass.BindState<int>(this.soundSettingsControllerClass.VoiceChatVolume, new Action<int>(this.method_6));
		}

		// Token: 0x0600C0B5 RID: 49333 RVA: 0x001F7CAA File Offset: 0x001F5EAA
		public void method_3()
		{
			DissonanceComms dissonanceComms = this.DissonanceComms_0;
			if (dissonanceComms == null)
			{
				return;
			}
			dissonanceComms.TrackPlayerPosition(this);
		}

		// Token: 0x0600C0B6 RID: 49334 RVA: 0x0053C534 File Offset: 0x0053A734
		public void method_4(AudioSource source)
		{
			if (this.bool_1)
			{
				return;
			}
			this.VoipEftSource = MonoBehaviourSingleton<BetterAudio>.Instance.CreateBetterSource<SimpleSource>(source, BetterAudio.AudioSourceGroupType.Voip, true, true);
			if (this.VoipEftSource == null)
			{
				GClass722.Instance.LogError("Voip source for player : " + this.observedPlayerView_0.ProfileId + " not initialized", Array.Empty<object>());
				return;
			}
			this.VoipEftSource.SetBaseVolume(this.voiceBroadcastTrigger_0.ActivationFader.Volume);
			this.VoipEftSource.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.VoipMixer);
			this.VoipEftSource.SetRolloff(this.float_2);
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.observedPlayerView_0, this.VoipEftSource, false);
			this.bool_1 = true;
		}

		// Token: 0x0600C0B7 RID: 49335 RVA: 0x001F7CBD File Offset: 0x001F5EBD
		public void SetRolloff(float rolloff)
		{
			this.float_2 = rolloff;
			if (this.VoipEftSource != null)
			{
				this.VoipEftSource.SetRolloff(rolloff);
			}
		}

		// Token: 0x0600C0B8 RID: 49336 RVA: 0x0053C5F4 File Offset: 0x0053A7F4
		public bool method_5(in Vector3 voicePos, float sqrDistance)
		{
			return (((IDissonancePlayer)this).Position - voicePos).sqrMagnitude <= sqrDistance;
		}

		// Token: 0x0600C0BA RID: 49338 RVA: 0x0053C670 File Offset: 0x0053A870
		[CompilerGenerated]
		public void method_6(int value)
		{
			float num = (float)value / 100f;
			this.voiceBroadcastTrigger_0.ActivationFader.Volume = num;
			if (this.VoipEftSource != null)
			{
				this.VoipEftSource.SetBaseVolume(num);
			}
		}

		// Token: 0x040098F2 RID: 39154
		private const float float_0 = 50f;

		// Token: 0x040098F3 RID: 39155
		private const float float_1 = 150f;

		// Token: 0x040098F4 RID: 39156
		private AudioSource audioSource_0;

		// Token: 0x040098F5 RID: 39157
		[CompilerGenerated]
		private BetterSource betterSource_0;

		// Token: 0x040098F6 RID: 39158
		[CompilerGenerated]
		private IPlayerVoipController iplayerVoipController_0;

		// Token: 0x040098F7 RID: 39159
		private ObservedPlayerView observedPlayerView_0;

		// Token: 0x040098F8 RID: 39160
		private VoiceBroadcastTrigger voiceBroadcastTrigger_0;

		// Token: 0x040098F9 RID: 39161
		private SoundSettingsControllerClass soundSettingsControllerClass;

		// Token: 0x040098FA RID: 39162
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x040098FB RID: 39163
		[CompilerGenerated]
		private DissonanceComms dissonanceComms_0;

		// Token: 0x040098FC RID: 39164
		[CompilerGenerated]
		private Player.EVoipState evoipState_0;

		// Token: 0x040098FD RID: 39165
		private bool bool_0;

		// Token: 0x040098FE RID: 39166
		private bool bool_1;

		// Token: 0x040098FF RID: 39167
		private float float_2 = 60f;

		// Token: 0x04009900 RID: 39168
		[CompilerGenerated]
		private Action<AudioSource> action_0 = new Action<AudioSource>(ObservedPlayerVoIP.Class2200.class2200_0.method_0);

		// Token: 0x02002FB5 RID: 12213
		[CompilerGenerated]
		[Serializable]
		public class Class2200
		{
			// Token: 0x060139BD RID: 80317 RVA: 0x0024CD82 File Offset: 0x0024AF82
			public void method_0(AudioSource source)
			{
			}

			// Token: 0x040106B5 RID: 67253
			public static readonly ObservedPlayerVoIP.Class2200 class2200_0 = new ObservedPlayerVoIP.Class2200();

			// Token: 0x040106B6 RID: 67254
			public static Action<AudioSource> action_0;
		}
	}
}
