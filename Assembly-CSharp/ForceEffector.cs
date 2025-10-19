using System;
using System.Collections;
using Comfort.Common;
using EFT.Animations;
using UnityEngine;

// Token: 0x02000760 RID: 1888
[Serializable]
public class ForceEffector : IEffector
{
	// Token: 0x06003ED0 RID: 16080 RVA: 0x00367294 File Offset: 0x00365494
	public void Initialize(PlayerSpring playerSpring)
	{
		this.CameraRotationSpring = playerSpring.CameraRotation;
		this.CameraPositionSpring = playerSpring.CameraPosition;
		this.HandsRotationSpring = playerSpring.HandsRotation;
		this.WiggleMagnitude = Singleton<BackendConfigSettingsClass>.Instance.AimPunchMagnitude;
		ForceEffector.Val[] vals = this.Vals;
		for (int i = 0; i < vals.Length; i++)
		{
			vals[i].Initialize(playerSpring.CameraRotation, playerSpring.CameraPosition, playerSpring.HandsRotation);
		}
	}

	// Token: 0x06003ED1 RID: 16081 RVA: 0x00367304 File Offset: 0x00365504
	public void Process(float deltaTime)
	{
		if (this.FramesLeft < 0)
		{
			return;
		}
		this.FramesLeft--;
		this.ForceSum = Vector3.Slerp(this.ForceSum, this.Force, 0.16666667f);
		this.Force = this.ForceSum;
		for (int i = 0; i < this.Vals.Length; i++)
		{
			this.Vals[i].Process(this.Force);
		}
		this.Force = Vector3.zero;
	}

	// Token: 0x06003ED2 RID: 16082 RVA: 0x001A1588 File Offset: 0x0019F788
	public string DebugOutput()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003ED3 RID: 16083 RVA: 0x00367384 File Offset: 0x00365584
	public void AddForce(Vector3 direction, float strength = 1f, float hands = 1f, float camera = 1f)
	{
		strength = Mathf.Clamp01(strength);
		if (this.CameraRotationSpring != null && camera > 0f)
		{
			this.CameraRotationSpring.AddAcceleration(direction * camera * this.WiggleMagnitude * strength);
		}
		if (this.HandsRotationSpring != null && hands > 0f)
		{
			this.HandsRotationSpring.AddAcceleration(direction * hands * this.WiggleMagnitude * strength);
		}
	}

	// Token: 0x06003ED4 RID: 16084 RVA: 0x00367404 File Offset: 0x00365604
	public void AddForce(float strength = 1f, float hands = 1f, float camera = 1f)
	{
		Vector3 vector = new Vector3(UnityEngine.Random.Range(-this._eulersNoiseXYMaxValue, this._eulersNoiseXYMaxValue), UnityEngine.Random.Range(-this._eulersNoiseXYMaxValue, this._eulersNoiseXYMaxValue), UnityEngine.Random.Range(-this._eulersNoiseZMaxValue, this._eulersNoiseZMaxValue));
		float num = Vector3.Magnitude(vector);
		if ((double)num > 9.99999974737875E-06)
		{
			vector /= num / UnityEngine.Random.Range(1f - this._deltaRandom, 1f);
		}
		this.AddForce(vector, strength, hands, camera);
	}

	// Token: 0x06003ED5 RID: 16085 RVA: 0x0036748C File Offset: 0x0036568C
	public void method_0(Vector3 force, float hitPower = 1f)
	{
		this.Force += force.normalized * Mathf.Clamp(this.Intensity * hitPower * 0.0005f, 0.0003f, 0.0006f);
		this.FramesLeft = 6;
		Vector3 acceleration = new Vector3(UnityEngine.Random.Range(-this._eulersNoiseXYMaxValue, this._eulersNoiseXYMaxValue), UnityEngine.Random.Range(-this._eulersNoiseXYMaxValue, this._eulersNoiseXYMaxValue), UnityEngine.Random.Range(-this._eulersNoiseZMaxValue, this._eulersNoiseZMaxValue)) * hitPower;
		if (this.CameraRotationSpring != null)
		{
			this.CameraRotationSpring.AddAcceleration(acceleration);
			return;
		}
		Debug.LogError("CameraRotationSpring is null");
	}

