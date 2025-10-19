using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000787 RID: 1927
public class InteractiveSubscriber : MonoBehaviour
{
	// Token: 0x06003FF2 RID: 16370 RVA: 0x0036BB94 File Offset: 0x00369D94
	public virtual void Start()
	{
		if (this.Subscribee != null)
		{
			this.Subscribee.OnDoorStateChanged += this.OnStatusChangedHandler;
		}
		this.OnStatusChangedHandler(this.Subscribee, this.Subscribee.DoorState, this.Subscribee.DoorState);
	}

	// Token: 0x06003FF3 RID: 16371 RVA: 0x001A231E File Offset: 0x001A051E
	public virtual void OnStatusChangedHandler(WorldInteractiveObject subscribee, EDoorState previous, EDoorState next)
	{
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		this.action_0 = null;
		this.ViewsSetActive(next);
		this.PlaySounds(previous, next);
	}

	// Token: 0x06003FF4 RID: 16372 RVA: 0x0036BBEC File Offset: 0x00369DEC
	public void PlaySounds(EDoorState fromState, EDoorState state)
	{
		InteractiveSubscriber.PlaySettings[] sounds = this.Sounds;
		for (int i = 0; i < sounds.Length; i++)
		{
			InteractiveSubscriber.Class552 @class = new InteractiveSubscriber.Class552();
			@class.interactiveSubscriber_0 = this;
			@class.sound = sounds[i];
			if ((state & @class.sound.State) != EDoorState.None)
			{
				if (@class.sound.Loop)
				{
					InteractiveSubscriber.Class553 class2 = new InteractiveSubscriber.Class553();
					class2.class552_0 = @class;
					if (class2.class552_0.sound.Source)
					{
						if (Singleton<GameWorld>.Instance.AudioSourceCulling != null)
						{
							Singleton<GameWorld>.Instance.AudioSourceCulling.Remove(class2.class552_0.sound.Source.source1);
						}
						class2.class552_0.sound.Source.Release();
					}
					class2.class552_0.sound.Source = Singleton<BetterAudio>.Instance.GetSource(class2.class552_0.sound.groupType, false, true);
					if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
					{
						MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, class2.class552_0.sound.Source, class2.class552_0.sound.occlusionTest, 30000f, default(Vector3), true);
					}
					class2.class552_0.sound.Source.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.CommonAmbientEffectsMixer);
					class2.class552_0.sound.Source.transform.SetPositionAndRotation(base.transform.position, base.transform.rotation);
					class2.class552_0.sound.Source.StartTrackingPosition(base.transform, default(Vector3));
					class2.class552_0.sound.Source.Loop = class2.class552_0.sound.Loop;
					class2.class552_0.sound.Source.source1.spatialBlend = class2.class552_0.sound.SpatialBlend;
					class2.class552_0.sound.Source.source1.clip = class2.class552_0.sound.Clip;
					class2.class552_0.sound.Source.SetRolloff((float)class2.class552_0.sound.MaxDistance);
					class2.class552_0.sound.Source.EnableSpatialization = class2.class552_0.sound.Spatialize;
					class2.closureSound = class2.class552_0.sound;
					this.WaitSeconds(class2.class552_0.sound.StartDelay, new Action(class2.method_0));
				}
				else if (this.QueuePlayer != null)
				{
					this.QueuePlayer.Play(@class.sound.Clip);
				}
				else if (@class.sound.FromState != EDoorState.None && (fromState & @class.sound.FromState) != EDoorState.None)
				{
					InteractiveSubscriber.Class554 class3 = new InteractiveSubscriber.Class554();
					class3.class552_0 = @class;
					class3.closureSound = class3.class552_0.sound;
					this.WaitSeconds(class3.class552_0.sound.StartDelay, new Action(class3.method_0));
				}
			}
			else
			{
				InteractiveSubscriber.Class555 class4 = new InteractiveSubscriber.Class555();
				class4.closureSound = @class.sound;
				class4.closureSource = class4.closureSound.Source;
				this.WaitSeconds(@class.sound.EndDelay, new Action(class4.method_0));
			}
		}
	}

	// Token: 0x06003FF5 RID: 16373 RVA: 0x0036BF7C File Offset: 0x0036A17C
	public virtual void ViewsSetActive(EDoorState state)
	{
		foreach (InteractiveSubscriber.ViewPerState viewPerState in this.Views)
		{
			if (viewPerState.EnableDisable)
			{
				bool flag = (state & viewPerState.State) > EDoorState.None;
				if (viewPerState.EnableContentInCoroutine)
				{
					InteractiveSubscriber.Class550 @class = new InteractiveSubscriber.Class550();
					@class.interactiveSubscriber_0 = this;
					@class.c = base.StartCoroutine(this.method_0(viewPerState.GameObject.transform, flag));
					this.action_0 = (Action)Delegate.Combine(this.action_0, new Action(@class.method_0));
				}
				else
				{
					viewPerState.GameObject.SetActive(flag);
				}
			}
			if (viewPerState.Spin.sqrMagnitude > 0f && (state & viewPerState.State) != EDoorState.None)
			{
				InteractiveSubscriber.Class551 class2 = new InteractiveSubscriber.Class551();
				class2.interactiveSubscriber_0 = this;
				class2.c = base.StartCoroutine(this.method_1(viewPerState.GameObject.transform, viewPerState.Spin));
				this.action_0 = (Action)Delegate.Combine(this.action_0, new Action(class2.method_0));
			}
		}
	}

	// Token: 0x06003FF6 RID: 16374 RVA: 0x001A2347 File Offset: 0x001A0547
	public IEnumerator method_0(Transform parent, bool isActive)
	{
		InteractiveSubscriber.Class556 @class = new InteractiveSubscriber.Class556(0);
		@class.parent = parent;
		@class.isActive = isActive;
		return @class;
	}

	// Token: 0x06003FF7 RID: 16375 RVA: 0x001A235D File Offset: 0x001A055D
	public void OnDestroy()
	{
		if (this.Subscribee != null)
		{
			this.Subscribee.OnDoorStateChanged -= this.OnStatusChangedHandler;
		}
	}

	// Token: 0x06003FF8 RID: 16376 RVA: 0x001A2385 File Offset: 0x001A0585
	public IEnumerator method_1(Transform t, Vector3 spin)
	{
		InteractiveSubscriber.Class557 @class = new InteractiveSubscriber.Class557(0);
		@class.t = t;
		@class.spin = spin;
		return @class;
	}

	// Token: 0x06003FF9 RID: 16377 RVA: 0x0036C098 File Offset: 0x0036A298
	public void OnDrawGizmosSelected()
	{
		foreach (InteractiveSubscriber.PlaySettings playSettings in this.Sounds)
		{
			Gizmos.color = new Color(1f, 0f, 1f, 0.1f);
			Gizmos.DrawSphere(base.transform.position, (float)playSettings.MaxDistance);
			foreach (Transform transform in playSettings.AdditionalPositions)
			{
				Gizmos.color = new Color(0f, 1f, 1f, 0.1f);
				Gizmos.DrawSphere(transform.position, (float)playSettings.MaxDistance);
			}
		}
	}

	// Token: 0x04003419 RID: 13337
	public WorldInteractiveObject Subscribee;

	// Token: 0x0400341A RID: 13338
	public QueuePlayer QueuePlayer;

	// Token: 0x0400341B RID: 13339
	public InteractiveSubscriber.ViewPerState[] Views;

	// Token: 0x0400341C RID: 13340
	public InteractiveSubscriber.PlaySettings[] Sounds;

	// Token: 0x0400341D RID: 13341
	private Action action_0;

	// Token: 0x020024B4 RID: 9396
	[Serializable]
	public class ViewPerState
	{
		// Token: 0x0400D91F RID: 55583
		[GAttribute10(typeof(EDoorState))]
		public EDoorState State;

		// Token: 0x0400D920 RID: 55584
		public GameObject GameObject;

		// Token: 0x0400D921 RID: 55585
		public bool EnableDisable = true;

		// Token: 0x0400D922 RID: 55586
		public bool EnableContentInCoroutine;

		// Token: 0x0400D923 RID: 55587
		public Vector3 Spin;
	}

	// Token: 0x020024B5 RID: 9397
	[Serializable]
	public class PlaySettings
	{
		// Token: 0x17002D86 RID: 11654
		// (get) Token: 0x0601152D RID: 70957 RVA: 0x0023411A File Offset: 0x0023231A
		// (set) Token: 0x0601152E RID: 70958 RVA: 0x00234122 File Offset: 0x00232322
		public BetterSource Source { get; set; }

		// Token: 0x0400D924 RID: 55588
		public AudioClip Clip;

		// Token: 0x0400D925 RID: 55589
		public bool Loop;

		// Token: 0x0400D926 RID: 55590
		public float Volume = 1f;

		// Token: 0x0400D927 RID: 55591
		public int MaxDistance = 100;

		// Token: 0x0400D928 RID: 55592
		public float SpatialBlend = 1f;

		// Token: 0x0400D929 RID: 55593
		public AnimationCurve CustomCurve;

		// Token: 0x0400D92A RID: 55594
		public AnimationCurve SpreadCurve;

		// Token: 0x0400D92B RID: 55595
		public float StartDelay;

		// Token: 0x0400D92C RID: 55596
		public float EndDelay;

		// Token: 0x0400D92D RID: 55597
		public float FadeOut;

		// Token: 0x0400D92E RID: 55598
		public float FadeIn;

		// Token: 0x0400D92F RID: 55599
		[GAttribute10(typeof(EDoorState))]
		public EDoorState State;

		// Token: 0x0400D930 RID: 55600
		[Header("vvv For one shot sounds only vvv")]
		[GAttribute10(typeof(EDoorState))]
		public EDoorState FromState;

		// Token: 0x0400D931 RID: 55601
		public Transform[] AdditionalPositions;

		// Token: 0x0400D932 RID: 55602
		public bool EnableAudioCulling = true;

		// Token: 0x0400D933 RID: 55603
		public bool Spatialize = true;

		// Token: 0x0400D934 RID: 55604
		public EOcclusionTest occlusionTest = EOcclusionTest.ContinuousPropagated;

		// Token: 0x0400D935 RID: 55605
		public BetterAudio.AudioSourceGroupType groupType = BetterAudio.AudioSourceGroupType.PropagatedExclusive;
	}

	// Token: 0x020024B6 RID: 9398
	[CompilerGenerated]
	[Serializable]
	public class Class549
	{
		// Token: 0x06011532 RID: 70962 RVA: 0x0023413F File Offset: 0x0023233F
		public void method_0()
		{
		}

		// Token: 0x0400D937 RID: 55607
		public static readonly InteractiveSubscriber.Class549 class549_0 = new InteractiveSubscriber.Class549();

		// Token: 0x0400D938 RID: 55608
		public static Action action_0;
	}

	// Token: 0x020024B7 RID: 9399
	[CompilerGenerated]
	public class Class550
	{
		// Token: 0x06011534 RID: 70964 RVA: 0x00234149 File Offset: 0x00232349
		public void method_0()
		{
			this.interactiveSubscriber_0.StopCoroutine(this.c);
		}

		// Token: 0x0400D939 RID: 55609
		public Coroutine c;

		// Token: 0x0400D93A RID: 55610
		public InteractiveSubscriber interactiveSubscriber_0;
	}

	// Token: 0x020024B8 RID: 9400
	[CompilerGenerated]
	public class Class551
	{
		// Token: 0x06011536 RID: 70966 RVA: 0x00234164 File Offset: 0x00232364
		public void method_0()
		{
			this.interactiveSubscriber_0.StopCoroutine(this.c);
		}

		// Token: 0x0400D93B RID: 55611
		public Coroutine c;

		// Token: 0x0400D93C RID: 55612
		public InteractiveSubscriber interactiveSubscriber_0;
	}

	// Token: 0x020024B9 RID: 9401
	[CompilerGenerated]
	public class Class552
	{
		// Token: 0x0400D93D RID: 55613
		public InteractiveSubscriber.PlaySettings sound;

		// Token: 0x0400D93E RID: 55614
		public InteractiveSubscriber interactiveSubscriber_0;
	}

	// Token: 0x020024BA RID: 9402
	[CompilerGenerated]
	public class Class553
	{
		// Token: 0x06011539 RID: 70969 RVA: 0x00658574 File Offset: 0x00656774
		public void method_0()
		{
			if (this.closureSound.Source != null)
			{
				if (this.closureSound.CustomCurve.GetDuration() > 0f)
				{
					this.closureSound.Source.source1.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this.closureSound.CustomCurve);
				}
				if (this.closureSound.SpreadCurve.GetDuration() > 0f)
				{
					this.closureSound.Source.source1.SetCustomCurve(AudioSourceCurveType.Spread, this.closureSound.SpreadCurve);
				}
				this.closureSound.Source.SetActive(true);
				this.closureSound.Source.Play(this.class552_0.sound.Clip, null, 1f, this.class552_0.sound.Volume, !this.class552_0.sound.Spatialize, false);
				if (this.closureSound.EnableAudioCulling && Singleton<GameWorld>.Instance.AudioSourceCulling != null)
				{
					Singleton<GameWorld>.Instance.AudioSourceCulling.Register(this.closureSound.Source.source1, this.closureSound.Source.Loop);
				}
				if (this.closureSound.FadeIn > 0f)
				{
					this.closureSound.Source.VolumeFadeIn(this.closureSound.FadeIn, new Action(InteractiveSubscriber.Class549.class549_0.method_0));
				}
			}
		}

		// Token: 0x0400D93F RID: 55615
		public InteractiveSubscriber.PlaySettings closureSound;

		// Token: 0x0400D940 RID: 55616
		public InteractiveSubscriber.Class552 class552_0;
	}

	// Token: 0x020024BB RID: 9403
	[CompilerGenerated]
	public class Class554
	{
		// Token: 0x0601153B RID: 70971 RVA: 0x00658700 File Offset: 0x00656900
		public void method_0()
		{
			foreach (Transform transform in this.class552_0.sound.AdditionalPositions.Concat(new Transform[]
			{
				this.class552_0.interactiveSubscriber_0.transform
			}))
			{
				Vector3 position = transform.position;
				BetterSource betterSource = Singleton<BetterAudio>.Instance.PlayAtPoint(position, this.closureSound.Clip, this.closureSound.groupType, this.closureSound.MaxDistance, this.closureSound.Volume, this.closureSound.occlusionTest, null, true, true, true, true);
				if (betterSource != null)
				{
					betterSource.source1.spatialBlend = this.closureSound.SpatialBlend;
				}
			}
		}

		// Token: 0x0400D941 RID: 55617
		public InteractiveSubscriber.PlaySettings closureSound;

		// Token: 0x0400D942 RID: 55618
		public InteractiveSubscriber.Class552 class552_0;
	}

	// Token: 0x020024BC RID: 9404
	[CompilerGenerated]
	public class Class555
	{
		// Token: 0x0601153D RID: 70973 RVA: 0x006587DC File Offset: 0x006569DC
		public void method_0()
		{
			if (this.closureSource != null)
			{
				this.closureSource.SetActive(true);
				BetterSource betterSource = this.closureSource;
				float fadeOut = this.closureSound.FadeOut;
				Action onDone;
				if ((onDone = this.action_0) == null)
				{
					onDone = (this.action_0 = new Action(this.method_1));
				}
				betterSource.VolumeFadeOut(fadeOut, onDone);
			}
		}

		// Token: 0x0601153E RID: 70974 RVA: 0x0065883C File Offset: 0x00656A3C
		public void method_1()
		{
			this.closureSound.Source = null;
			this.closureSource.Release();
			if (Singleton<GameWorld>.Instance.AudioSourceCulling != null)
			{
				Singleton<GameWorld>.Instance.AudioSourceCulling.Remove(this.closureSource.source1);
			}
			if (this.closureSound.CustomCurve.GetDuration() > 0f)
			{
				this.closureSource.source1.SetCustomCurve(AudioSourceCurveType.CustomRolloff, EFTHardSettings.Instance.SoundRolloff);
			}
			if (this.closureSound.SpreadCurve.GetDuration() > 0f)
			{
				this.closureSource.source1.SetCustomCurve(AudioSourceCurveType.Spread, EFTHardSettings.Instance.SpreadCurve);
			}
		}

		// Token: 0x0400D943 RID: 55619
		public BetterSource closureSource;

		// Token: 0x0400D944 RID: 55620
		public InteractiveSubscriber.PlaySettings closureSound;

		// Token: 0x0400D945 RID: 55621
		public Action action_0;
	}
}
