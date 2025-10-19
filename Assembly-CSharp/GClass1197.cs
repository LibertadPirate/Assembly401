using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using EFT;
using EFT.EnvironmentEffect;
using EFT.HealthSystem;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000B65 RID: 2917
public class GClass1197 : GInterface108
{
	// Token: 0x06005C13 RID: 23571 RVA: 0x001B5BB4 File Offset: 0x001B3DB4
	public GClass1197()
	{
		AudioMixerGroup audioMixerGroup = MonoBehaviourSingleton<BetterAudio>.Instance.Master.FindMatchingGroups("EventRadio").First<AudioMixerGroup>();
		this.AudioMixer_0 = ((audioMixerGroup != null) ? audioMixerGroup.audioMixer : null);
	}

	// Token: 0x17000D49 RID: 3401
	// (get) Token: 0x06005C14 RID: 23572 RVA: 0x001B5BE7 File Offset: 0x001B3DE7
	// (set) Token: 0x06005C15 RID: 23573 RVA: 0x001B5BEF File Offset: 0x001B3DEF
	public bool IsRunning { get; set; }

	// Token: 0x06005C16 RID: 23574 RVA: 0x001B5BF8 File Offset: 0x001B3DF8
	public void Run()
	{
		this.method_0().HandleExceptions();
	}

