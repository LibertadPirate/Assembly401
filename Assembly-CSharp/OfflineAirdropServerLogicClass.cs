using System;
using System.Collections;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using EFT.Weather;
using UnityEngine;

// Token: 0x020015BE RID: 5566
public class OfflineAirdropServerLogicClass : ISynchronizableObject
{
	// Token: 0x17001AEC RID: 6892
	// (get) Token: 0x0600AFDD RID: 45021 RVA: 0x001ECFF2 File Offset: 0x001EB1F2
	public EFTHardSettings EFTHardSettings_0
	{
		get
		{
			return EFTHardSettings.Instance;
		}
	}

	// Token: 0x17001AED RID: 6893
	// (get) Token: 0x0600AFDE RID: 45022 RVA: 0x001ECFF9 File Offset: 0x001EB1F9
	public Transform Transform_0
	{
		get
		{
			return this.AirdropSynchronizableObject_0.transform;
		}
	}

	// Token: 0x17001AEE RID: 6894
	// (get) Token: 0x0600AFDF RID: 45023 RVA: 0x001ED006 File Offset: 0x001EB206
	public Rigidbody Rigidbody_0
	{
		get
		{
			return this.AirdropSynchronizableObject_0.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x17001AEF RID: 6895
	// (get) Token: 0x0600AFE0 RID: 45024 RVA: 0x001ED013 File Offset: 0x001EB213
	public float Single_0
	{
		get
		{
			return (float)this.Gclass1741_0.ParachuteEndOpenHeight / (float)this.Gclass1741_0.PlaneAirdropDuration;
		}
	}

	// Token: 0x17001AF0 RID: 6896
	// (get) Token: 0x0600AFE1 RID: 45025 RVA: 0x001ED02E File Offset: 0x001EB22E
	public float Single_1
	{
		get
		{
			return Mathf.Sin(6.2831855f * this.TimerClass.Time * this.EFTHardSettings_0.SwingSpeed) * this.Float_0;
		}
	}

	// Token: 0x0600AFE2 RID: 45026 RVA: 0x0051123C File Offset: 0x0050F43C
	public void Init(int objectId, Vector3 position, Vector3 rotation)
	{
		this.AirdropSynchronizableObject_0.gameObject.SetActive(true);
		this.Gclass1741_0 = Singleton<BackendConfigSettingsClass>.Instance.Airdrop;
		this.AirdropSynchronizableObject_0.ObjectId = objectId;
		this.Vector3_2 = new Vector3(WeatherController.Instance.WeatherCurve.Wind.x, 0f, WeatherController.Instance.WeatherCurve.Wind.y) * this.EFTHardSettings_0.WindFactor;
		int num = UnityEngine.Random.Range(0, 180);
		this.Transform_0_1.Rotate(this.Transform_0_1.up, (float)num);
		this.EairdropFallingStage_0 = EAirdropFallingStage.Fall;
		this.Transform_0.position = position;
		EFTPhysicsClass.GClass745.SupportRigidbody(this.Rigidbody_0, 1f, null);
		this.Rigidbody_0.useGravity = false;
		if (this.TimerClass == null)
		{
			this.TimerClass = new TimerClass(false);
		}
		this.Float_5 = UnityEngine.Random.Range(-this.EFTHardSettings_0.MaxTorque, this.EFTHardSettings_0.MaxTorque);
		this.Float_6 = this.EFTHardSettings_0.TorqueDeceleration * Mathf.Sign(this.Float_5);
		this.Bool_0 = true;
		this.AirdropSynchronizableObject_0.IsInited = true;
		this.Bool_1 = false;
		this.Bool_2 = false;
		this.Coroutine_0 = this.AirdropSynchronizableObject_0.StartCoroutine(this.method_0());
	}

	// Token: 0x0600AFE3 RID: 45027 RVA: 0x005113A0 File Offset: 0x0050F5A0
	public void SetSyncObject(SynchronizableObject syncObject)
	{
		this.AirdropSynchronizableObject_0 = (syncObject as AirdropSynchronizableObject);
		this.Collider_0 = this.AirdropSynchronizableObject_0.GetComponentsInChildren<Collider>();
		this.BoxCollider_0 = this.AirdropSynchronizableObject_0.CollisionCollider;
		this.Transform_0_1 = this.AirdropSynchronizableObject_0.ParachuteJoint.transform;
	}

	// Token: 0x0600AFE4 RID: 45028 RVA: 0x005113F4 File Offset: 0x0050F5F4
	public void ManualUpdate(float deltaTime)
	{
		switch (this.EairdropFallingStage_0)
		{
		case EAirdropFallingStage.Fall:
			this.method_1(deltaTime);
			break;
		case EAirdropFallingStage.ParachuteStartOpen:
			this.method_3(deltaTime);
			this.method_7();
			this.method_11();
			break;
		case EAirdropFallingStage.ParachuteEndOpen:
			this.method_5(deltaTime);
			this.method_7();
			this.method_11();
			break;
		}
		this.Rigidbody_0.velocity = Vector3.zero;
		if (this.Bool_2 && this.EairdropFallingStage_0 == EAirdropFallingStage.Landed)
		{
			this.AirdropSynchronizableObject_0.IsStatic = true;
		}
	}

	// Token: 0x0600AFE5 RID: 45029 RVA: 0x001ED059 File Offset: 0x001EB259
	public IEnumerator method_0()
	{
		OfflineAirdropServerLogicClass.Class2129 @class = new OfflineAirdropServerLogicClass.Class2129(0);
		@class.OfflineAirdropServerLogicClass = this;
		return @class;
	}

	// Token: 0x0600AFE6 RID: 45030 RVA: 0x0051147C File Offset: 0x0050F67C
	public void CollisionEnter(Collider collider)
	{
		if (this.Bool_0 && Singleton<GameWorld>.Instance.GetPlayerByCollider(collider) != null)
		{
			return;
		}
		if (!this.Bool_0 || GClass1458.Contains(LayerMaskClass.LootLayer, collider.gameObject.layer) || GClass1458.Contains(LayerMaskClass.PlayerLayer, collider.gameObject.layer) || GClass1458.Contains(LayerMaskClass.TriggersMask, collider.gameObject.layer) || GClass1458.Contains(LayerMaskClass.DefaultLayerMask, collider.gameObject.layer))
		{
			return;
		}
		this.EairdropFallingStage_0 = EAirdropFallingStage.Contact;
		this.Bool_0 = false;
		this.method_13(true);
		int num = 1;
		float y = this.Vector3_5[0].y;
		if (Mathf.Abs(this.Vector3_5[1].y - y) < 1E-45f)
		{
			num = 2;
		}
		if (Mathf.Abs(this.Vector3_5[2].y - y) < 1E-45f)
		{
			num = 3;
		}
		if (num >= 3)
		{
			this.EairdropFallingStage_0 = EAirdropFallingStage.Landed;
			return;
		}
		if (num == 2)
		{
			this.method_8();
			return;
		}
		this.method_9();
	}

	// Token: 0x0600AFE7 RID: 45031 RVA: 0x001ED068 File Offset: 0x001EB268
	public void InitStaticObject()
	{
	}

	// Token: 0x0600AFE8 RID: 45032 RVA: 0x005115A8 File Offset: 0x0050F7A8
	public void UpdateOfflineClientLogic(AirdropLogicClass clientAirDrop)
	{
		this.AirplaneDataPacketStruct.ObjectId = this.AirdropSynchronizableObject_0.ObjectId;
		this.AirplaneDataPacketStruct.ObjectType = this.AirdropSynchronizableObject_0.Type;
		this.AirplaneDataPacketStruct.Position = this.Transform_0.position;
		this.AirplaneDataPacketStruct.Rotation = this.Transform_0.rotation.eulerAngles;
		this.AirplaneDataPacketStruct.Outdated = false;
		this.AirplaneDataPacketStruct.IsStatic = this.AirdropSynchronizableObject_0.IsStatic;
		this.AirplaneDataPacketStruct.PacketData.AirdropDataPacket.AirdropType = this.AirdropSynchronizableObject_0.AirdropType;
		this.AirplaneDataPacketStruct.PacketData.AirdropDataPacket.FallingStage = this.EairdropFallingStage_0;
		this.AirplaneDataPacketStruct.PacketData.AirdropDataPacket.SignalFire = this.Bool_1;
		this.AirplaneDataPacketStruct.PacketData.AirdropDataPacket.UniqueId = this.AirdropSynchronizableObject_0.UniqueId;
		clientAirDrop.UpdateSyncObjectData(ref this.AirplaneDataPacketStruct);
	}

	// Token: 0x0600AFE9 RID: 45033 RVA: 0x005116BC File Offset: 0x0050F8BC
	public void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet)
	{
		packet.ObjectId = this.AirdropSynchronizableObject_0.ObjectId;
		packet.ObjectType = this.AirdropSynchronizableObject_0.Type;
		packet.Position = this.Transform_0.position;
		packet.Rotation = this.Transform_0.rotation.eulerAngles;
		packet.Outdated = false;
		packet.IsStatic = this.AirdropSynchronizableObject_0.IsStatic;
		packet.PacketData.AirdropDataPacket.AirdropType = this.AirdropSynchronizableObject_0.AirdropType;
		packet.PacketData.AirdropDataPacket.FallingStage = this.EairdropFallingStage_0;
		packet.PacketData.AirdropDataPacket.SignalFire = this.Bool_1;
		packet.PacketData.AirdropDataPacket.UniqueId = this.AirdropSynchronizableObject_0.UniqueId;
	}

	// Token: 0x0600AFEA RID: 45034 RVA: 0x001ED06A File Offset: 0x001EB26A
	public void TakeFromPool()
	{
		this.AirdropSynchronizableObject_0.IsActive = true;
	}

	// Token: 0x0600AFEB RID: 45035 RVA: 0x00511790 File Offset: 0x0050F990
	public void ReturnToPool()
	{
		this.AirdropSynchronizableObject_0.IsInited = false;
		this.AirdropSynchronizableObject_0.IsActive = false;
		this.AirdropSynchronizableObject_0.IsStatic = false;
		this.Bool_2 = false;
		if (this.Coroutine_0 != null)
		{
			this.AirdropSynchronizableObject_0.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
		}
	}

	// Token: 0x0600AFEC RID: 45036 RVA: 0x005117E8 File Offset: 0x0050F9E8
	public void method_1(float deltaTime)
	{
		this.Transform_0.position = this.Transform_0.position + (this.Vector3_1 + this.method_4()) * deltaTime + Physics.gravity * deltaTime * deltaTime * 0.5f;
		this.Vector3_1 += Physics.gravity * deltaTime;
		RaycastHit raycastHit;
		if (this.method_14(this.Transform_0.position, (float)this.Gclass1741_0.ParachuteStartOpenHeight, out raycastHit))
		{
			this.method_2();
		}
	}

	// Token: 0x0600AFED RID: 45037 RVA: 0x0051188C File Offset: 0x0050FA8C
	public void method_2()
	{
		float num = Mathf.Abs(this.Vector3_1.y);
		this.Float_1 = (num - this.Single_0) * (num + this.Single_0) / (float)(2 * (this.Gclass1741_0.ParachuteStartOpenHeight - this.Gclass1741_0.ParachuteEndOpenHeight));
		this.Vector3_3 = this.Vector3_1;
		this.Float_2 = (float)(this.Gclass1741_0.ParachuteStartOpenHeight - this.Gclass1741_0.ParachuteEndOpenHeight) / (num + this.Single_0) * 2f;
		this.Vector3_4 = this.Transform_0.position;
		this.EairdropFallingStage_0 = EAirdropFallingStage.ParachuteStartOpen;
		this.Float_0 = UnityEngine.Random.Range(this.EFTHardSettings_0.MinTiltAngle, this.EFTHardSettings_0.MaxTiltAngle);
		this.TimerClass.Start(0.25f / this.EFTHardSettings_0.SwingSpeed);
		this.Float_4 = this.Single_1;
		this.Transform_0.RotateAround(this.Transform_0_1.position, this.Transform_0_1.right, this.Float_4);
	}

	// Token: 0x0600AFEE RID: 45038 RVA: 0x005119A0 File Offset: 0x0050FBA0
	public void method_3(float deltaTime)
	{
		this.Float_3 = Mathf.Clamp(this.Float_3 + deltaTime, 0f, this.Float_2);
		this.Transform_0.position = this.Vector3_4 + (this.Vector3_3 + this.method_4()) * this.Float_3 + this.method_6() * this.Float_3 * this.Float_3 * 0.5f;
		RaycastHit raycastHit;
		if (this.method_14(this.Transform_0.position, (float)this.Gclass1741_0.ParachuteEndOpenHeight, out raycastHit))
		{
			this.EairdropFallingStage_0 = EAirdropFallingStage.ParachuteEndOpen;
		}
	}

	// Token: 0x0600AFEF RID: 45039 RVA: 0x001ED078 File Offset: 0x001EB278
	public Vector3 method_4()
	{
		if (this.Transform_0.position.y < this.EFTHardSettings_0.WindTurningOffHeight)
		{
			return Vector3.zero;
		}
		return this.Vector3_2 + this.EFTHardSettings_0.DebugWind;
	}

	// Token: 0x0600AFF0 RID: 45040 RVA: 0x001ED0B3 File Offset: 0x001EB2B3
	public void method_5(float deltaTime)
	{
		this.Transform_0.position += (Vector3.down * this.Single_0 + this.method_4()) * deltaTime;
	}

	// Token: 0x0600AFF1 RID: 45041 RVA: 0x001ED0EC File Offset: 0x001EB2EC
	public Vector3 method_6()
	{
		return new Vector3(0f, 1f, 0f) * this.Float_1;
	}

	// Token: 0x0600AFF2 RID: 45042 RVA: 0x00511A50 File Offset: 0x0050FC50
	public void method_7()
	{
		float single_ = this.Single_1;
		this.Transform_0.RotateAround(this.Transform_0_1.position, this.Transform_0_1.right, single_ - this.Float_4);
		this.Float_4 = single_;
		if (this.Float_0 > this.EFTHardSettings_0.MinSwingValue)
		{
			this.Float_0 -= this.EFTHardSettings_0.TiltAngleDeceleration * Time.deltaTime;
			return;
		}
		this.Float_0 = this.EFTHardSettings_0.MinSwingValue;
	}

	// Token: 0x0600AFF3 RID: 45043 RVA: 0x00511AD8 File Offset: 0x0050FCD8
	public void method_8()
	{
		Vector3 axis = this.Vector3_0[1] - this.Vector3_0[0];
		Vector3 vector = this.method_16();
		RaycastHit raycastHit;
		this.method_14(vector, 2f, out raycastHit);
		Vector3 a = new Vector3(vector.x, raycastHit.point.y, vector.z);
		float num = Vector3.Angle(vector - this.Vector3_0[0], a - this.Vector3_0[0]);
		Vector3 a2 = Vector3.Project(this.Transform_0.position - this.Vector3_0[0], this.Vector3_0[1] - this.Vector3_0[0]) + this.Vector3_0[0];
		Vector3 normalized = (a - this.Vector3_0[0]).normalized;
		float num2 = Mathf.Sign(Vector3.Dot(Vector3.Cross(Vector3.up, normalized).normalized, a2 - this.Vector3_0[0]));
		num *= num2;
		if (Mathf.Abs(num) > 1E-45f)
		{
			this.AirdropSynchronizableObject_0.StartCoroutine(this.method_10(axis, num, false));
			return;
		}
		this.EairdropFallingStage_0 = EAirdropFallingStage.Landed;
	}

	// Token: 0x0600AFF4 RID: 45044 RVA: 0x00511C38 File Offset: 0x0050FE38
	public void method_9()
	{
		Vector3 vector = this.method_17();
		Vector3 axis = Vector3.Cross(Vector3.up, vector - this.Vector3_0[0]);
		RaycastHit raycastHit;
		this.method_14(this.Vector3_0[1], 3f, out raycastHit);
		Vector3 a = new Vector3(this.Vector3_0[1].x, raycastHit.point.y, this.Vector3_0[1].z);
		RaycastHit raycastHit2;
		this.method_14(vector, 3f, out raycastHit2);
		float num = Mathf.Cos(Vector3.Angle(a - this.Vector3_0[0], new Vector3(vector.x, raycastHit2.point.y, vector.z) - this.Vector3_0[0]) * 0.017453292f);
		float num2 = Vector3.Angle(this.Vector3_0[1] - this.Vector3_0[0], a - this.Vector3_0[0]);
		if ((this.Transform_0.localEulerAngles.x < 180f && this.Transform_0.localEulerAngles.z < 0.01f) || (this.Transform_0.localEulerAngles.z > 180f && this.Transform_0.localEulerAngles.x < 0.01f))
		{
			num2 *= -1f;
		}
		this.AirdropSynchronizableObject_0.StartCoroutine(this.method_10(axis, num2 / num, true));
	}

	// Token: 0x0600AFF5 RID: 45045 RVA: 0x001ED10D File Offset: 0x001EB30D
	public IEnumerator method_10(Vector3 axis, float angle, bool onePointContact)
	{
		OfflineAirdropServerLogicClass.Class2128 @class = new OfflineAirdropServerLogicClass.Class2128(0);
		@class.OfflineAirdropServerLogicClass = this;
		@class.axis = axis;
		@class.angle = angle;
		@class.onePointContact = onePointContact;
		return @class;
	}

	// Token: 0x0600AFF6 RID: 45046 RVA: 0x00511DD0 File Offset: 0x0050FFD0
	public void method_11()
	{
		if (Mathf.Abs(this.Float_5) > 1E-45f && this.Float_5 * this.Float_6 >= 0f)
		{
			this.Transform_0.Rotate(Vector3.up, Time.deltaTime * this.Float_5);
			if (Mathf.Abs(this.Float_5) > Mathf.Abs(this.EFTHardSettings_0.ToqueMinValue))
			{
				this.Float_5 -= this.Float_6 * Time.deltaTime * this.Float_5 / (this.EFTHardSettings_0.MaxTorque * Mathf.Sign(this.Float_5));
			}
			return;
		}
	}

	// Token: 0x0600AFF7 RID: 45047 RVA: 0x00511E78 File Offset: 0x00510078
	public void method_12()
	{
		Vector3 b = this.Transform_0.right * this.BoxCollider_0.size.x / 2f;
		Vector3 b2 = this.Transform_0.forward * this.BoxCollider_0.size.z / 2f;
		Vector3 b3 = this.Transform_0.up * this.BoxCollider_0.size.y / 2f;
		this.Vector3_0 = new Vector3[]
		{
			this.Transform_0.position + b - b3 + b2 + Vector3.up * this.BoxCollider_0.center.y,
			this.Transform_0.position + b - b3 - b2 + Vector3.up * this.BoxCollider_0.center.y,
			this.Transform_0.position - b - b3 + b2 + Vector3.up * this.BoxCollider_0.center.y,
			this.Transform_0.position - b - b3 - b2 + Vector3.up * this.BoxCollider_0.center.y
		};
	}

	// Token: 0x0600AFF8 RID: 45048 RVA: 0x00512020 File Offset: 0x00510220
	public void method_13(bool onInit)
	{
		this.method_12();
		this.Vector3_5 = new Vector3[this.Vector3_0.Length];
		for (int i = 0; i < this.Vector3_0.Length; i++)
		{
			RaycastHit raycastHit;
			this.method_14(this.Vector3_0[i], 2f, out raycastHit);
			this.Vector3_5[i] = raycastHit.point;
		}
		if (onInit)
		{
			for (int j = 0; j < this.Vector3_0.Length; j++)
			{
				if (this.Vector3_0[j].y < this.Vector3_5[j].y)
				{
					this.Transform_0.position += this.Vector3_5[j] - this.Vector3_0[j];
					this.method_12();
				}
			}
		}
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int k = 0; k < this.Vector3_0.Length - 1; k++)
			{
				if (this.Vector3_5[k].y - this.Vector3_0[k].y < this.Vector3_5[k + 1].y - this.Vector3_0[k + 1].y)
				{
					flag = true;
					ref Vector3 ptr = ref this.Vector3_0[k];
					Vector3[] vector3_ = this.Vector3_0;
					int num = k + 1;
					Vector3 vector = this.Vector3_0[k + 1];
					Vector3 vector2 = this.Vector3_0[k];
					ptr = vector;
					vector3_[num] = vector2;
					ptr = ref this.Vector3_5[k];
					Vector3[] vector3_2 = this.Vector3_5;
					int num2 = k + 1;
					vector2 = this.Vector3_5[k + 1];
					vector = this.Vector3_5[k];
					ptr = vector2;
					vector3_2[num2] = vector;
				}
			}
		}
		for (int l = 0; l < this.Vector3_0.Length; l++)
		{
			GClass810.DebugPoint(this.Vector3_0[l], Color.blue, 0.5f, 1000f, true);
		}
		for (int m = 0; m < this.Vector3_5.Length; m++)
		{
			GClass810.DebugPoint(this.Vector3_5[m], Color.red, 0.5f, 1000f, true);
		}
	}

	// Token: 0x0600AFF9 RID: 45049 RVA: 0x0051228C File Offset: 0x0051048C
	public bool method_14(Vector3 point, float distance, out RaycastHit raycastHit)
	{
		RaycastHit[] array = Physics.RaycastAll(point + Vector3.up * 0.5f, Vector3.down, distance, LayerMaskClass.TerrainLowPoly);
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (Vector3.Distance(point, array[i].point) > Vector3.Distance(point, array[i + 1].point))
				{
					flag = true;
					ref RaycastHit ptr = ref array[i];
					RaycastHit[] array2 = array;
					int num = i + 1;
					RaycastHit raycastHit2 = array[i + 1];
					RaycastHit raycastHit3 = array[i];
					ptr = raycastHit2;
					array2[num] = raycastHit3;
				}
			}
		}
		foreach (RaycastHit raycastHit4 in array)
		{
			if (!this.Collider_0.Contains(raycastHit4.collider))
			{
				raycastHit = raycastHit4;
				return true;
			}
		}
		raycastHit = default(RaycastHit);
		return false;
	}

	// Token: 0x0600AFFA RID: 45050 RVA: 0x00512384 File Offset: 0x00510584
	public bool method_15(Vector3 point, float distance)
	{
		RaycastHit[] array = Physics.RaycastAll(point, Vector3.down, distance, LayerMaskClass.TerrainLowPoly);
		bool flag = true;
		int num = 0;
		while (flag && num < 1000)
		{
			flag = false;
			num++;
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (Vector3.Distance(point, array[i].point) > Vector3.Distance(point, array[i + 1].point))
				{
					flag = true;
					ref RaycastHit ptr = ref array[i];
					RaycastHit[] array2 = array;
					int num2 = i + 1;
					RaycastHit raycastHit = array[i + 1];
					RaycastHit raycastHit2 = array[i];
					ptr = raycastHit;
					array2[num2] = raycastHit2;
				}
			}
		}
		foreach (RaycastHit raycastHit3 in array)
		{
			if (!this.Collider_0.Contains(raycastHit3.collider))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600AFFB RID: 45051 RVA: 0x0051246C File Offset: 0x0051066C
	public Vector3 method_16()
	{
		float sqrMagnitude = (this.Vector3_0[0] - this.Vector3_0[2]).sqrMagnitude;
		float sqrMagnitude2 = (this.Vector3_0[0] - this.Vector3_0[3]).sqrMagnitude;
		if (sqrMagnitude >= sqrMagnitude2)
		{
			return this.Vector3_0[3];
		}
		return this.Vector3_0[2];
	}

	// Token: 0x0600AFFC RID: 45052 RVA: 0x005124E0 File Offset: 0x005106E0
	public Vector3 method_17()
	{
		float sqrMagnitude = (this.Vector3_0[0] - this.Vector3_0[2]).sqrMagnitude;
		float sqrMagnitude2 = (this.Vector3_0[0] - this.Vector3_0[3]).sqrMagnitude;
		if (sqrMagnitude <= sqrMagnitude2)
		{
			return this.Vector3_0[3];
		}
		return this.Vector3_0[2];
	}

	// Token: 0x04008E7A RID: 36474
	[NonSerialized]
	public AirdropSynchronizableObject AirdropSynchronizableObject_0;

	// Token: 0x04008E7B RID: 36475
	[NonSerialized]
	public Transform Transform_0_1;

	// Token: 0x04008E7C RID: 36476
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008E7D RID: 36477
	[NonSerialized]
	public BoxCollider BoxCollider_0;

	// Token: 0x04008E7E RID: 36478
	[NonSerialized]
	public TimerClass TimerClass;

	// Token: 0x04008E7F RID: 36479
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008E80 RID: 36480
	[NonSerialized]
	public Vector3[] Vector3_0 = new Vector3[8];

	// Token: 0x04008E81 RID: 36481
	[NonSerialized]
	public EAirdropFallingStage EairdropFallingStage_0;

	// Token: 0x04008E82 RID: 36482
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008E83 RID: 36483
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04008E84 RID: 36484
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04008E85 RID: 36485
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04008E86 RID: 36486
	[NonSerialized]
	public float Float_2;

	// Token: 0x04008E87 RID: 36487
	[NonSerialized]
	public float Float_3;

	// Token: 0x04008E88 RID: 36488
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04008E89 RID: 36489
	[NonSerialized]
	public float Float_4;

	// Token: 0x04008E8A RID: 36490
	[NonSerialized]
	public float Float_5;

	// Token: 0x04008E8B RID: 36491
	[NonSerialized]
	public Collider[] Collider_0;

	// Token: 0x04008E8C RID: 36492
	[NonSerialized]
	public Vector3[] Vector3_5;

	// Token: 0x04008E8D RID: 36493
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008E8E RID: 36494
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x04008E8F RID: 36495
	[NonSerialized]
	public float Float_6;

	// Token: 0x04008E90 RID: 36496
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008E91 RID: 36497
	[NonSerialized]
	public BackendConfigSettingsClass.GClass1741 Gclass1741_0;

	// Token: 0x04008E92 RID: 36498
	[NonSerialized]
	public AirplaneDataPacketStruct AirplaneDataPacketStruct;
}