	// Token: 0x06003ED6 RID: 16086 RVA: 0x001A158F File Offset: 0x0019F78F
	public IEnumerator GrenadeShake_CO(float strength)
	{
		ForceEffector.Class544 @class = new ForceEffector.Class544(0);
		@class.forceEffector_0 = this;
		@class.strength = strength;
		return @class;
	}

	// Token: 0x06003ED7 RID: 16087 RVA: 0x0036753C File Offset: 0x0036573C
	public void HardShake(float strength)
	{
		Spring cameraRotationSpring = this.CameraRotationSpring;
		if (cameraRotationSpring != null)
		{
			cameraRotationSpring.AddAccelerationLimitless(UnityEngine.Random.onUnitSphere.normalized * strength);
		}
		Spring cameraPositionSpring = this.CameraPositionSpring;
		if (cameraPositionSpring == null)
		{
			return;
		}
		cameraPositionSpring.AddAccelerationLimitless(UnityEngine.Random.onUnitSphere.normalized * (strength * 0.01f));
	}

	// Token: 0x04003300 RID: 13056
	public float Intensity = 1f;

	// Token: 0x04003301 RID: 13057
	[GAttribute7("From 60;To 120;Component 60;Intensity 80", false)]
	public ForceEffector.Val[] Vals;

	// Token: 0x04003302 RID: 13058
	[NonSerialized]
	public bool Initialized;

	// Token: 0x04003303 RID: 13059
	[NonSerialized]
	public Vector3 Force;

	// Token: 0x04003304 RID: 13060
	[NonSerialized]
	public Vector3 ForceSum;

	// Token: 0x04003305 RID: 13061
	[NonSerialized]
	public int FramesLeft;

	// Token: 0x04003306 RID: 13062
	[NonSerialized]
	public Spring CameraRotationSpring;

	// Token: 0x04003307 RID: 13063
	[NonSerialized]
	public Spring CameraPositionSpring;

	// Token: 0x04003308 RID: 13064
	[NonSerialized]
	public Spring HandsRotationSpring;

	// Token: 0x04003309 RID: 13065
	[SerializeField]
	public float _eulersNoiseXYMaxValue = 0.5f;

	// Token: 0x0400330A RID: 13066
	[SerializeField]
	public float _eulersNoiseZMaxValue = 1f;

	// Token: 0x0400330B RID: 13067
	[SerializeField]
	public float _deltaRandom = 0.3f;

	// Token: 0x0400330C RID: 13068
	public float WiggleMagnitude;

	// Token: 0x020024A6 RID: 9382
	[Serializable]
	public class Val
	{
		// Token: 0x060114EE RID: 70894 RVA: 0x006581F8 File Offset: 0x006563F8
		public void Initialize(Spring rootRotation, Spring handsPosition, Spring handsRotation)
		{
			switch (this.To)
			{
			case global::Target.CameraRotation:
				this.Target = rootRotation;
				break;
			case global::Target.HandsPosition:
				this.Target = handsPosition;
				break;
			case global::Target.HandsRotation:
				this.Target = handsRotation;
				break;
			}
			this.Component_1 = (int)this.Component;
			this.FromComponent = (int)this.From;
		}

		// Token: 0x060114EF RID: 70895 RVA: 0x00233E55 File Offset: 0x00232055
		public void Process(Vector3 force)
		{
			this.Target.AddAccelerationLimitless(this.Component_1, force[this.FromComponent] * this.Intensity);
		}

		// Token: 0x0400D8C2 RID: 55490
		public global::ComponentType From;

		// Token: 0x0400D8C3 RID: 55491
		public global::Target To;

		// Token: 0x0400D8C4 RID: 55492
		public global::ComponentType Component;

		// Token: 0x0400D8C5 RID: 55493
		public float Intensity;

		// Token: 0x0400D8C6 RID: 55494
		[NonSerialized]
		public Spring Target;

		// Token: 0x0400D8C7 RID: 55495
		[NonSerialized]
		public int Component_1;

		// Token: 0x0400D8C8 RID: 55496
		[NonSerialized]
		public int FromComponent;
	}
}