	// Token: 0x06005C17 RID: 23575 RVA: 0x003F241C File Offset: 0x003F061C
	public Task method_0()
	{
		GClass1197.Struct223 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1197_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1197.Struct223>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06005C18 RID: 23576 RVA: 0x003F2460 File Offset: 0x003F0660
	public Task<T> method_1<T>(string path, CancellationToken cancellationToken) where T : UnityEngine.Object
	{
		GClass1197.Struct224<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.path = path;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1197.Struct224<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06005C19 RID: 23577 RVA: 0x003F24AC File Offset: 0x003F06AC
	public void method_2()
	{
		GameWorld instance = Singleton<GameWorld>.Instance;
		if (instance == null)
		{
			return;
		}
		Player mainPlayer = instance.MainPlayer;
		if (mainPlayer == null)
		{
			instance.OnPersonAdd += this.method_3;
		}
		else
		{
			this.method_3(mainPlayer);
		}
		EnvironmentManager.Instance.OnPlayerEnvironmentChanged += this.method_8;
	}

	// Token: 0x06005C1A RID: 23578 RVA: 0x001B5C05 File Offset: 0x001B3E05
	public void method_3(IPlayer player)
	{
		if (!player.IsYourPlayer)
		{
			return;
		}
		this.IhealthController_0 = player.HealthController;
		this.String_7 = player.ProfileId;
		this.IhealthController_0.EffectStartedEvent += this.method_7;
	}

	// Token: 0x06005C1B RID: 23579 RVA: 0x003F250C File Offset: 0x003F070C
	public void method_4()
	{
		if (this.EventObject_0 == null || !MonoBehaviourSingleton<BetterAudio>.Instantiated || GamePlayerOwner.MyPlayer == null || !this.method_5())
		{
			return;
		}
		if (!GClass2313.IsInRange(this.EventObject_0.transform.position, 100f))
		{
			return;
		}
		MonoBehaviourSingleton<BetterAudio>.Instance.PlayNonspatial(this.AudioClip_0, BetterAudio.AudioSourceGroupType.NonspatialBypass, 0f, 0.5f, null);
	}

	// Token: 0x06005C1C RID: 23580 RVA: 0x003F2580 File Offset: 0x003F0780
	public bool method_5()
	{
		RunddansControllerAbstractClass runddansControllerAbstractClass;
		TransitControllerAbstractClass transitControllerAbstractClass;
		TransitDataClass transitDataClass;
		return RunddansControllerAbstractClass.Exist<RunddansControllerAbstractClass>(out runddansControllerAbstractClass) && runddansControllerAbstractClass.IsValid<TransitControllerAbstractClass>(GamePlayerOwner.MyPlayer, out transitControllerAbstractClass, out transitDataClass) && transitDataClass.events;
	}

	// Token: 0x06005C1D RID: 23581 RVA: 0x003F25B0 File Offset: 0x003F07B0
	public void method_6(GClass3574 interactionEvent)
	{
		if (interactionEvent.InteractionTag != "Generator/Repair")
		{
			return;
		}
		Player myPlayer = GamePlayerOwner.MyPlayer;
		if (myPlayer == null || !myPlayer.HealthController.IsAlive)
		{
			return;
		}
		if (interactionEvent.InteractionStatus == EInteractionStatus.Started)
		{
			myPlayer.PlayInteractionSound(this.AudioClip_1, 1f, true, true);
			return;
		}
		myPlayer.StopInteractionSound(0.1f);
	}

	// Token: 0x06005C1E RID: 23582 RVA: 0x003F2614 File Offset: 0x003F0814
	public void Stop()
	{
		this.IsRunning = false;
		this.method_11();
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
		try
		{
			CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
			if (cancellationTokenSource_ != null)
			{
				cancellationTokenSource_.Cancel();
			}
			CancellationTokenSource cancellationTokenSource_2 = this.CancellationTokenSource_0;
			if (cancellationTokenSource_2 != null)
			{
				cancellationTokenSource_2.Dispose();
			}
		}
		catch (ObjectDisposedException)
		{
			Debug.Log("RunddansEventAudioPlayer token source is disposed");
		}
		if (this.EventObject_0 != null)
		{
			this.EventObject_0.OnFinish -= this.method_4;
			this.EventObject_0.OnStateChanged -= this.method_9;
		}
		if (this.IhealthController_0 != null)
		{
			this.IhealthController_0.EffectStartedEvent -= this.method_7;
		}
		if (EnvironmentManager.Instance != null)
		{
			EnvironmentManager.Instance.OnPlayerEnvironmentChanged -= this.method_8;
		}
	}

	// Token: 0x06005C1F RID: 23583 RVA: 0x003F2708 File Offset: 0x003F0908
	public void method_7(IEffect healthEffect)
	{
		if (!(healthEffect is GInterface372))
		{
			return;
		}
		if (Time.realtimeSinceStartup < this.Float_10)
		{
			return;
		}
		Player myPlayer = GamePlayerOwner.MyPlayer;
		PhraseSpeakerClass speaker = Singleton<GameWorld>.Instance.SpeakerManager.GetSpeaker(myPlayer.PlayerId);
		if (speaker != null)
		{
			speaker.PlayExternal(this.TagBank_0, EPhraseTrigger.Frozen, (ETagStatus)0, null);
		}
		this.Float_10 = Time.realtimeSinceStartup + 30f;
	}

	// Token: 0x06005C20 RID: 23584 RVA: 0x001B5C3F File Offset: 0x001B3E3F
	public void method_8(string profileID, EnvironmentType environment)
	{
		if (this.String_7 != profileID)
		{
			return;
		}
		if (environment == EnvironmentType.Indoor)
		{
			this.Float_10 = Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06005C21 RID: 23585 RVA: 0x001B5C5F File Offset: 0x001B3E5F
	public void method_9(EventObject.EState state)
	{
		this.method_10(state);
	}

	// Token: 0x06005C22 RID: 23586 RVA: 0x003F2778 File Offset: 0x003F0978
	public void method_10(EventObject.EState state)
	{
		if (this.Estate_0 == state)
		{
			return;
		}
		this.AudioMixer_0.DOKill(false);
		bool flag = state == EventObject.EState.Running;
		float endValue = flag ? 0f : -80f;
		float endValue2 = flag ? 1f : 0.1f;
		float duration = flag ? 1f : 3f;
		float duration2 = flag ? 2f : 2f;
		this.AudioMixer_0.DOSetFloat("EventRadioVolume", endValue, duration);
		this.AudioMixer_0.DOSetFloat("EventRadioPitch", endValue2, duration2);
		this.Estate_0 = state;
	}

	// Token: 0x06005C23 RID: 23587 RVA: 0x003F280C File Offset: 0x003F0A0C
	public void method_11()
	{
		if (this.AudioMixer_0 == null)
		{
			Debug.LogError("Event mixer EventRadio is null!");
			return;
		}
		this.AudioMixer_0.DOKill(false);
		this.AudioMixer_0.SetFloat("EventRadioVolume", -80f);
		this.AudioMixer_0.SetFloat("EventRadioPitch", 0.1f);
	}

	// Token: 0x04005144 RID: 20804
	[NonSerialized]
	public const string String_0 = "Audio/Events/Runddans/runddans_quest_done";

	// Token: 0x04005145 RID: 20805
	[NonSerialized]
	public const string String_1 = "Audio/Events/Runddans/generator_repair_loop";

	// Token: 0x04005146 RID: 20806
	[NonSerialized]
	public const string String_2 = "Audio/Events/Runddans/FrozenBuff/RunddansFrozenBuffSoundBank";

	// Token: 0x04005147 RID: 20807
	[NonSerialized]
	public const string String_3 = "EventRadio";

	// Token: 0x04005148 RID: 20808
	[NonSerialized]
	public const string String_4 = "EventRadioVolume";

	// Token: 0x04005149 RID: 20809
	[NonSerialized]
	public const string String_5 = "EventRadioPitch";

	// Token: 0x0400514A RID: 20810
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x0400514B RID: 20811
	[NonSerialized]
	public const float Float_1 = 2f;

	// Token: 0x0400514C RID: 20812
	[NonSerialized]
	public const float Float_2 = 3f;

	// Token: 0x0400514D RID: 20813
	[NonSerialized]
	public const float Float_3 = 2f;

	// Token: 0x0400514E RID: 20814
	[NonSerialized]
	public const float Float_4 = -80f;

	// Token: 0x0400514F RID: 20815
	[NonSerialized]
	public const float Float_5 = 0.1f;

	// Token: 0x04005150 RID: 20816
	[NonSerialized]
	public const float Float_6 = 0f;

	// Token: 0x04005151 RID: 20817
	[NonSerialized]
	public const float Float_7 = 1f;

	// Token: 0x04005152 RID: 20818
	[NonSerialized]
	public const float Float_8 = 100f;

	// Token: 0x04005153 RID: 20819
	[NonSerialized]
	public const float Float_9 = 30f;

	// Token: 0x04005154 RID: 20820
	[NonSerialized]
	public const string String_6 = "Generator/Repair";

	// Token: 0x04005155 RID: 20821
	[NonSerialized]
	public AudioMixer AudioMixer_0;

	// Token: 0x04005156 RID: 20822
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04005157 RID: 20823
	[NonSerialized]
	public EventObject.EState Estate_0;

	// Token: 0x04005158 RID: 20824
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04005159 RID: 20825
	[NonSerialized]
	public AudioClip AudioClip_0;

	// Token: 0x0400515A RID: 20826
	[NonSerialized]
	public AudioClip AudioClip_1;

	// Token: 0x0400515B RID: 20827
	[NonSerialized]
	public TagBank TagBank_0;

	// Token: 0x0400515C RID: 20828
	[NonSerialized]
	public EventObject EventObject_0;

	// Token: 0x0400515D RID: 20829
	[NonSerialized]
	public float Float_10;

	// Token: 0x0400515E RID: 20830
	[NonSerialized]
	public string String_7;

	// Token: 0x0400515F RID: 20831
	[NonSerialized]
	public IHealthController IhealthController_0;

	// Token: 0x04005160 RID: 20832
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04005161 RID: 20833
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
