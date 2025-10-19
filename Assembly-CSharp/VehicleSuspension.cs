using System;
using System.Collections;
using EFT.Vehicle.Vehicles;
using UnityEngine;

// Token: 0x020005B4 RID: 1460
public class VehicleSuspension : MonoBehaviour
{
	// Token: 0x06002FD3 RID: 12243 RVA: 0x0019648E File Offset: 0x0019468E
	public void OnDestroy()
	{
		if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
		}
		if (this.coroutine_1 != null)
		{
			base.StopCoroutine(this.coroutine_1);
			this.coroutine_1 = null;
		}
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x00331C78 File Offset: 0x0032FE78
	public void SetSuspensionParams(float restLength, float travel, float springStiffness, float damperStiffness, float wheelRadius)
	{
		this.method_0(this.springFLeft.spring, restLength, travel, springStiffness, damperStiffness, wheelRadius);
		this.method_0(this.springFRight.spring, restLength, travel, springStiffness, damperStiffness, wheelRadius);
		this.method_0(this.springBLeft.spring, restLength, travel, springStiffness, damperStiffness, wheelRadius);
		this.method_0(this.springBRight.spring, restLength, travel, springStiffness, damperStiffness, wheelRadius);
	}

	// Token: 0x06002FD5 RID: 12245 RVA: 0x001964C6 File Offset: 0x001946C6
	public void method_0(VehicleSuspensionSpring spring, float restLength, float travel, float springStiffness, float damperStiffness, float wheelRadius)
	{
		spring.restLenght = restLength;
		spring.springTravel = travel;
		spring.springStiffness = springStiffness;
		spring.damperStiffness = damperStiffness;
		spring.wheelRadius = wheelRadius;
		spring.CalculateBaseParams();
	}

	// Token: 0x06002FD6 RID: 12246 RVA: 0x00331CE8 File Offset: 0x0032FEE8
	public void SetSuspensionInertiaOffset(float offset)
	{
		this.springFLeft.spring.SetOffset(offset);
		this.springFRight.spring.SetOffset(offset);
		this.springBLeft.spring.SetOffset(offset * -1f);
		this.springBRight.spring.SetOffset(offset * -1f);
		this.float_0 = offset;
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x00331D4C File Offset: 0x0032FF4C
	public void SuspensionOn()
	{
		this.springFLeft.spring.gameObject.SetActive(true);
		this.springFRight.spring.gameObject.SetActive(true);
		this.springBLeft.spring.gameObject.SetActive(true);
		this.springBRight.spring.gameObject.SetActive(true);
		this.AddViewCollidersToIgnore();
		this.parentBody.isKinematic = false;
		this.parentBody.useGravity = true;
		EFTPhysicsClass.GClass745.SupportRigidbody(this.parentBody, 1f, null);
		this.joint.yMotion = ConfigurableJointMotion.Free;
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x00331DEC File Offset: 0x0032FFEC
	public void SuspensionOff()
	{
		this.parentBody.isKinematic = true;
		this.parentBody.useGravity = false;
		this.springFLeft.spring.gameObject.SetActive(false);
		this.springFRight.spring.gameObject.SetActive(false);
		this.springBLeft.spring.gameObject.SetActive(false);
		this.springBRight.spring.gameObject.SetActive(false);
		this.suspensionEnabled = false;
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x001964F4 File Offset: 0x001946F4
	public void EnableSuspensionCoroutineStart(float time)
	{
		this.suspensionEnabled = true;
		this.coroutine_0 = base.StartCoroutine(this.method_1(time));
	}

	// Token: 0x06002FDA RID: 12250 RVA: 0x00196510 File Offset: 0x00194710
	public void DisableSuspensionCoroutineStart(float time)
	{
		this.suspensionEnabled = false;
		this.coroutine_1 = base.StartCoroutine(this.method_2(time));
	}

	// Token: 0x06002FDB RID: 12251 RVA: 0x0019652C File Offset: 0x0019472C
	public IEnumerator method_1(float time)
	{
		VehicleSuspension.Class360 @class = new VehicleSuspension.Class360(0);
		@class.vehicleSuspension_0 = this;
		@class.time = time;
		return @class;
	}

	// Token: 0x06002FDC RID: 12252 RVA: 0x00196542 File Offset: 0x00194742
	public IEnumerator method_2(float time)
	{
		VehicleSuspension.Class359 @class = new VehicleSuspension.Class359(0);
		@class.vehicleSuspension_0 = this;
		@class.time = time;
		return @class;
	}

	// Token: 0x06002FDD RID: 12253 RVA: 0x00331E70 File Offset: 0x00330070
	public void AddViewCollidersToIgnore()
	{
		foreach (Collider collider in this.ViewRoot.GetComponentsInChildren<Collider>())
		{
			Physics.IgnoreCollision(this.SuspensionCollider, collider);
		}
	}

	// Token: 0x040025B7 RID: 9655
	public Rigidbody parentBody;

	// Token: 0x040025B8 RID: 9656
	public ConfigurableJoint joint;

	// Token: 0x040025B9 RID: 9657
	public SuspensionSpring springFLeft;

	// Token: 0x040025BA RID: 9658
	public SuspensionSpring springFRight;

	// Token: 0x040025BB RID: 9659
	public SuspensionSpring springBLeft;

	// Token: 0x040025BC RID: 9660
	public SuspensionSpring springBRight;

	// Token: 0x040025BD RID: 9661
	public bool suspensionEnabled;

	// Token: 0x040025BE RID: 9662
	public Collider SuspensionCollider;

	// Token: 0x040025BF RID: 9663
	public GameObject ViewRoot;

	// Token: 0x040025C0 RID: 9664
	private Coroutine coroutine_0;

	// Token: 0x040025C1 RID: 9665
	private Coroutine coroutine_1;

	// Token: 0x040025C2 RID: 9666
	private float float_0;
}
