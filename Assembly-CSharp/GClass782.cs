using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000648 RID: 1608
public class GClass782 : ICharacterController
{
	// Token: 0x170008E7 RID: 2279
	// (get) Token: 0x06003627 RID: 13863 RVA: 0x0019AC75 File Offset: 0x00198E75
	// (set) Token: 0x06003628 RID: 13864 RVA: 0x0019AC82 File Offset: 0x00198E82
	public bool isEnabled
	{
		get
		{
			return this.CapsuleCollider_0.enabled;
		}
		set
		{
			this.CapsuleCollider_0.enabled = value;
		}
	}

	// Token: 0x170008E8 RID: 2280
	// (get) Token: 0x06003629 RID: 13865 RVA: 0x0019AC90 File Offset: 0x00198E90
	// (set) Token: 0x0600362A RID: 13866 RVA: 0x0019AC9D File Offset: 0x00198E9D
	public Vector3 center
	{
		get
		{
			return this.CapsuleCollider_0.center;
		}
		set
		{
			this.CapsuleCollider_0.center = value;
		}
	}

	// Token: 0x170008E9 RID: 2281
	// (get) Token: 0x0600362B RID: 13867 RVA: 0x0019ACAB File Offset: 0x00198EAB
	// (set) Token: 0x0600362C RID: 13868 RVA: 0x0019ACB3 File Offset: 0x00198EB3
	public CollisionFlags collisionFlags { get; set; }

	// Token: 0x170008EA RID: 2282
	// (get) Token: 0x0600362D RID: 13869 RVA: 0x0019ACBC File Offset: 0x00198EBC
	// (set) Token: 0x0600362E RID: 13870 RVA: 0x0019ACC4 File Offset: 0x00198EC4
	public bool detectCollisions { get; set; }

	// Token: 0x170008EB RID: 2283
	// (get) Token: 0x0600362F RID: 13871 RVA: 0x0019ACCD File Offset: 0x00198ECD
	// (set) Token: 0x06003630 RID: 13872 RVA: 0x0019ACDA File Offset: 0x00198EDA
	public float height
	{
		get
		{
			return this.CapsuleCollider_0.height;
		}
		set
		{
			this.CapsuleCollider_0.height = value;
			if (this.action_0 != null)
			{
				this.action_0(value);
			}
		}
	}

	// Token: 0x170008EC RID: 2284
	// (get) Token: 0x06003631 RID: 13873 RVA: 0x0019ACFC File Offset: 0x00198EFC
	// (set) Token: 0x06003632 RID: 13874 RVA: 0x0019AD04 File Offset: 0x00198F04
	public bool isGrounded { get; set; }

