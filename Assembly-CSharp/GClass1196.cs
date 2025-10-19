using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.EnvironmentEffect;
using EFT.GlobalEvents;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000B62 RID: 2914
public class GClass1196 : GInterface108
{
	// Token: 0x17000D47 RID: 3399
	// (get) Token: 0x06005C03 RID: 23555 RVA: 0x001B5B54 File Offset: 0x001B3D54
	// (set) Token: 0x06005C04 RID: 23556 RVA: 0x001B5B5C File Offset: 0x001B3D5C
	public bool IsRunning { get; set; }

	// Token: 0x06005C05 RID: 23557 RVA: 0x001B5B65 File Offset: 0x001B3D65
	public void Run()
	{
		if (this.IsRunning)
		{
			Debug.Log("HalloweenInfectedEventAudioPlayer is already running");
			return;
		}
		this.IsRunning = true;
		this.method_0().HandleExceptions();
	}

	// Token: 0x06005C06 RID: 23558 RVA: 0x003F2144 File Offset: 0x003F0344
	public Task method_0()
	{
		GClass1196.Struct221 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1196_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1196.Struct221>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06005C07 RID: 23559 RVA: 0x003F2188 File Offset: 0x003F0388
	public Task<SoundBank> method_1(string path, CancellationToken cancellationToken)
	{
		GClass1196.Struct222 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<SoundBank>.Create();
		@struct.path = path;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1196.Struct222>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06005C08 RID: 23560 RVA: 0x003F21D4 File Offset: 0x003F03D4
	public void Stop()
	{
		if (!this.IsRunning)
		{
			return;
		}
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
			Debug.Log("HalloweenInfectedEventAudioPlayer token source is disposed");
		}
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.IsRunning = false;
	}

	// Token: 0x06005C09 RID: 23561 RVA: 0x003F2244 File Offset: 0x003F0444
	public void method_2(BotsCrowdSpawnEvent spawnEvent)
	{
		Vector3 position = GamePlayerOwner.MyPlayer.Position;
		string profileID = spawnEvent.ProfileID;
		IPlayerOwner everExistedBridgeByProfileID = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(profileID);
		Vector3 position2 = everExistedBridgeByProfileID.iPlayer.Position;
		float num = Vector3.Distance(position, position2);
		float radius = Mathf.Lerp(100f, 1f, Mathf.Clamp01(num / 100f));
		HashSet<Vector3> hashSet = this.method_3(position2, radius, 10);
		EnvironmentManager instance = EnvironmentManager.Instance;
		EnvironmentType environment = EnvironmentType.Outdoor;
		if (instance != null)
		{
			environment = (everExistedBridgeByProfileID.iPlayer.IsYourPlayer ? instance.Environment : instance.GetPlayerCurrentEnvironmentType(profileID));
		}
		foreach (Vector3 position3 in hashSet)
		{
			this.method_4(position3, num, environment);
		}
	}

	// Token: 0x06005C0A RID: 23562 RVA: 0x003F2324 File Offset: 0x003F0524
	public HashSet<Vector3> method_3(Vector3 center, float radius, int pointsCount)
	{
		this.HashSet_0.Clear();
		for (int i = 0; i < pointsCount; i++)
		{
			float f = 6.2831855f * (float)i / (float)pointsCount;
			float num = Mathf.Cos(f) * radius;
			float num2 = Mathf.Sin(f) * radius;
			Vector3 item = new Vector3(center.x + num, center.y, center.z + num2);
			this.HashSet_0.Add(item);
		}
		return this.HashSet_0;
	}

	// Token: 0x06005C0B RID: 23563 RVA: 0x003F2394 File Offset: 0x003F0594
	public void method_4(Vector3 position, float distanceToMyPlayer, EnvironmentType environment)
	{
		if (this.SoundBank_0.Environments.Length == 0)
		{
			Debug.LogError("HalloweenInfectedEventAudioPlayer sound bank _zombieCrowdSoundBank is empty");
			return;
		}
		BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
		if (instance == null)
		{
			Debug.LogError("BetterAudio not exist!");
			return;
		}
		AudioMixerGroup forceMixerGroup = (environment == EnvironmentType.Indoor) ? instance.CommonAmbientInEffectsMixer : instance.CommonAmbientOutEffectsMixer;
		float delay = this.Vector2_0.Random(false);
		instance.PlayAtPointDelayed(position, this.SoundBank_0, this.SoundBank_0.SourceType, distanceToMyPlayer, delay, 1f, distanceToMyPlayer, environment, EOcclusionTest.None, false, forceMixerGroup);
	}

	// Token: 0x0400513B RID: 20795
	[NonSerialized]
	public const string String_0 = "Audio/Events/InfectedEvent/ZombieAttackEventScreams";

	// Token: 0x0400513C RID: 20796
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x0400513D RID: 20797
	[NonSerialized]
	public const float Float_0 = 100f;

	// Token: 0x0400513E RID: 20798
	[NonSerialized]
	public HashSet<Vector3> HashSet_0 = new HashSet<Vector3>();

	// Token: 0x0400513F RID: 20799
	[NonSerialized]
	public Vector2 Vector2_0 = new Vector2(0.1f, 1f);

	// Token: 0x04005140 RID: 20800
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x04005141 RID: 20801
	[NonSerialized]
	public SoundBank SoundBank_0;

	// Token: 0x04005142 RID: 20802
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04005143 RID: 20803
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
