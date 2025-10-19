using System;
using UnityEngine;

// Token: 0x02000559 RID: 1369
[DisallowMultipleComponent]
public class ConfigurableJointSpawner : JointSpawner
{
	// Token: 0x06002C76 RID: 11382 RVA: 0x00327088 File Offset: 0x00325288
	public override Joint Create()
	{
		if (this._joint == null)
		{
			ConfigurableJoint configurableJoint = base.Create() as ConfigurableJoint;
			configurableJoint.projectionAngle = this.projectionAngle;
			configurableJoint.projectionDistance = this.projectionDistance;
			configurableJoint.projectionMode = this.projectionMode;
			configurableJoint.slerpDrive = this.slerpDrive;
			configurableJoint.angularYZDrive = this.angularYZDrive;
			configurableJoint.angularXDrive = this.angularXDrive;
			configurableJoint.rotationDriveMode = this.rotationDriveMode;
			configurableJoint.targetAngularVelocity = this.targetAngularVelocity;
			configurableJoint.targetRotation = this.targetRotation;
			configurableJoint.zDrive = this.zDrive;
			configurableJoint.yDrive = this.yDrive;
			configurableJoint.xDrive = this.xDrive;
			configurableJoint.targetVelocity = this.targetVelocity;
			configurableJoint.targetPosition = this.targetPosition;
			configurableJoint.angularZLimit = this.angularZLimit;
			configurableJoint.angularYLimit = this.angularYLimit;
			configurableJoint.highAngularXLimit = this.highAngularXLimit;
			configurableJoint.lowAngularXLimit = this.lowAngularXLimit;
			configurableJoint.linearLimit = this.linearLimit;
			configurableJoint.angularYZLimitSpring = this.angularYZLimitSpring;
			configurableJoint.angularXLimitSpring = this.angularXLimitSpring;
			configurableJoint.linearLimitSpring = this.linearLimitSpring;
			configurableJoint.angularZMotion = this.angularZMotion;
			configurableJoint.angularYMotion = this.angularYMotion;
			configurableJoint.angularXMotion = this.angularXMotion;
			configurableJoint.zMotion = this.zMotion;
			configurableJoint.yMotion = this.yMotion;
			configurableJoint.xMotion = this.xMotion;
			configurableJoint.secondaryAxis = this.secondaryAxis;
			configurableJoint.configuredInWorldSpace = this.configuredInWorldSpace;
			configurableJoint.swapBodies = this.swapBodies;
		}
		return this._joint;
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x00194400 File Offset: 0x00192600
	public override Joint CreateComponent()
	{
		return base.gameObject.AddComponent<ConfigurableJoint>();
	}

	// Token: 0x04002372 RID: 9074
	public float projectionAngle;

	// Token: 0x04002373 RID: 9075
	public float projectionDistance;

	// Token: 0x04002374 RID: 9076
	[GAttribute10(typeof(JointProjectionMode))]
	public JointProjectionMode projectionMode;

	// Token: 0x04002375 RID: 9077
	public ConfigurableJointSpawner.JointDrive_ slerpDrive;

	// Token: 0x04002376 RID: 9078
	public ConfigurableJointSpawner.JointDrive_ angularYZDrive;

	// Token: 0x04002377 RID: 9079
	public ConfigurableJointSpawner.JointDrive_ angularXDrive;

	// Token: 0x04002378 RID: 9080
	[GAttribute10(typeof(RotationDriveMode))]
	public RotationDriveMode rotationDriveMode;

	// Token: 0x04002379 RID: 9081
	public Vector3 targetAngularVelocity;

	// Token: 0x0400237A RID: 9082
	public Quaternion targetRotation;

	// Token: 0x0400237B RID: 9083
	public ConfigurableJointSpawner.JointDrive_ zDrive;

	// Token: 0x0400237C RID: 9084
	public ConfigurableJointSpawner.JointDrive_ yDrive;

	// Token: 0x0400237D RID: 9085
	public ConfigurableJointSpawner.JointDrive_ xDrive;

	// Token: 0x0400237E RID: 9086
	public Vector3 targetVelocity;

	// Token: 0x0400237F RID: 9087
	public Vector3 targetPosition;

	// Token: 0x04002380 RID: 9088
	public ConfigurableJointSpawner.SoftJointLimit_ angularZLimit;

	// Token: 0x04002381 RID: 9089
	public ConfigurableJointSpawner.SoftJointLimit_ angularYLimit;

	// Token: 0x04002382 RID: 9090
	public ConfigurableJointSpawner.SoftJointLimit_ highAngularXLimit;

	// Token: 0x04002383 RID: 9091
	public ConfigurableJointSpawner.SoftJointLimit_ lowAngularXLimit;

	// Token: 0x04002384 RID: 9092
	public ConfigurableJointSpawner.SoftJointLimit_ linearLimit;

	// Token: 0x04002385 RID: 9093
	public ConfigurableJointSpawner.SoftJointLimitSpring_ angularYZLimitSpring;

	// Token: 0x04002386 RID: 9094
	public ConfigurableJointSpawner.SoftJointLimitSpring_ angularXLimitSpring;

	// Token: 0x04002387 RID: 9095
	public ConfigurableJointSpawner.SoftJointLimitSpring_ linearLimitSpring;

	// Token: 0x04002388 RID: 9096
	[GAttribute10(typeof(ConfigurableJointMotion))]
	public ConfigurableJointMotion angularZMotion;

	// Token: 0x04002389 RID: 9097
	[GAttribute10(typeof(ConfigurableJointMotion))]
	public ConfigurableJointMotion angularYMotion;

	// Token: 0x0400238A RID: 9098
	[GAttribute10(typeof(ConfigurableJointMotion))]
	public ConfigurableJointMotion angularXMotion;

	// Token: 0x0400238B RID: 9099
	[GAttribute10(typeof(ConfigurableJointMotion))]
	public ConfigurableJointMotion zMotion;

	// Token: 0x0400238C RID: 9100
	[GAttribute10(typeof(ConfigurableJointMotion))]
	public ConfigurableJointMotion yMotion;

	// Token: 0x0400238D RID: 9101
	[GAttribute10(typeof(ConfigurableJointMotion))]
	public ConfigurableJointMotion xMotion;

	// Token: 0x0400238E RID: 9102
	public Vector3 secondaryAxis;

	// Token: 0x0400238F RID: 9103
	public bool configuredInWorldSpace;

	// Token: 0x04002390 RID: 9104
	public bool swapBodies;

	// Token: 0x0200233F RID: 9023
	[Serializable]
	public struct SoftJointLimitSpring_
	{
		// Token: 0x0601104F RID: 69711 RVA: 0x0064CDD8 File Offset: 0x0064AFD8
		public static implicit operator ConfigurableJointSpawner.SoftJointLimitSpring_(SoftJointLimitSpring softJointLimitSpring)
		{
			return new ConfigurableJointSpawner.SoftJointLimitSpring_
			{
				spring = softJointLimitSpring.spring,
				damper = softJointLimitSpring.damper
			};
		}

		// Token: 0x06011050 RID: 69712 RVA: 0x0064CE0C File Offset: 0x0064B00C
		public static implicit operator SoftJointLimitSpring(ConfigurableJointSpawner.SoftJointLimitSpring_ softJointLimitSpring)
		{
			return new SoftJointLimitSpring
			{
				spring = softJointLimitSpring.spring,
				damper = softJointLimitSpring.damper
			};
		}

		// Token: 0x0400D386 RID: 54150
		public float spring;

		// Token: 0x0400D387 RID: 54151
		public float damper;
	}

	// Token: 0x02002340 RID: 9024
	[Serializable]
	public struct SoftJointLimit_
	{
		// Token: 0x06011051 RID: 69713 RVA: 0x0064CE3C File Offset: 0x0064B03C
		public static implicit operator ConfigurableJointSpawner.SoftJointLimit_(SoftJointLimit softJointLimit)
		{
			return new ConfigurableJointSpawner.SoftJointLimit_
			{
				limit = softJointLimit.limit,
				bounciness = softJointLimit.bounciness,
				contactDistance = softJointLimit.contactDistance
			};
		}

		// Token: 0x06011052 RID: 69714 RVA: 0x0064CE7C File Offset: 0x0064B07C
		public static implicit operator SoftJointLimit(ConfigurableJointSpawner.SoftJointLimit_ softJointLimit)
		{
			return new SoftJointLimit
			{
				limit = softJointLimit.limit,
				bounciness = softJointLimit.bounciness,
				contactDistance = softJointLimit.contactDistance
			};
		}

		// Token: 0x0400D388 RID: 54152
		public float limit;

		// Token: 0x0400D389 RID: 54153
		public float bounciness;

		// Token: 0x0400D38A RID: 54154
		public float contactDistance;
	}

	// Token: 0x02002341 RID: 9025
	[Serializable]
	public struct JointDrive_
	{
		// Token: 0x06011053 RID: 69715 RVA: 0x0064CEBC File Offset: 0x0064B0BC
		public static implicit operator ConfigurableJointSpawner.JointDrive_(JointDrive jointDrive)
		{
			return new ConfigurableJointSpawner.JointDrive_
			{
				positionSpring = jointDrive.positionSpring,
				positionDamper = jointDrive.positionDamper,
				maximumForce = jointDrive.maximumForce
			};
		}

		// Token: 0x06011054 RID: 69716 RVA: 0x0064CEFC File Offset: 0x0064B0FC
		public static implicit operator JointDrive(ConfigurableJointSpawner.JointDrive_ jointDrive)
		{
			return new JointDrive
			{
				positionSpring = jointDrive.positionSpring,
				positionDamper = jointDrive.positionDamper,
				maximumForce = jointDrive.maximumForce
			};
		}

		// Token: 0x0400D38B RID: 54155
		public float positionSpring;

		// Token: 0x0400D38C RID: 54156
		public float positionDamper;

		// Token: 0x0400D38D RID: 54157
		public float maximumForce;
	}
}
