using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using CommonAssets.Scripts.ArtilleryShelling.Client;
using CommonAssets.Scripts.ArtilleryShelling.Client.Audio;
using EFT;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using UnityEngine;

// Token: 0x02000E6B RID: 3691
public class GClass1513 : IDisposable
{
	// Token: 0x0600723B RID: 29243 RVA: 0x001C4AAE File Offset: 0x001C2CAE
	public GClass1513(IReadOnlyDictionary<int, ArtilleryProjectileClient> activeClientProjectiles)
	{
		this.IreadOnlyDictionary_0 = activeClientProjectiles;
		this.StaticManager_0 = StaticManager.Instance;
		this.IEasyAssets = Singleton<IEasyAssets>.Instance;
	}

	// Token: 0x0600723C RID: 29244 RVA: 0x0044F04C File Offset: 0x0044D24C
	public Task Init()
	{
		GClass1513.Struct260 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1513_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1513.Struct260>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600723D RID: 29245 RVA: 0x0044F090 File Offset: 0x0044D290
	public Task<ArtilleryShellingSoundsSO> method_0()
	{
		GClass1513.Struct261 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ArtilleryShellingSoundsSO>.Create();
		@struct.gclass1513_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1513.Struct261>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600723E RID: 29246 RVA: 0x0044F0D4 File Offset: 0x0044D2D4
	public void method_1()
	{
		GlobalEventHandlerClass instance = GlobalEventHandlerClass.Instance;
		this.Action_0 = instance.SubscribeOnEvent<GClass3577>(new Action<GClass3577>(this.method_2));
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, instance.SubscribeOnEvent<GClass3578>(new Action<GClass3578>(this.method_8)));
		this.Action_0 = (Action)Delegate.Combine(this.Action_0, instance.SubscribeOnEvent<InitShellingProjectileFlyEvent>(new Action<InitShellingProjectileFlyEvent>(this.method_9)));
	}

	// Token: 0x0600723F RID: 29247 RVA: 0x0044F150 File Offset: 0x0044D350
	public void method_2(GClass3577 createEvent)
	{
		float distanceToListener = CameraClass.Instance.Distance(createEvent.StartPosition);
		this.method_3(createEvent.StartPosition, distanceToListener);
	}

	// Token: 0x06007240 RID: 29248 RVA: 0x0044F17C File Offset: 0x0044D37C
	public void method_3(Vector3 startPosition, float distanceToListener)
	{
		float delay = GClass2313.CalculateSoundDelay(distanceToListener);
		this.StaticManager_0.StartCoroutine(this.method_4(delay, startPosition, distanceToListener));
	}

	// Token: 0x06007241 RID: 29249 RVA: 0x001C4AE9 File Offset: 0x001C2CE9
	public IEnumerator method_4(float delay, Vector3 startPosition, float distanceToListener)
	{
		GClass1513.Class1005 @class = new GClass1513.Class1005(0);
		@class.gclass1513_0 = this;
		@class.delay = delay;
		@class.startPosition = startPosition;
		@class.distanceToListener = distanceToListener;
		return @class;
	}

	// Token: 0x06007242 RID: 29250 RVA: 0x0044F1A8 File Offset: 0x0044D3A8
	public void method_5(Vector3 startPosition, float distanceToListener)
	{
		AudioMultipleClipContainer mortarShots = this.ArtilleryShellingSoundsSO_0.mortarShots;
		BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(startPosition, mortarShots.GetClip(), distanceToListener, BetterAudio.AudioSourceGroupType.Gunshots, mortarShots.GetMaxDistance(), mortarShots.GetVolume(), EOcclusionTest.None, MonoBehaviourSingleton<BetterAudio>.Instance.CommonAmbientOutEffectsMixer, true);
		if (betterSource == null)
		{
			return;
		}
		Vector2 mortarShotPitchRange = this.ArtilleryShellingSoundsSO_0.mortarShotPitchRange;
		float pitch = UnityEngine.Random.Range(mortarShotPitchRange.x, mortarShotPitchRange.y);
		betterSource.SetPitch(pitch);
	}

	// Token: 0x06007243 RID: 29251 RVA: 0x0044F21C File Offset: 0x0044D41C
	public void method_6(BetterSource source, AudioClip clip, float rolloff, float volume, float pitch, Transform parent)
	{
		source.StartTrackingPosition(parent, default(Vector3));
		source.Loop = false;
		source.EnableSpatialization = false;
		source.source1.dopplerLevel = this.ArtilleryShellingSoundsSO_0.shellWhistleDopplerLevel;
		source.source1.rolloffMode = AudioRolloffMode.Custom;
		source.source1.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this.ArtilleryShellingSoundsSO_0.whistleRolloffCurve);
		source.SetPitch(pitch);
		source.SetRolloff(rolloff);
		source.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.CommonAmbientOutEffectsMixer);
		source.Play(clip, null, 1f, volume, true, false);
	}

	// Token: 0x06007244 RID: 29252 RVA: 0x001C4B0D File Offset: 0x001C2D0D
	public IEnumerator method_7(BetterSource source, int projectileID, IAudioClipContainer clipContainer, Vector3 startPos, Vector3 endPos, float speed)
	{
		GClass1513.Class1006 @class = new GClass1513.Class1006(0);
		@class.gclass1513_0 = this;
		@class.source = source;
		@class.projectileID = projectileID;
		@class.clipContainer = clipContainer;
		@class.startPos = startPos;
		@class.endPos = endPos;
		@class.speed = speed;
		return @class;
	}

	// Token: 0x06007245 RID: 29253 RVA: 0x0044F2B4 File Offset: 0x0044D4B4
	public void method_8(GClass3578 explosionEvent)
	{
		GClass1513.Class1004 @class = new GClass1513.Class1004();
		@class.gclass1513_0 = this;
		@class.projectileID = explosionEvent.ProjectileID;
		if (!this.Dictionary_0.TryGetValue(@class.projectileID, out @class.source))
		{
			return;
		}
		@class.source.StopTrackingPosition();
		if (@class.source.VolumeFadeOut(0.3f, new Action(@class.method_0)))
		{
			return;
		}
		this.method_10(@class.projectileID, @class.source);
	}

	// Token: 0x06007246 RID: 29254 RVA: 0x0044F330 File Offset: 0x0044D530
	public void method_9(InitShellingProjectileFlyEvent flyEvent)
	{
		int projectileID = flyEvent.ProjectileID;
		BetterSource source = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Environment, true, true);
		AudioMultipleClipContainer shellWhistleLoop = this.ArtilleryShellingSoundsSO_0.shellWhistleLoop;
		this.method_12(projectileID);
		this.Dictionary_1[projectileID] = this.StaticManager_0.StartCoroutine(this.method_7(source, projectileID, shellWhistleLoop, flyEvent.StartPosition, flyEvent.EndPosition, flyEvent.Speed));
		this.Dictionary_0[flyEvent.ProjectileID] = source;
	}

	// Token: 0x06007247 RID: 29255 RVA: 0x001C4B49 File Offset: 0x001C2D49
	public void method_10(int id, BetterSource source)
	{
		this.method_12(id);
		this.Dictionary_0.Remove(id);
		this.method_11(source);
	}

	// Token: 0x06007248 RID: 29256 RVA: 0x001C4B66 File Offset: 0x001C2D66
	public void method_11(BetterSource source)
	{
		if (source == null)
		{
			return;
		}
		source.StopTrackingPosition();
		source.source1.Stop();
		source.source1.dopplerLevel = 0f;
		source.Loop = false;
		source.Release();
	}

	// Token: 0x06007249 RID: 29257 RVA: 0x0044F3AC File Offset: 0x0044D5AC
	public void method_12(int projectileID)
	{
		Coroutine coroutine;
		if (this.Dictionary_1.TryGetValue(projectileID, out coroutine) && this.StaticManager_0 != null)
		{
			this.StaticManager_0.TryStopCoroutine(ref coroutine);
		}
		this.Dictionary_1[projectileID] = null;
	}

	// Token: 0x0600724A RID: 29258 RVA: 0x001C4BA0 File Offset: 0x001C2DA0
	public void method_13()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x0600724B RID: 29259 RVA: 0x0044F3F4 File Offset: 0x0044D5F4
	public void Dispose()
	{
		this.method_13();
		foreach (KeyValuePair<int, BetterSource> keyValuePair in this.Dictionary_0)
		{
			int num;
			BetterSource betterSource;
			keyValuePair.Deconstruct(out num, out betterSource);
			BetterSource source = betterSource;
			this.method_11(source);
		}
		this.Dictionary_0.Clear();
		DependencyGraphClass<IEasyBundle>.GClass1661 gclass1661_ = this.Gclass1661_0;
		if (gclass1661_ != null)
		{
			gclass1661_.Release();
		}
		this.Bool_0 = true;
	}

	// Token: 0x0600724C RID: 29260 RVA: 0x0044F480 File Offset: 0x0044D680
	public ~GClass1513()
	{
		this.Dispose();
	}

	// Token: 0x04006346 RID: 25414
	[NonSerialized]
	public const float Float_0 = 0.3f;

	// Token: 0x04006347 RID: 25415
	[NonSerialized]
	public StaticManager StaticManager_0;

	// Token: 0x04006348 RID: 25416
	[NonSerialized]
	public IEasyAssets IEasyAssets;

	// Token: 0x04006349 RID: 25417
	[NonSerialized]
	public IReadOnlyDictionary<int, ArtilleryProjectileClient> IreadOnlyDictionary_0;

	// Token: 0x0400634A RID: 25418
	[NonSerialized]
	public Dictionary<int, BetterSource> Dictionary_0 = new Dictionary<int, BetterSource>();

	// Token: 0x0400634B RID: 25419
	[NonSerialized]
	public Dictionary<int, Coroutine> Dictionary_1 = new Dictionary<int, Coroutine>();

	// Token: 0x0400634C RID: 25420
	[NonSerialized]
	public DependencyGraphClass<IEasyBundle>.GClass1661 Gclass1661_0;

	// Token: 0x0400634D RID: 25421
	[NonSerialized]
	public ArtilleryShellingSoundsSO ArtilleryShellingSoundsSO_0;

	// Token: 0x0400634E RID: 25422
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400634F RID: 25423
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0200282C RID: 10284
	[CompilerGenerated]
	public class Class1004
	{
		// Token: 0x06011F30 RID: 73520 RVA: 0x0023B194 File Offset: 0x00239394
		public void method_0()
		{
			this.gclass1513_0.method_10(this.projectileID, this.source);
		}

		// Token: 0x0400E766 RID: 59238
		public GClass1513 gclass1513_0;

		// Token: 0x0400E767 RID: 59239
		public int projectileID;

		// Token: 0x0400E768 RID: 59240
		public BetterSource source;
	}
}