	// Token: 0x170008ED RID: 2285
	// (get) Token: 0x06003633 RID: 13875 RVA: 0x0019AD0D File Offset: 0x00198F0D
	// (set) Token: 0x06003634 RID: 13876 RVA: 0x0019AD15 File Offset: 0x00198F15
	public float skinWidth
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			this.Float_0 = value;
		}
	}

	// Token: 0x170008EE RID: 2286
	// (get) Token: 0x06003635 RID: 13877 RVA: 0x0019AD1E File Offset: 0x00198F1E
	// (set) Token: 0x06003636 RID: 13878 RVA: 0x0019AD2B File Offset: 0x00198F2B
	public float radius
	{
		get
		{
			return this.CapsuleCollider_0.radius;
		}
		set
		{
			this.CapsuleCollider_0.radius = value;
		}
	}

	// Token: 0x170008EF RID: 2287
	// (get) Token: 0x06003637 RID: 13879 RVA: 0x0019AD39 File Offset: 0x00198F39
	// (set) Token: 0x06003638 RID: 13880 RVA: 0x0019AD41 File Offset: 0x00198F41
	public float slopeLimit { get; set; }

	// Token: 0x170008F0 RID: 2288
	// (get) Token: 0x06003639 RID: 13881 RVA: 0x0019AD4A File Offset: 0x00198F4A
	// (set) Token: 0x0600363A RID: 13882 RVA: 0x0019AD52 File Offset: 0x00198F52
	public float stepOffset { get; set; }

	// Token: 0x170008F1 RID: 2289
	// (get) Token: 0x0600363B RID: 13883 RVA: 0x0019AD5B File Offset: 0x00198F5B
	// (set) Token: 0x0600363C RID: 13884 RVA: 0x0019AD63 File Offset: 0x00198F63
	public Vector3 velocity
	{
		get
		{
			return this.Vector3_0;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x170008F2 RID: 2290
	// (get) Token: 0x0600363D RID: 13885 RVA: 0x0019AD6A File Offset: 0x00198F6A
	// (set) Token: 0x0600363E RID: 13886 RVA: 0x0019AD72 File Offset: 0x00198F72
	public Rigidbody attachedRigidbody
	{
		get
		{
			return this.Rigidbody_0;
		}
		set
		{
			this.Rigidbody_0 = value;
		}
	}

	// Token: 0x170008F3 RID: 2291
	// (get) Token: 0x0600363F RID: 13887 RVA: 0x0019AD7B File Offset: 0x00198F7B
	// (set) Token: 0x06003640 RID: 13888 RVA: 0x0019AD88 File Offset: 0x00198F88
	public Bounds bounds
	{
		get
		{
			return this.CapsuleCollider_0.bounds;
		}
		set
		{
		}
	}

	// Token: 0x170008F4 RID: 2292
	// (get) Token: 0x06003641 RID: 13889 RVA: 0x0019AD8A File Offset: 0x00198F8A
	// (set) Token: 0x06003642 RID: 13890 RVA: 0x0019AD97 File Offset: 0x00198F97
	public float contactOffset
	{
		get
		{
			return this.CapsuleCollider_0.contactOffset;
		}
		set
		{
			this.CapsuleCollider_0.contactOffset = value;
		}
	}

	// Token: 0x170008F5 RID: 2293
	// (get) Token: 0x06003643 RID: 13891 RVA: 0x0019ADA5 File Offset: 0x00198FA5
	public virtual float _distanceRaycast
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x170008F6 RID: 2294
	// (get) Token: 0x06003644 RID: 13892 RVA: 0x0019ADAC File Offset: 0x00198FAC
	public bool SupportDepenetration
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170008F7 RID: 2295
	// (get) Token: 0x06003645 RID: 13893 RVA: 0x0019ADAF File Offset: 0x00198FAF
	public virtual bool UseAsyncMoveValidation
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003646 RID: 13894 RVA: 0x0019ADB2 File Offset: 0x00198FB2
	public virtual void SetSteerDirection(Vector3 steerDirection)
	{
	}

	// Token: 0x170008F8 RID: 2296
	// (get) Token: 0x06003647 RID: 13895 RVA: 0x0019ADB4 File Offset: 0x00198FB4
	// (set) Token: 0x06003648 RID: 13896 RVA: 0x0019ADBC File Offset: 0x00198FBC
	public float SpeedLimit { get; set; } = -1f;

	// Token: 0x170008F9 RID: 2297
	// (get) Token: 0x06003649 RID: 13897 RVA: 0x0019ADC5 File Offset: 0x00198FC5
	// (set) Token: 0x0600364A RID: 13898 RVA: 0x0019ADCD File Offset: 0x00198FCD
	public bool IsSpeedLimitWasEnabledAtTheFrame { get; set; }

	// Token: 0x170008FA RID: 2298
	// (get) Token: 0x0600364B RID: 13899 RVA: 0x0019ADD6 File Offset: 0x00198FD6
	// (set) Token: 0x0600364C RID: 13900 RVA: 0x0019ADDE File Offset: 0x00198FDE
	public bool IsMoveIgnored { get; set; }

	// Token: 0x140000AF RID: 175
	// (add) Token: 0x0600364D RID: 13901 RVA: 0x00344DFC File Offset: 0x00342FFC
	// (remove) Token: 0x0600364E RID: 13902 RVA: 0x00344E34 File Offset: 0x00343034
	public event Action<float> OnHeightChanged
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600364F RID: 13903 RVA: 0x00344E6C File Offset: 0x0034306C
	public GClass782(bool performMovementValidation, CapsuleCollider collider, Rigidbody rigidbody, IPlayer player, float skinWidth, LayerMask maskToValidateMove)
	{
		this.LayerMask_0 = maskToValidateMove;
		this.PerformMovementValidation(performMovementValidation);
		this.CapsuleCollider_0 = collider;
		this.Rigidbody_0 = rigidbody;
		this.Iplayer_0 = player;
		this.Float_0 = skinWidth;
		this.Gclass737_0 = GClass736.Instance.CreateContainerForBatch("AnimationCallbackBatch");
	}

	// Token: 0x06003650 RID: 13904 RVA: 0x0019ADE7 File Offset: 0x00198FE7
	public void Dispose()
	{
		this.Gclass737_0.Dispose();
	}

	// Token: 0x06003651 RID: 13905 RVA: 0x0019ADF4 File Offset: 0x00198FF4
	public void PerformMovementValidation(bool performMovementValidation)
	{
		this.Bool_0 = performMovementValidation;
	}

	// Token: 0x06003652 RID: 13906 RVA: 0x00344ED4 File Offset: 0x003430D4
	public virtual CollisionFlags Move(Vector3 motion, float deltaTime)
	{
		this.Vector3_1 = this.CapsuleCollider_0.transform.position;
		this.Vector3_2 = motion;
		Vector3 position = this.CapsuleCollider_0.transform.position;
		if (this.Bool_0 && !this.method_0(this.Vector3_1, motion))
		{
			return CollisionFlags.Sides;
		}
		return this.UpdateDelayedMoveLogic();
	}

	// Token: 0x06003653 RID: 13907 RVA: 0x00344F30 File Offset: 0x00343130
	public bool method_0(Vector3 currentPoint, Vector3 motion)
	{
		Vector3 origin = currentPoint + this.CapsuleCollider_0.center;
		float maxDistance = motion.magnitude + this._distanceRaycast;
		RaycastHit hitInfo;
		return !Physics.Raycast(origin, motion, out hitInfo, maxDistance, this.LayerMask_0, QueryTriggerInteraction.Ignore) || this.method_2(hitInfo) || EFTPhysicsClass.GetIgnoreCollision(this.CapsuleCollider_0, hitInfo.collider);
	}

	// Token: 0x06003654 RID: 13908 RVA: 0x00344F98 File Offset: 0x00343198
	public void method_1(Vector3 currentPoint, Vector3 motion)
	{
		Vector3 from = currentPoint + this.CapsuleCollider_0.center;
		float distance = motion.magnitude + this._distanceRaycast;
		this.Gclass737_0.SetNewCommand(new RaycastCommand(from, motion, distance, this.LayerMask_0, 1));
		this.Bool_5 = true;
	}

	// Token: 0x06003655 RID: 13909 RVA: 0x00344FEC File Offset: 0x003431EC
	public CollisionFlags UpdateDelayedMoveLogic()
	{
		if (this.Bool_5)
		{
			this.Bool_5 = false;
			bool flag = true;
			if (this.Gclass737_0.ResultIsActual && this.Gclass737_0.Result.collider != null)
			{
				RaycastHit result = this.Gclass737_0.Result;
				if (!this.method_2(result) && !EFTPhysicsClass.GetIgnoreCollision(this.CapsuleCollider_0, result.collider))
				{
					flag = false;
				}
			}
			if (!flag)
			{
				return CollisionFlags.Sides;
			}
		}
		Vector3 vector = this.Vector3_1 + this.Vector3_2;
		if (this.method_3())
		{
			this.Rigidbody_0.MovePosition(vector);
		}
		else
		{
			this.Iplayer_0.PlayerBones.BodyTransform.position = vector;
		}
		this.method_4(this.Vector3_1, vector, Time.deltaTime);
		return CollisionFlags.None;
	}

	// Token: 0x06003656 RID: 13910 RVA: 0x003450B4 File Offset: 0x003432B4
	public bool method_2(RaycastHit hitInfo)
	{
		if (hitInfo.collider.gameObject.layer == LayerMaskClass.DoorLayer)
		{
			WorldInteractiveObject componentInParent = hitInfo.collider.gameObject.GetComponentInParent<WorldInteractiveObject>();
			if (componentInParent != null && (componentInParent.DoorState == EDoorState.Open || componentInParent.DoorState == EDoorState.Interacting))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003657 RID: 13911 RVA: 0x0019ADFD File Offset: 0x00198FFD
	public bool method_3()
	{
		return this.Rigidbody_0 != null && EFTPhysicsClass.SyncTransformsClass.UpdateControlledByUnity;
	}

	// Token: 0x06003658 RID: 13912 RVA: 0x0019AE14 File Offset: 0x00199014
	public bool SimpleMove(Vector3 motion)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003659 RID: 13913 RVA: 0x0019AE1B File Offset: 0x0019901B
	public void CopyFields(ICharacterController characterController)
	{
		GClass779.CopyFields(this, characterController);
	}

	// Token: 0x0600365A RID: 13914 RVA: 0x0019AE24 File Offset: 0x00199024
	public void CopyFields(CharacterStruct footprint)
	{
		GClass779.CopyFields(this, footprint);
	}

	// Token: 0x0600365B RID: 13915 RVA: 0x0019AE2D File Offset: 0x0019902D
	public CharacterStruct GetFootprint()
	{
		return GClass779.GetFootprint(this);
	}

	// Token: 0x0600365C RID: 13916 RVA: 0x0019AE35 File Offset: 0x00199035
	public Collider GetCollider()
	{
		return this.CapsuleCollider_0;
	}

	// Token: 0x170008FB RID: 2299
	// (get) Token: 0x0600365D RID: 13917 RVA: 0x0019AE3D File Offset: 0x0019903D
	public virtual bool ShouldStickToGround
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600365E RID: 13918 RVA: 0x0019AE40 File Offset: 0x00199040
	public void method_4(Vector3 currentPoint, Vector3 destinationPoint, float deltaTime)
	{
		if (this.method_3())
		{
			this.Vector3_0 = this.Rigidbody_0.velocity;
			return;
		}
		this.Vector3_0 = (destinationPoint - currentPoint) / deltaTime;
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x0019AE6F File Offset: 0x0019906F
	public void SetEnableVerticalDepenetration(bool enable)
	{
	}

	// Token: 0x04002AE3 RID: 10979
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002AE4 RID: 10980
	[NonSerialized]
	public CapsuleCollider CapsuleCollider_0;

	// Token: 0x04002AE5 RID: 10981
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x04002AE6 RID: 10982
	[NonSerialized]
	public Rigidbody Rigidbody_0;

	// Token: 0x04002AE7 RID: 10983
	[CompilerGenerated]
	[NonSerialized]
	public CollisionFlags CollisionFlags_0;

	// Token: 0x04002AE8 RID: 10984
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002AE9 RID: 10985
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04002AEA RID: 10986
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002AEB RID: 10987
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04002AEC RID: 10988
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04002AED RID: 10989
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04002AEE RID: 10990
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x04002AEF RID: 10991
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04002AF0 RID: 10992
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04002AF1 RID: 10993
	[CompilerGenerated]
	private Action<float> action_0;

	// Token: 0x04002AF2 RID: 10994
	[NonSerialized]
	public LayerMask LayerMask_0;

	// Token: 0x04002AF3 RID: 10995
	[NonSerialized]
	public GClass736.GClass737 Gclass737_0;

	// Token: 0x04002AF4 RID: 10996
	[NonSerialized]
	public bool Bool_5 = true;

	// Token: 0x04002AF5 RID: 10997
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04002AF6 RID: 10998
	[NonSerialized]
	public Vector3 Vector3_2;
}
