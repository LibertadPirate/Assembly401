using System;
using System.Collections;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015C9 RID: 5577
public class AirplaneLogicClass : ISynchronizableObject
{
	// Token: 0x0600B062 RID: 45154 RVA: 0x001ED5DE File Offset: 0x001EB7DE
	public AirplaneLogicClass(bool offlineServerLogic)
	{
		if (offlineServerLogic)
		{
			this.OfflineServerLogic = new OfflineAirplaneServerLogicClass();
		}
		this.offlineMode = offlineServerLogic;
	}

	// Token: 0x17001AFF RID: 6911
	// (get) Token: 0x0600B063 RID: 45155 RVA: 0x001ED5FB File Offset: 0x001EB7FB
	public Transform Transform_0
	{
		get
		{
			return this.AirplaneSynchronizableObject_0.transform;
		}
	}

	// Token: 0x17001B00 RID: 6912
	// (get) Token: 0x0600B064 RID: 45156 RVA: 0x005147FC File Offset: 0x005129FC
	// (set) Token: 0x0600B065 RID: 45157 RVA: 0x001ED608 File Offset: 0x001EB808
	public BetterSource BetterSource_0
	{
		get
		{
			if (this.BetterSource_0_1 == null)
			{
				this.BetterSource_0_1 = Singleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Nonspatial, true, true);
				this.BetterSource_0_1.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.VehicleOutMixer);
				this.BetterSource_0_1.StartTrackingPosition(this.Transform_0, default(Vector3));
			}
			return this.BetterSource_0_1;
		}
		set
		{
			this.BetterSource_0_1 = value;
		}
	}

	// Token: 0x0600B066 RID: 45158 RVA: 0x00514860 File Offset: 0x00512A60
	public void Init(int objectID, Vector3 position, Vector3 rotation)
	{
		this.AirplaneSynchronizableObject_0.ObjectId = objectID;
		this.Transform_0.position = position;
		this.Transform_0.rotation = Quaternion.Euler(rotation);
		this.Int_0 = 0;
		this.Float_12 = 0f;
		this.Bool_0 = false;
		this.AirplaneSynchronizableObject_0.IsInited = true;
		this.AudioListener_0 = Singleton<AudioListenerConsistencyManager>.Instance.GetComponent<AudioListener>();
		this.Bounds_0 = Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.Settings.GetGlobalBounds();
		this.Int_1 = 0;
		if (this.offlineMode)
		{
			this.OfflineServerLogic.Init(objectID, position, rotation);
		}
	}

	// Token: 0x0600B067 RID: 45159 RVA: 0x001ED611 File Offset: 0x001EB811
	public void SetSyncObject(SynchronizableObject syncObject)
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.SetSyncObject(syncObject);
		}
		this.AirplaneSynchronizableObject_0 = (syncObject as AirplaneSynchronizableObject);
		this.SynchronizableObjectType_0 = syncObject.Type;
	}

	// Token: 0x0600B068 RID: 45160 RVA: 0x00514904 File Offset: 0x00512B04
	public void ManualUpdate(float deltaTime)
	{
		if (this.offlineMode)
		{
			this.OfflineServerLogic.ManualUpdate(deltaTime);
			this.OfflineServerLogic.UpdateOfflineClientLogic(this);
		}
		this.Transform_0.position = Vector3.Lerp(this.Transform_0.position, this.Vector3_1, deltaTime * EFTHardSettings.Instance.DeltaTimeModificator);
		this.Transform_0.rotation = Quaternion.Lerp(this.Transform_0.rotation, this.Quaternion_0, deltaTime * EFTHardSettings.Instance.DeltaTimeModificator);
		this.method_1(this.AirplaneSynchronizableObject_0.view.soundClip);
		this.method_0();
	}

	// Token: 0x0600B069 RID: 45161 RVA: 0x005149A8 File Offset: 0x00512BA8
	public void method_0()
	{
		if (this.Bool_0)
		{
			return;
		}
		if ((float)this.Int_0 < 49f && this.Float_12 <= Time.unscaledTime)
		{
			this.Float_12 = Time.unscaledTime + 4f;
			this.AirplaneSynchronizableObject_0.StartCoroutine(this.method_2(UnityEngine.Random.Range(0.2f, 0.4f)));
		}
		if ((float)this.Int_0 >= 49f)
		{
			this.Bool_0 = true;
			this.AirplaneSynchronizableObject_0.StartCoroutine(this.method_2(5f));
		}
	}

	// Token: 0x0600B06A RID: 45162 RVA: 0x00514A38 File Offset: 0x00512C38
	public void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet)
	{
		if (this.AirplaneSynchronizableObject_0.ObjectId != packet.ObjectId)
		{
			Debug.LogError(string.Format("Error! Try to update object with id {0} by packet with object Id {1}", this.AirplaneSynchronizableObject_0.ObjectId, packet.ObjectId));
			return;
		}
		this.Vector3_1 = packet.Position;
		this.Quaternion_0 = Quaternion.Euler(packet.Rotation);
		this.Int_1 = Mathf.Max(this.Int_0, packet.PacketData.AirplaneDataPacket.AirplanePercent);
		this.Int_0 = packet.PacketData.AirplaneDataPacket.AirplanePercent;
	}

	// Token: 0x0600B06B RID: 45163 RVA: 0x00514AD8 File Offset: 0x00512CD8
	public void TakeFromPool()
	{
		this.AirplaneSynchronizableObject_0.SetActive(true);
		this.AirplaneSynchronizableObject_0.IsActive = true;
		this.MeshRenderer_0 = this.AirplaneSynchronizableObject_0.view.GetComponentsInChildren<MeshRenderer>();
		MeshRenderer[] meshRenderer_ = this.MeshRenderer_0;
		for (int i = 0; i < meshRenderer_.Length; i++)
		{
			meshRenderer_[i].enabled = true;
		}
	}

	// Token: 0x0600B06C RID: 45164 RVA: 0x00514B34 File Offset: 0x00512D34
	public void ReturnToPool()
	{
		this.method_4();
		this.AirplaneSynchronizableObject_0.ObjectId = 0;
		this.AirplaneSynchronizableObject_0.IsActive = false;
		this.AirplaneSynchronizableObject_0.IsInited = false;
		this.AirplaneSynchronizableObject_0.IsStatic = false;
		MeshRenderer[] meshRenderer_ = this.MeshRenderer_0;
		for (int i = 0; i < meshRenderer_.Length; i++)
		{
			meshRenderer_[i].enabled = false;
		}
		this.AirplaneSynchronizableObject_0.SetActive(false);
	}

	// Token: 0x0600B06D RID: 45165 RVA: 0x001ED63F File Offset: 0x001EB83F
	public void CollisionEnter(Collider colliderComponent)
	{
	}

	// Token: 0x0600B06E RID: 45166 RVA: 0x001ED641 File Offset: 0x001EB841
	public void InitStaticObject()
	{
	}

	// Token: 0x0600B06F RID: 45167 RVA: 0x00514BA4 File Offset: 0x00512DA4
	public void method_1(TaggedClip clip)
	{
		float num = this.method_3();
		this.BetterSource_0.SetBaseVolume(EFTHardSettings.Instance.PlaneVolumeCurve.Evaluate(num));
		this.BetterSource_0.SetPitch(Mathf.Lerp(0.7f, 1.1f, num));
		this.BetterSource_0.source1.spread = Mathf.Lerp(60f, 180f, num);
		if (this.BetterSource_0.PlayBackState == BetterSource.EPlayBackState.Playing)
		{
			return;
		}
		this.BetterSource_0.source1.rolloffMode = AudioRolloffMode.Custom;
		this.BetterSource_0.source1.SetCustomCurve(AudioSourceCurveType.CustomRolloff, EFTHardSettings.Instance.SoundRolloff);
		this.BetterSource_0.source1.clip = clip.Clip;
		this.BetterSource_0.Loop = true;
		this.BetterSource_0.source1.dopplerLevel = 1.5f;
		this.BetterSource_0.SetSpatialBlend(1f);
		this.BetterSource_0.SetRolloff((float)clip.Falloff);
		this.BetterSource_0.Play(clip.Clip, null, 1f, 1f, false, false);
	}

	// Token: 0x0600B070 RID: 45168 RVA: 0x001ED643 File Offset: 0x001EB843
	public IEnumerator method_2(float emissionTime)
	{
		AirplaneLogicClass.Class2136 @class = new AirplaneLogicClass.Class2136(0);
		@class.AirplaneLogicClass = this;
		@class.emissionTime = emissionTime;
		return @class;
	}

	// Token: 0x0600B071 RID: 45169 RVA: 0x00514CC0 File Offset: 0x00512EC0
	public float method_3()
	{
		if (this.AudioListener_0 == null)
		{
			return 0f;
		}
		float value = Vector3.Distance(this.AudioListener_0.transform.position, this.Transform_0.position);
		return Mathf.Clamp01(Mathf.InverseLerp((float)this.AirplaneSynchronizableObject_0.view.soundClip.Falloff, 300f, value));
	}

	// Token: 0x0600B072 RID: 45170 RVA: 0x001ED659 File Offset: 0x001EB859
	public void method_4()
	{
		if (this.BetterSource_0_1 == null)
		{
			return;
		}
		this.BetterSource_0_1.StopTrackingPosition();
		this.BetterSource_0_1.Release();
		this.BetterSource_0_1 = null;
	}

	// Token: 0x04008EE9 RID: 36585
	public OfflineAirplaneServerLogicClass OfflineServerLogic;

	// Token: 0x04008EEA RID: 36586
	public bool offlineMode;

	// Token: 0x04008EEB RID: 36587
	[NonSerialized]
	public const float Float_0 = 0.7f;

	// Token: 0x04008EEC RID: 36588
	[NonSerialized]
	public const float Float_1 = 1.1f;

	// Token: 0x04008EED RID: 36589
	[NonSerialized]
	public const float Float_2 = 1.5f;

	// Token: 0x04008EEE RID: 36590
	[NonSerialized]
	public const float Float_3 = 60f;

	// Token: 0x04008EEF RID: 36591
	[NonSerialized]
	public const float Float_4 = 180f;

	// Token: 0x04008EF0 RID: 36592
	[NonSerialized]
	public const float Float_5 = 800f;

	// Token: 0x04008EF1 RID: 36593
	[NonSerialized]
	public const float Float_6 = 300f;

	// Token: 0x04008EF2 RID: 36594
	[NonSerialized]
	public const float Float_7 = 5f;

	// Token: 0x04008EF3 RID: 36595
	[NonSerialized]
	public const float Float_8 = 49f;

	// Token: 0x04008EF4 RID: 36596
	[NonSerialized]
	public const float Float_9 = 4f;

	// Token: 0x04008EF5 RID: 36597
	[NonSerialized]
	public const float Float_10 = 0.2f;

	// Token: 0x04008EF6 RID: 36598
	[NonSerialized]
	public const float Float_11 = 0.4f;

	// Token: 0x04008EF7 RID: 36599
	[NonSerialized]
	public static Vector3 Vector3_0 = new Vector3(0f, -5f, 0f);

	// Token: 0x04008EF8 RID: 36600
	[NonSerialized]
	public float Float_12;

	// Token: 0x04008EF9 RID: 36601
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008EFA RID: 36602
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04008EFB RID: 36603
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x04008EFC RID: 36604
	[NonSerialized]
	public SynchronizableObjectType SynchronizableObjectType_0;

	// Token: 0x04008EFD RID: 36605
	[NonSerialized]
	public AirplaneSynchronizableObject AirplaneSynchronizableObject_0;

	// Token: 0x04008EFE RID: 36606
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008EFF RID: 36607
	[NonSerialized]
	public int Int_1;

	// Token: 0x04008F00 RID: 36608
	[NonSerialized]
	public MeshRenderer[] MeshRenderer_0;

	// Token: 0x04008F01 RID: 36609
	[NonSerialized]
	public AudioListener AudioListener_0;

	// Token: 0x04008F02 RID: 36610
	[NonSerialized]
	public Bounds Bounds_0;

	// Token: 0x04008F03 RID: 36611
	[NonSerialized]
	public BetterSource BetterSource_0_1;
}
