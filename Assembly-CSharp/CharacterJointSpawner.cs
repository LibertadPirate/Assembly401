using System;
using UnityEngine;

// Token: 0x02000558 RID: 1368
[DisallowMultipleComponent]
public class CharacterJointSpawner : JointSpawner
{
	// Token: 0x06002C73 RID: 11379 RVA: 0x00326FC4 File Offset: 0x003251C4
	[ContextMenu("Create")]
	public override Joint Create()
	{
		if (this._joint == null)
		{
			CharacterJoint characterJoint = base.Create() as CharacterJoint;
			characterJoint.swingAxis = this.swingAxis;
			characterJoint.twistLimitSpring = this.twistLimitSpring;
			characterJoint.lowTwistLimit = this.lowTwistLimit;
			characterJoint.highTwistLimit = this.highTwistLimit;
			characterJoint.swingLimitSpring = this.swingLimitSpring;
			characterJoint.swing1Limit = this.swing1Limit;
			characterJoint.swing2Limit = this.swing2Limit;
			characterJoint.enableProjection = this.enableProjection;
			characterJoint.projectionDistance = this.projectionDistance;
			characterJoint.projectionAngle = this.projectionAngle;
		}
		return this._joint;
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x001943EB File Offset: 0x001925EB
	public override Joint CreateComponent()
	{
		return base.gameObject.AddComponent<CharacterJoint>();
	}

	// Token: 0x04002368 RID: 9064
	public Vector3 swingAxis;

	// Token: 0x04002369 RID: 9065
	public CharacterJointSpawner.SoftJointLimitSpring_ twistLimitSpring;

	// Token: 0x0400236A RID: 9066
	public CharacterJointSpawner.SoftJointLimit_ lowTwistLimit;

	// Token: 0x0400236B RID: 9067
	public CharacterJointSpawner.SoftJointLimit_ highTwistLimit;

	// Token: 0x0400236C RID: 9068
	public CharacterJointSpawner.SoftJointLimitSpring_ swingLimitSpring;

	// Token: 0x0400236D RID: 9069
	public CharacterJointSpawner.SoftJointLimit_ swing1Limit;

	// Token: 0x0400236E RID: 9070
	public CharacterJointSpawner.SoftJointLimit_ swing2Limit;

	// Token: 0x0400236F RID: 9071
	public bool enableProjection;

	// Token: 0x04002370 RID: 9072
	public float projectionDistance;

	// Token: 0x04002371 RID: 9073
	public float projectionAngle;

	// Token: 0x0200233D RID: 9021
	[Serializable]
	public struct SoftJointLimitSpring_
	{
		// Token: 0x0601104B RID: 69707 RVA: 0x0064CCF4 File Offset: 0x0064AEF4
		public static implicit operator CharacterJointSpawner.SoftJointLimitSpring_(SoftJointLimitSpring softJointLimitSpring)
		{
			return new CharacterJointSpawner.SoftJointLimitSpring_
			{
				spring = softJointLimitSpring.spring,
				damper = softJointLimitSpring.damper
			};
		}

		// Token: 0x0601104C RID: 69708 RVA: 0x0064CD28 File Offset: 0x0064AF28
		public static implicit operator SoftJointLimitSpring(CharacterJointSpawner.SoftJointLimitSpring_ softJointLimitSpring)
		{
			return new SoftJointLimitSpring
			{
				spring = softJointLimitSpring.spring,
				damper = softJointLimitSpring.damper
			};
		}

		// Token: 0x0400D381 RID: 54145
		public float spring;

		// Token: 0x0400D382 RID: 54146
		public float damper;
	}

	// Token: 0x0200233E RID: 9022
	[Serializable]
	public struct SoftJointLimit_
	{
		// Token: 0x0601104D RID: 69709 RVA: 0x0064CD58 File Offset: 0x0064AF58
		public static implicit operator CharacterJointSpawner.SoftJointLimit_(SoftJointLimit softJointLimit)
		{
			return new CharacterJointSpawner.SoftJointLimit_
			{
				limit = softJointLimit.limit,
				bounciness = softJointLimit.bounciness,
				contactDistance = softJointLimit.contactDistance
			};
		}

		// Token: 0x0601104E RID: 69710 RVA: 0x0064CD98 File Offset: 0x0064AF98
		public static implicit operator SoftJointLimit(CharacterJointSpawner.SoftJointLimit_ softJointLimit)
		{
			return new SoftJointLimit
			{
				limit = softJointLimit.limit,
				bounciness = softJointLimit.bounciness,
				contactDistance = softJointLimit.contactDistance
			};
		}

		// Token: 0x0400D383 RID: 54147
		public float limit;

		// Token: 0x0400D384 RID: 54148
		public float bounciness;

		// Token: 0x0400D385 RID: 54149
		public float contactDistance;
	}
}
