using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005B7 RID: 1463
public class WheelDrive : MonoBehaviour
{
	// Token: 0x06002FE3 RID: 12259 RVA: 0x00331FC4 File Offset: 0x003301C4
	public void Start()
	{
		this.vector3_0 = Vector3.Lerp(this.frontWheels[0].transform.position, this.frontWheels[1].transform.position, 0.5f);
		this.vector3_0 = base.transform.InverseTransformPoint(this.vector3_0);
		this.wheelCollider_0 = base.GetComponentsInChildren<WheelCollider>();
		this.wheelGraphics = new Transform[this.wheelCollider_0.Length];
		for (int i = 0; i < this.wheelCollider_0.Length; i++)
		{
			WheelCollider wheelCollider = this.wheelCollider_0[i];
			this.wheelGraphics[i] = wheelCollider.transform.GetChild(0);
		}
		this.method_1();
		base.StartCoroutine(this.Sleep());
	}

	// Token: 0x06002FE4 RID: 12260 RVA: 0x001965A1 File Offset: 0x001947A1
	public IEnumerator Sleep()
	{
		WheelDrive.Class361 @class = new WheelDrive.Class361(0);
		@class.wheelDrive_0 = this;
		return @class;
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x00332080 File Offset: 0x00330280
	public void OnEnable()
	{
		this.rigidbody_0 = this._rigidSpawner.Create();
		this.rigidbody_0.drag = 0f;
		EFTPhysicsClass.GClass745.SupportRigidbody(this.rigidbody_0, 1f, null);
		if (this._bumperSpawner != null)
		{
			this.rigidbody_1 = this._bumperSpawner.Create();
			EFTPhysicsClass.GClass745.SupportRigidbody(this.rigidbody_1, 1f, null);
		}
		if (this._chassisCollider != null && this._bumperCollider != null)
		{
			Physics.IgnoreCollision(this._chassisCollider, this._bumperCollider);
		}
		WheelCollider[] array = this.wheelCollider_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = true;
		}
		if (this.ES != null)
		{
			this.ES.SetRigidbody(this.rigidbody_0);
			this.ES.enabled = true;
		}
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x00332168 File Offset: 0x00330368
	public void OnDisable()
	{
		this._rigidSpawner.Remove();
		this.rigidbody_0 = null;
		if (this._bumperSpawner != null)
		{
			this._bumperSpawner.Remove();
			this.rigidbody_1 = null;
		}
		WheelCollider[] array = this.wheelCollider_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
		if (this.ES != null)
		{
			this.ES.SetRigidbody(null);
			this.ES.enabled = false;
		}
	}

	// Token: 0x06002FE7 RID: 12263 RVA: 0x001965B0 File Offset: 0x001947B0
	public void OnDrawGizmosSelected()
	{
		Gizmos.DrawSphere(this.SteerTarget, 0.5f);
	}

	// Token: 0x06002FE8 RID: 12264 RVA: 0x003321EC File Offset: 0x003303EC
	public void Steer(Vector3 point)
	{
		this.SteerTarget = point;
		Vector3 lhs = new Vector3(this.rigidbody_0.velocity.x, 0f, this.rigidbody_0.velocity.z);
		Vector3 vector = this.SteerTarget - base.transform.TransformPoint(this.vector3_0);
		Debug.DrawRay(base.transform.TransformPoint(this.vector3_0), vector, Color.red, Time.deltaTime);
		Vector3 forward = base.transform.forward;
		float num = Vector3.Dot(forward, vector);
		this.Gear = ((num > 0f) ? WheelDrive.EGear.Fwd : WheelDrive.EGear.Back);
		float value = Vector3.Distance(base.transform.TransformPoint(this.vector3_0), point);
		float t = Mathf.InverseLerp(this.MinSpeedAtDistance.y, this.MaxpeedAtDistance.y, value);
		this.Torque = Mathf.Lerp(this.MinSpeedAtDistance.x, this.MaxpeedAtDistance.x, t);
		this.Torque *= this.SpeedByTurnAngel.Evaluate(Mathf.Abs(num));
		Vector3 a = (this.Gear == WheelDrive.EGear.Fwd) ? new Vector3(forward.x, 0f, forward.z) : new Vector3(-forward.x, 0f, -forward.z);
		Vector3 vector2 = new Vector3(vector.x, 0f, vector.z);
		this.bool_0 = (lhs.magnitude > 1f && Vector3.Dot(lhs, vector2) < 0f);
		float num2 = Mathf.Clamp(this.method_0(a, vector2), -30f, 30f);
		if (this.Gear == WheelDrive.EGear.Back)
		{
			num2 = -num2;
			this.Torque = -this.Torque;
		}
		this.float_0 = Mathf.Lerp(this.float_0, num2, this.SteerSpeed * Time.deltaTime);
		foreach (WheelCollider wheelCollider in this.frontWheels)
		{
			wheelCollider.steerAngle = this.float_0;
			wheelCollider.motorTorque = this.Torque;
		}
		foreach (WheelCollider wheelCollider2 in this.wheelCollider_0)
		{
			wheelCollider2.brakeTorque = (this.bool_0 ? this.BrakeTorque : 0f);
			if (this.bool_0)
			{
				wheelCollider2.motorTorque = 0f;
			}
		}
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x001965C2 File Offset: 0x001947C2
	public float method_0(Vector3 a, Vector3 b)
	{
		return Vector3.Angle(a, b) * Mathf.Sign(Vector3.Cross(a, b).y);
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x00332460 File Offset: 0x00330660
	public void Update()
	{
		this.wheelCollider_0[0].ConfigureVehicleSubsteps(this.criticalSpeed, this.stepsBelow, this.stepsAbove);
		for (int i = 0; i < this.wheelCollider_0.Length; i++)
		{
			Vector3 position;
			Quaternion rotation;
			this.wheelCollider_0[i].GetWorldPose(out position, out rotation);
			Transform transform = this.wheelGraphics[i];
			transform.position = position;
			transform.rotation = rotation;
		}
		this.Ballistics.SetPositionAndRotation(base.transform.position, base.transform.rotation);
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x003324E8 File Offset: 0x003306E8
	public void ManualBrake()
	{
		foreach (WheelCollider wheelCollider in this.wheelCollider_0)
		{
			wheelCollider.brakeTorque = this.BrakeTorque;
			wheelCollider.motorTorque = 0f;
		}
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x001965DD File Offset: 0x001947DD
	public void method_1()
	{
		if (MonoBehaviourSingleton<BetterAudio>.Instantiated && !(this.AudioSource == null))
		{
			this.AudioSource.outputAudioMixerGroup = MonoBehaviourSingleton<BetterAudio>.Instance.EnvTechnicalSoundsGroup;
			return;
		}
	}

	// Token: 0x040025C9 RID: 9673
	[SerializeField]
	private RigidbodySpawner _rigidSpawner;

	// Token: 0x040025CA RID: 9674
	[SerializeField]
	private Transform Ballistics;

	// Token: 0x040025CB RID: 9675
	[SerializeField]
	private RigidbodySpawner _bumperSpawner;

	// Token: 0x040025CC RID: 9676
	[SerializeField]
	private Collider _chassisCollider;

	// Token: 0x040025CD RID: 9677
	[SerializeField]
	private Collider _bumperCollider;

	// Token: 0x040025CE RID: 9678
	public WheelDrive.EGear Gear;

	// Token: 0x040025CF RID: 9679
	public Vector3 SteerTarget;

	// Token: 0x040025D0 RID: 9680
	public Transform SteerTargetTransform;

	// Token: 0x040025D1 RID: 9681
	public float Torque;

	// Token: 0x040025D2 RID: 9682
	public Vector2 MinSpeedAtDistance;

	// Token: 0x040025D3 RID: 9683
	public Vector2 MaxpeedAtDistance;

	// Token: 0x040025D4 RID: 9684
	public float BrakeTorque = 400f;

	// Token: 0x040025D5 RID: 9685
	public float SteerSpeed = 1000f;

	// Token: 0x040025D6 RID: 9686
	public Vector2 SpeedByTurnAngel = new Vector2(1f, 1f);

	// Token: 0x040025D7 RID: 9687
	private float float_0;

	// Token: 0x040025D8 RID: 9688
	private bool bool_0;

	// Token: 0x040025D9 RID: 9689
	public EasySuspension ES;

	// Token: 0x040025DA RID: 9690
	private Rigidbody rigidbody_0;

	// Token: 0x040025DB RID: 9691
	private Rigidbody rigidbody_1;

	// Token: 0x040025DC RID: 9692
	[Tooltip("The vehicle's speed when the physics engine can use different amount of sub-steps (in m/s).")]
	public float criticalSpeed = 5f;

	// Token: 0x040025DD RID: 9693
	[Tooltip("Simulation sub-steps when the speed is above critical.")]
	public int stepsBelow = 5;

	// Token: 0x040025DE RID: 9694
	[Tooltip("Simulation sub-steps when the speed is below critical.")]
	public int stepsAbove = 1;

	// Token: 0x040025DF RID: 9695
	private WheelCollider[] wheelCollider_0 = new WheelCollider[0];

	// Token: 0x040025E0 RID: 9696
	private Vector3 vector3_0;

	// Token: 0x040025E1 RID: 9697
	public WheelCollider[] frontWheels;

	// Token: 0x040025E2 RID: 9698
	public AudioSource AudioSource;

	// Token: 0x040025E3 RID: 9699
	public AudioClip OnStartSound;

	// Token: 0x040025E4 RID: 9700
	public Transform[] wheelGraphics;

	// Token: 0x02002393 RID: 9107
	public enum EGear
	{
		// Token: 0x0400D495 RID: 54421
		Back,
		// Token: 0x0400D496 RID: 54422
		Fwd
	}
}
