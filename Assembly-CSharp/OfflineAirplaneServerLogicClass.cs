using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using EFT.Weather;
using UnityEngine;

// Token: 0x020015C0 RID: 5568
public class OfflineAirplaneServerLogicClass : ISynchronizableObject
{
	// Token: 0x17001AF8 RID: 6904
	// (get) Token: 0x0600B011 RID: 45073 RVA: 0x001ED204 File Offset: 0x001EB404
	public float Single_0
	{
		get
		{
			return (float)this.GClass1741_0.PlaneSpeed + Mathf.Lerp(0f, 60f, this.Float_17 * 0.03f);
		}
	}

	// Token: 0x17001AF9 RID: 6905
	// (get) Token: 0x0600B012 RID: 45074 RVA: 0x001ED22E File Offset: 0x001EB42E
	public Transform Transform_0
	{
		get
		{
			return this.AirplaneSynchronizableObject_0.transform;
		}
	}

	// Token: 0x17001AFA RID: 6906
	// (get) Token: 0x0600B013 RID: 45075 RVA: 0x001ED23B File Offset: 0x001EB43B
	public BackendConfigSettingsClass.GClass1741 GClass1741_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Airdrop;
		}
	}

	// Token: 0x0600B014 RID: 45076 RVA: 0x00512B84 File Offset: 0x00510D84
	public void Init(int objectID, Vector3 airdropPos, Vector3 rotation)
	{
		Bounds globalBounds = Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.Settings.GetGlobalBounds();
		this.AirplaneSynchronizableObject_0.ObjectId = objectID;
		this.Float_12 = (float)UnityEngine.Random.Range(this.GClass1741_0.PlaneMinFlightHeight, this.GClass1741_0.PlaneMaxFlightHeight);
		Vector3 vector = GClass859.GetPlaneOffsetDropPosition(new Vector3(WeatherController.Instance.WeatherCurve.Wind.x, 0f, WeatherController.Instance.WeatherCurve.Wind.y) * this.EfthardSettings_0.WindFactor, this.Float_12);
		vector = airdropPos - vector;
		this.Vector3_2 = vector;
		Vector3 vector2 = UnityEngine.Random.onUnitSphere;
		vector2.y = 0f;
		vector2 += vector;
		if (!globalBounds.Contains(vector2))
		{
			Debug.LogError(string.Format("Drop position of airdrop is out of level bounds. AirdropPos is {0}, drop position is {1}, initialized start position is {2}. Can't initialize plane", airdropPos, vector, vector2));
			return;
		}
		float num = (float)(UnityEngine.Random.Range(0, 2) * 2 - 1) * UnityEngine.Random.Range(105f, 115f);
		float t = Mathf.InverseLerp(105f, 115f, Mathf.Abs(num));
		this.Float_15 = -1f * Mathf.Sign(num) * Mathf.Lerp(55f, 60f, t);
		Ray ray = new Ray
		{
			direction = Quaternion.Euler(0f, num, 0f) * (vector2 - vector).normalized,
			origin = vector
		};
		float f;
		if (globalBounds.IntersectRay(ray, out f))
		{
			this.Vector3_1 = ray.origin + ray.direction * Mathf.Sign(f) * (Mathf.Abs(f) + (float)this.GClass1741_0.PlaneAdditionalDistance);
		}
		ray.direction = (vector - vector2).normalized;
		if (globalBounds.IntersectRay(ray, out f))
		{
			this.Vector3_0 = ray.origin + ray.direction * Mathf.Sign(f) * (Mathf.Abs(f) + (float)this.GClass1741_0.PlaneAdditionalDistance);
		}
		this.Vector3_2 = new Vector3(this.Vector3_2.x, this.Float_12, this.Vector3_2.z);
		this.Vector3_0 = new Vector3(this.Vector3_0.x, -50f, this.Vector3_0.z);
		this.Vector3_1 = new Vector3(this.Vector3_1.x, this.Vector3_2.y * this.EfthardSettings_0.PlaneHeightChangeCurve.Evaluate(1f), this.Vector3_1.z);
		this.Float_13 = (this.Vector3_0 - this.Vector3_2).magnitude + (this.Vector3_2 - this.Vector3_1).magnitude;
		this.Transform_0.position = this.Vector3_0;
		this.Vector3_4 = this.Vector3_0;
		this.Bool_0 = true;
		this.Vector3_3 = Vector3.zero;
		this.Transform_0.rotation = Quaternion.LookRotation(this.Vector3_2 - this.Transform_0.position);
		this.Bool_2 = false;
		this.Float_16 = 0f;
		this.Float_17 = 0f;
		this.method_0(this.ContainerTemplateId).HandleExceptions();
	}

	// Token: 0x0600B015 RID: 45077 RVA: 0x00512F0C File Offset: 0x0051110C
	public Task method_0(string containerTemplateId)
	{
		OfflineAirplaneServerLogicClass.Struct814 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.OfflineAirplaneServerLogicClass = this;
		@struct.containerTemplateId = containerTemplateId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<OfflineAirplaneServerLogicClass.Struct814>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600B016 RID: 45078 RVA: 0x001ED247 File Offset: 0x001EB447
	public void ManualUpdate(float deltaTime)
	{
		if (this.Bool_0)
		{
			this.method_1(deltaTime);
			return;
		}
		if (this.Bool_1)
		{
			this.method_2(deltaTime);
		}
	}

	// Token: 0x0600B017 RID: 45079 RVA: 0x00512F58 File Offset: 0x00511158
	public void method_1(float deltaTime)
	{
		Vector3 b = Vector3.Normalize(this.Vector3_2 - this.Transform_0.position) * this.Single_0;
		this.Vector3_3 = Vector3.ClampMagnitude(this.Vector3_3 + b, this.Single_0);
		this.Transform_0.position += this.Vector3_3 * deltaTime;
		this.Float_14 = 0.5f - (this.Transform_0.position - this.Vector3_2).magnitude / (this.Vector3_0 - this.Vector3_2).magnitude / 2f;
		float num = this.EfthardSettings_0.PlaneHeightChangeCurve.Evaluate(this.Float_14);
		this.Transform_0.position = new Vector3(this.Transform_0.position.x, this.Vector3_2.y * num + -50f * (1f - num), this.Transform_0.position.z);
		this.Transform_0.rotation = Quaternion.LookRotation(this.Transform_0.position - this.Vector3_4);
		this.Vector3_4 = this.Transform_0.position;
		Vector3 a = new Vector3(this.Transform_0.position.x, 0f, this.Transform_0.position.z);
		if (Vector3.Dot(this.Transform_0.position - this.Vector3_2, this.Vector3_0 - this.Transform_0.position) < 0f || Vector3.Distance(a, new Vector3(this.Vector3_2.x, 0f, this.Vector3_2.z)) < 0.3f)
		{
			this.Bool_1 = true;
			this.Bool_0 = false;
			this.method_6();
		}
	}

	// Token: 0x0600B018 RID: 45080 RVA: 0x00513154 File Offset: 0x00511354
	public void method_2(float deltaTime)
	{
		this.method_3(deltaTime);
		this.Transform_0.rotation = Quaternion.LookRotation(this.Transform_0.position - this.Vector3_4, this.Transform_0.up);
		this.Vector3_4 = this.Transform_0.position;
		this.method_4(deltaTime);
		Vector3 vector = new Vector3(this.Transform_0.position.x, 0f, this.Transform_0.position.z);
		if ((Vector3.Dot((vector - new Vector3(this.Vector3_1.x, 0f, this.Vector3_1.z)).normalized, (new Vector3(this.Vector3_2.x, 0f, this.Vector3_2.z) - vector).normalized) < 0f && this.Float_14 > 0.6f) || Vector3.Distance(vector, new Vector3(this.Vector3_1.x, 0f, this.Vector3_1.z)) < 0.3f)
		{
			this.Bool_1 = false;
			this.Bool_2 = true;
		}
	}

	// Token: 0x0600B019 RID: 45081 RVA: 0x00513290 File Offset: 0x00511490
	public void method_3(float deltaTime)
	{
		Vector3 vector = Vector3.RotateTowards(this.Transform_0.forward, new Vector3(this.Vector3_1.x - this.Transform_0.position.x, this.Transform_0.position.y, this.Vector3_1.z - this.Transform_0.position.z), 0.13f * deltaTime, 0f);
		this.Float_17 += deltaTime * this.EfthardSettings_0.AdditionalTimeCurve.Evaluate(this.Float_17);
		float num = Mathf.Lerp(0f, 200f, this.Float_17 * 0.03f);
		this.Transform_0.position = this.Transform_0.position + vector.normalized * this.Single_0 * deltaTime;
		Vector3 a = new Vector3(this.Transform_0.position.x, 0f, this.Transform_0.position.z);
		Vector3 b = new Vector3(this.Vector3_1.x, 0f, this.Vector3_1.z);
		Vector3 a2 = new Vector3(this.Vector3_2.x, 0f, this.Vector3_2.z);
		this.Float_14 = 1f - (a - b).magnitude / (a2 - b).magnitude / 2f;
		float num2 = this.EfthardSettings_0.PlaneHeightChangeCurve.Evaluate(this.Float_14);
		this.Transform_0.position = new Vector3(this.Transform_0.position.x, this.Vector3_2.y * num2 + num, this.Transform_0.position.z);
	}

	// Token: 0x0600B01A RID: 45082 RVA: 0x00513478 File Offset: 0x00511678
	public void method_4(float deltaTime)
	{
		float b;
		if (Vector3.Dot((this.Vector3_2 - this.Vector3_0).normalized, this.Transform_0.forward) > Vector3.Dot(this.Transform_0.forward, (this.Vector3_1 - this.Vector3_2).normalized) / 3f)
		{
			b = this.Float_15;
		}
		else
		{
			b = 0f;
		}
		this.Float_16 = this.method_5(this.Transform_0.localEulerAngles.z);
		float num = Mathf.Lerp(this.Float_16, b, deltaTime * 0.5f * this.EfthardSettings_0.AdditionalTimeCurve.Evaluate(this.Float_17));
		Vector3 localEulerAngles = this.Transform_0.localEulerAngles;
		this.Transform_0.RotateAround(this.Transform_0.position, this.Transform_0.forward, num - this.Float_16);
		this.Float_16 = num;
	}

	// Token: 0x0600B01B RID: 45083 RVA: 0x001ED268 File Offset: 0x001EB468
	public float method_5(float angle)
	{
		if (angle >= 180f)
		{
			return this.method_5(angle - 360f);
		}
		if (angle < -180f)
		{
			return this.method_5(angle + 360f);
		}
		return angle;
	}

	// Token: 0x0600B01C RID: 45084 RVA: 0x001ED297 File Offset: 0x001EB497
	public void SetSyncObject(SynchronizableObject syncObject)
	{
		this.AirplaneSynchronizableObject_0 = (syncObject as AirplaneSynchronizableObject);
		this.SynchronizableObjectType_0 = syncObject.Type;
	}

	// Token: 0x0600B01D RID: 45085 RVA: 0x00513574 File Offset: 0x00511774
	public void UpdateOfflineClientLogic(AirplaneLogicClass clientAirDrop)
	{
		this.AirplaneDataPacketStruct.ObjectId = this.AirplaneSynchronizableObject_0.ObjectId;
		this.AirplaneDataPacketStruct.ObjectType = this.AirplaneSynchronizableObject_0.Type;
		this.AirplaneDataPacketStruct.Position = this.Transform_0.position;
		this.AirplaneDataPacketStruct.Rotation = this.Transform_0.rotation.eulerAngles;
		this.AirplaneDataPacketStruct.PacketData.AirplaneDataPacket.AirplanePercent = (int)(this.Float_14 * 100f);
		this.AirplaneDataPacketStruct.Outdated = this.Bool_2;
		this.AirplaneDataPacketStruct.IsStatic = this.AirplaneSynchronizableObject_0.IsStatic;
		if (this.Bool_2)
		{
			this.ReturnToPool();
		}
		clientAirDrop.UpdateSyncObjectData(ref this.AirplaneDataPacketStruct);
	}

	// Token: 0x0600B01E RID: 45086 RVA: 0x00513644 File Offset: 0x00511844
	public void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet)
	{
		packet.ObjectId = this.AirplaneSynchronizableObject_0.ObjectId;
		packet.ObjectType = this.AirplaneSynchronizableObject_0.Type;
		packet.Position = this.Transform_0.position;
		packet.Rotation = this.Transform_0.rotation.eulerAngles;
		packet.PacketData.AirplaneDataPacket.AirplanePercent = (int)(this.Float_14 * 100f);
		packet.Outdated = this.Bool_2;
		packet.IsStatic = this.AirplaneSynchronizableObject_0.IsStatic;
		if (this.Bool_2)
		{
			this.ReturnToPool();
		}
	}

	// Token: 0x0600B01F RID: 45087 RVA: 0x001ED2B1 File Offset: 0x001EB4B1
	public void ReadSyncObjectData(ref AirplaneDataPacketStruct packet)
	{
	}

	// Token: 0x0600B020 RID: 45088 RVA: 0x001ED2B3 File Offset: 0x001EB4B3
	public void CollisionEnter(Collider collider)
	{
	}

	// Token: 0x0600B021 RID: 45089 RVA: 0x001ED2B5 File Offset: 0x001EB4B5
	public void InitStaticObject()
	{
	}

	// Token: 0x0600B022 RID: 45090 RVA: 0x001ED2B7 File Offset: 0x001EB4B7
	public void TakeFromPool()
	{
		this.AirplaneSynchronizableObject_0.gameObject.SetActive(true);
		this.AirplaneSynchronizableObject_0.IsActive = true;
	}

	// Token: 0x0600B023 RID: 45091 RVA: 0x001ED2D6 File Offset: 0x001EB4D6
	public void ReturnToPool()
	{
		this.AirplaneSynchronizableObject_0.IsInited = false;
		this.AirplaneSynchronizableObject_0.IsStatic = false;
		this.AirplaneSynchronizableObject_0.IsActive = false;
		this.AirplaneSynchronizableObject_0.gameObject.SetActive(false);
	}

	// Token: 0x0600B024 RID: 45092 RVA: 0x005136E8 File Offset: 0x005118E8
	public void method_6()
	{
		Vector3 position = new Vector3(this.Vector3_2.x, this.Vector3_2.y - 5f, this.Vector3_2.z);
		Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.InitSyncObject(this.AirdropSynchronizableObject_0, position, Vector3.forward, this.AirdropSynchronizableObject_0.ObjectId);
	}

	// Token: 0x04008E9D RID: 36509
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x04008E9E RID: 36510
	[NonSerialized]
	public const float Float_1 = -50f;

	// Token: 0x04008E9F RID: 36511
	[NonSerialized]
	public const float Float_2 = 0.3f;

	// Token: 0x04008EA0 RID: 36512
	[NonSerialized]
	public const float Float_3 = 0.13f;

	// Token: 0x04008EA1 RID: 36513
	[NonSerialized]
	public const float Float_4 = 105f;

	// Token: 0x04008EA2 RID: 36514
	[NonSerialized]
	public const float Float_5 = 115f;

	// Token: 0x04008EA3 RID: 36515
	[NonSerialized]
	public const float Float_6 = 0.5f;

	// Token: 0x04008EA4 RID: 36516
	[NonSerialized]
	public const float Float_7 = 55f;

	// Token: 0x04008EA5 RID: 36517
	[NonSerialized]
	public const float Float_8 = 60f;

	// Token: 0x04008EA6 RID: 36518
	[NonSerialized]
	public const float Float_9 = 60f;

	// Token: 0x04008EA7 RID: 36519
	[NonSerialized]
	public const float Float_10 = 200f;

	// Token: 0x04008EA8 RID: 36520
	[NonSerialized]
	public const float Float_11 = 0.03f;

	// Token: 0x04008EA9 RID: 36521
	public string ContainerTemplateId;

	// Token: 0x04008EAA RID: 36522
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04008EAB RID: 36523
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04008EAC RID: 36524
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04008EAD RID: 36525
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008EAE RID: 36526
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008EAF RID: 36527
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04008EB0 RID: 36528
	[NonSerialized]
	public SynchronizableObjectType SynchronizableObjectType_0;

	// Token: 0x04008EB1 RID: 36529
	[NonSerialized]
	public AirplaneSynchronizableObject AirplaneSynchronizableObject_0;

	// Token: 0x04008EB2 RID: 36530
	[NonSerialized]
	public float Float_12;

	// Token: 0x04008EB3 RID: 36531
	[NonSerialized]
	public float Float_13;

	// Token: 0x04008EB4 RID: 36532
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008EB5 RID: 36533
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04008EB6 RID: 36534
	[NonSerialized]
	public float Float_14;

	// Token: 0x04008EB7 RID: 36535
	[NonSerialized]
	public float Float_15;

	// Token: 0x04008EB8 RID: 36536
	[NonSerialized]
	public float Float_16;

	// Token: 0x04008EB9 RID: 36537
	[NonSerialized]
	public float Float_17;

	// Token: 0x04008EBA RID: 36538
	[NonSerialized]
	public EFTHardSettings EfthardSettings_0 = EFTHardSettings.Instance;

	// Token: 0x04008EBB RID: 36539
	[NonSerialized]
	public AirdropSynchronizableObject AirdropSynchronizableObject_0;

	// Token: 0x04008EBC RID: 36540
	[NonSerialized]
	public AirplaneDataPacketStruct AirplaneDataPacketStruct;
}
