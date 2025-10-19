using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020005F5 RID: 1525
[ExecuteInEditMode]
public class SimpleCharacterController : MonoBehaviour, ICharacterController
{
	// Token: 0x17000834 RID: 2100
	// (get) Token: 0x06003180 RID: 12672 RVA: 0x00197A83 File Offset: 0x00195C83
	// (set) Token: 0x06003181 RID: 12673 RVA: 0x00197A8B File Offset: 0x00195C8B
	public bool IsSpeedLimitWasEnabledAtTheFrame { get; set; }

	// Token: 0x17000835 RID: 2101
	// (get) Token: 0x06003182 RID: 12674 RVA: 0x00197A94 File Offset: 0x00195C94
	// (set) Token: 0x06003183 RID: 12675 RVA: 0x00197A9C File Offset: 0x00195C9C
	public bool IsMoveIgnored { get; set; }

	// Token: 0x17000836 RID: 2102
	// (get) Token: 0x06003184 RID: 12676 RVA: 0x00197AA5 File Offset: 0x00195CA5
	public bool SupportDepenetration
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003185 RID: 12677 RVA: 0x00197AA8 File Offset: 0x00195CA8
	public void SetSteerDirection(Vector3 steerDirection)
	{
	}

	// Token: 0x17000837 RID: 2103
	// (get) Token: 0x06003186 RID: 12678 RVA: 0x00197AAA File Offset: 0x00195CAA
	// (set) Token: 0x06003187 RID: 12679 RVA: 0x00197AB2 File Offset: 0x00195CB2
	public float SpeedLimit
	{
		get
		{
			return this._speedLimit;
		}
		set
		{
			this._speedLimit = value;
			this._sqrSpeedLimit = this._speedLimit * this._speedLimit;
		}
	}

	// Token: 0x1400009A RID: 154
	// (add) Token: 0x06003188 RID: 12680 RVA: 0x00336D68 File Offset: 0x00334F68
	// (remove) Token: 0x06003189 RID: 12681 RVA: 0x00336DA0 File Offset: 0x00334FA0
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

	// Token: 0x17000838 RID: 2104
	// (get) Token: 0x0600318A RID: 12682 RVA: 0x00197ACE File Offset: 0x00195CCE
	// (set) Token: 0x0600318B RID: 12683 RVA: 0x00197ADB File Offset: 0x00195CDB
	public bool isEnabled
	{
		get
		{
			return this._mainCollider.enabled;
		}
		set
		{
			this._mainCollider.enabled = value;
		}
	}

	// Token: 0x17000839 RID: 2105
	// (get) Token: 0x0600318C RID: 12684 RVA: 0x00197AE9 File Offset: 0x00195CE9
	// (set) Token: 0x0600318D RID: 12685 RVA: 0x00197AF6 File Offset: 0x00195CF6
	public Vector3 center
	{
		get
		{
			return this._mainCollider.center;
		}
		set
		{
			this._mainCollider.center = value;
		}
	}

	// Token: 0x1700083A RID: 2106
	// (get) Token: 0x0600318E RID: 12686 RVA: 0x00197B04 File Offset: 0x00195D04
	// (set) Token: 0x0600318F RID: 12687 RVA: 0x00197B0B File Offset: 0x00195D0B
	public CollisionFlags collisionFlags
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x1700083B RID: 2107
	// (get) Token: 0x06003190 RID: 12688 RVA: 0x00197B12 File Offset: 0x00195D12
	// (set) Token: 0x06003191 RID: 12689 RVA: 0x00197B19 File Offset: 0x00195D19
	public bool detectCollisions
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x1700083C RID: 2108
	// (get) Token: 0x06003192 RID: 12690 RVA: 0x00197B20 File Offset: 0x00195D20
	// (set) Token: 0x06003193 RID: 12691 RVA: 0x00197B2D File Offset: 0x00195D2D
	public float height
	{
		get
		{
			return this._mainCollider.height;
		}
		set
		{
			this._mainCollider.height = value;
			if (this.action_0 != null)
			{
				this.action_0(value);
			}
		}
	}

	// Token: 0x1700083D RID: 2109
	// (get) Token: 0x06003194 RID: 12692 RVA: 0x00197B4F File Offset: 0x00195D4F
	// (set) Token: 0x06003195 RID: 12693 RVA: 0x00197B57 File Offset: 0x00195D57
	public bool isGrounded
	{
		get
		{
			return this.bool_4;
		}
		set
		{
			this.bool_4 = value;
		}
	}

	// Token: 0x1700083E RID: 2110
	// (get) Token: 0x06003196 RID: 12694 RVA: 0x00197B60 File Offset: 0x00195D60
	// (set) Token: 0x06003197 RID: 12695 RVA: 0x00197B68 File Offset: 0x00195D68
	public float skinWidth
	{
		get
		{
			return this.float_1;
		}
		set
		{
			this.float_1 = value;
		}
	}

	// Token: 0x1700083F RID: 2111
	// (get) Token: 0x06003198 RID: 12696 RVA: 0x00197B71 File Offset: 0x00195D71
	// (set) Token: 0x06003199 RID: 12697 RVA: 0x00197B7E File Offset: 0x00195D7E
	public float radius
	{
		get
		{
			return this._mainCollider.radius;
		}
		set
		{
			this._mainCollider.radius = value;
		}
	}

	// Token: 0x17000840 RID: 2112
	// (get) Token: 0x0600319A RID: 12698 RVA: 0x00197B8C File Offset: 0x00195D8C
	// (set) Token: 0x0600319B RID: 12699 RVA: 0x00197B94 File Offset: 0x00195D94
	public float slopeLimit
	{
		get
		{
			return this.float_2;
		}
		set
		{
			this.float_2 = value;
			this._slopLimitDot = Mathf.Cos(this.float_2 * 0.017453292f);
		}
	}

	// Token: 0x17000841 RID: 2113
	// (get) Token: 0x0600319C RID: 12700 RVA: 0x00197BB4 File Offset: 0x00195DB4
	// (set) Token: 0x0600319D RID: 12701 RVA: 0x00197BBC File Offset: 0x00195DBC
	public float stepOffset
	{
		get
		{
			return this.float_3;
		}
		set
		{
			this.float_3 = value;
			this._stepOffsetInternal = this.float_3 + 0.17f;
		}
	}

	// Token: 0x17000842 RID: 2114
	// (get) Token: 0x0600319E RID: 12702 RVA: 0x00197BD7 File Offset: 0x00195DD7
	// (set) Token: 0x0600319F RID: 12703 RVA: 0x00197BDF File Offset: 0x00195DDF
	public Vector3 velocity
	{
		get
		{
			return this.vector3_2;
		}
		set
		{
			this.vector3_2 = value;
		}
	}

	// Token: 0x17000843 RID: 2115
	// (get) Token: 0x060031A0 RID: 12704 RVA: 0x00197BE8 File Offset: 0x00195DE8
	// (set) Token: 0x060031A1 RID: 12705 RVA: 0x00197BEF File Offset: 0x00195DEF
	public Rigidbody attachedRigidbody
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	// Token: 0x17000844 RID: 2116
	// (get) Token: 0x060031A2 RID: 12706 RVA: 0x00197BF6 File Offset: 0x00195DF6
	// (set) Token: 0x060031A3 RID: 12707 RVA: 0x00197C03 File Offset: 0x00195E03
	public Bounds bounds
	{
		get
		{
			return this._mainCollider.bounds;
		}
		set
		{
		}
	}

	// Token: 0x17000845 RID: 2117
	// (get) Token: 0x060031A4 RID: 12708 RVA: 0x00197C05 File Offset: 0x00195E05
	// (set) Token: 0x060031A5 RID: 12709 RVA: 0x00197C12 File Offset: 0x00195E12
	public float contactOffset
	{
		get
		{
			return this._mainCollider.contactOffset;
		}
		set
		{
			this._mainCollider.contactOffset = value;
		}
	}

	// Token: 0x17000846 RID: 2118
	// (get) Token: 0x060031A6 RID: 12710 RVA: 0x00197C20 File Offset: 0x00195E20
	// (set) Token: 0x060031A7 RID: 12711 RVA: 0x00197C28 File Offset: 0x00195E28
	public Vector3 surfaceNormalAccordingToCapsule
	{
		get
		{
			return this.vector3_3;
		}
		set
		{
			this.vector3_3 = value;
		}
	}

	// Token: 0x17000847 RID: 2119
	// (get) Token: 0x060031A8 RID: 12712 RVA: 0x00197C31 File Offset: 0x00195E31
	public bool Boolean_0
	{
		get
		{
			return this._isSeepingActive && this.func_0 != null;
		}
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x00197C46 File Offset: 0x00195E46
	public void Init(Transform movementTransform, Collider[] colliders, CapsuleCollider mainCollider, float fixedDeltaDistance, LayerMask collisionMask, float stepOffset, float slopeLimit)
	{
		this._movementTransform = movementTransform;
		this._mainCollider = mainCollider;
		this._fixedDeltaDistance = fixedDeltaDistance;
		this._collisionMask = collisionMask;
		this.stepOffset = stepOffset;
		this.slopeLimit = slopeLimit;
		this.method_0(colliders);
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x00197C7D File Offset: 0x00195E7D
	public void RegisterCanSeepThroughDelegate(Func<Collider, int> canSeepThroughDelegate)
	{
		this.func_0 = canSeepThroughDelegate;
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x00336DD8 File Offset: 0x00334FD8
	public void AddNoSpeedLimitCollisionColliders(IEnumerable<Collider> colliders)
	{
		foreach (Collider item in colliders)
		{
			this.hashSet_0.Add(item);
		}
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x00336E28 File Offset: 0x00335028
	public void RemoveNoSpeedLimitCollisionColliders(IEnumerable<Collider> colliders)
	{
		foreach (Collider item in colliders)
		{
			this.hashSet_0.Remove(item);
		}
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x00336E78 File Offset: 0x00335078
	public void method_0(Collider[] colliders)
	{
		this._colliders = colliders;
		this.gclass755_0 = new SimpleCharacterController.GClass755[this._colliders.Length];
		for (int i = 0; i < this._colliders.Length; i++)
		{
			this.gclass755_0[i] = new SimpleCharacterController.GClass755(64);
		}
	}

	// Token: 0x060031AE RID: 12718 RVA: 0x00336EC4 File Offset: 0x003350C4
	public CollisionFlags Move(Vector3 motion, float deltaTime)
	{
		if (this.IsMoveIgnored)
		{
			return CollisionFlags.None;
		}
		float magnitude = motion.magnitude;
		if (magnitude > 0f)
		{
			Vector3 position = this._movementTransform.position;
			this.vector3_1 = position;
			int num = (int)(magnitude / this._fixedDeltaDistance);
			float num2 = magnitude % this._fixedDeltaDistance;
			if (num > 0)
			{
				if (num >= this._maxCycleCountToHalt)
				{
					return CollisionFlags.None;
				}
				Vector3 motion2 = this._fixedDeltaDistance / magnitude * motion;
				for (int i = 0; i < num; i++)
				{
					this.method_4(motion2);
				}
			}
			Vector3 motion3 = num2 / magnitude * motion;
			this.method_4(motion3);
			if (this._resolveHuunityDepenetrationBug)
			{
				this.vector3_1 = this.method_18(this.vector3_1);
			}
			this.method_13(position, this.vector3_1, deltaTime);
			this.method_1(position, deltaTime);
			if (position != this.vector3_1)
			{
				this._movementTransform.position = this.vector3_1;
			}
			bool flag = Physics.Raycast(this.vector3_1 + Vector3.up * 0.05f, Vector3.down, 0.2f, this._collisionMask, QueryTriggerInteraction.Ignore);
			this.bool_5 = (this.isGrounded || flag);
		}
		return CollisionFlags.None;
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x00336FF4 File Offset: 0x003351F4
	public void method_1(Vector3 startPosition, float deltaTime)
	{
		this.IsSpeedLimitWasEnabledAtTheFrame = false;
		if (this._speedLimit >= 0f && !this.method_2())
		{
			Vector3 vector = this.vector3_2;
			if (vector.y < 0f)
			{
				vector.y = 0f;
			}
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude > this._sqrSpeedLimit)
			{
				Vector3 normalized = this.vector3_2.normalized;
				float d;
				if (this.vector3_2.y < 0f)
				{
					float num = Vector3.Dot(normalized, vector) / Mathf.Sqrt(sqrMagnitude);
					d = this._speedLimit / num;
				}
				else
				{
					d = this._speedLimit;
				}
				this.vector3_2 = normalized * d;
				this.vector3_1 = startPosition + this.vector3_2 * deltaTime;
			}
			this.IsSpeedLimitWasEnabledAtTheFrame = true;
			return;
		}
	}

	// Token: 0x060031B0 RID: 12720 RVA: 0x003370C4 File Offset: 0x003352C4
	public bool method_2()
	{
		for (int i = 0; i < this.gclass755_0.Length; i++)
		{
			SimpleCharacterController.GClass755 gclass = this.gclass755_0[i];
			for (int j = 0; j < gclass.count; j++)
			{
				Collider item = gclass.colliders[j];
				if (gclass.collisionInfos[j].IsOverlapped && this.hashSet_0.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060031B1 RID: 12721 RVA: 0x0033712C File Offset: 0x0033532C
	public bool method_3(LayerMask layerMask)
	{
		for (int i = 0; i < this.gclass755_0.Length; i++)
		{
			SimpleCharacterController.GClass755 gclass = this.gclass755_0[i];
			for (int j = 0; j < gclass.count; j++)
			{
				Collider collider = gclass.colliders[j];
				if (gclass.collisionInfos[j].IsOverlapped && (1 << collider.gameObject.layer & layerMask) != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060031B2 RID: 12722 RVA: 0x003371A0 File Offset: 0x003353A0
	public void method_4(Vector3 motion)
	{
		Vector3 vector = this.vector3_1 + motion;
		this.isGrounded = false;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < 1 + this._maxIterationsToResolveTightness; i++)
		{
			bool updateNeighbours = i == 0;
			this.method_5(vector, updateNeighbours, !flag, out vector, out flag);
			if (!flag)
			{
				break;
			}
			if (!flag2 && this.Boolean_0)
			{
				this.method_10();
				flag2 = true;
			}
		}
		bool flag3 = true;
		Vector3 a = vector - this.vector3_1;
		float magnitude = a.magnitude;
		if (magnitude > 0f)
		{
			if (magnitude >= this._maxDepenetrationDistance)
			{
				vector = this.vector3_1 + a * (this._maxDepenetrationDistanceResolve / magnitude);
				flag3 = false;
			}
			else if (flag)
			{
				float num = magnitude / this._feelingTightMaxMotion;
				if (num > 1f)
				{
					num = 1f;
				}
				num = 1f - num;
				if (num > 0f)
				{
					vector = this.vector3_1 + a * num;
				}
				else if (this.bool_0)
				{
					vector = this.vector3_0;
				}
				flag3 = false;
			}
		}
		if (flag3)
		{
			this.int_1++;
			if (this.int_1 >= this._finePositionsToRemember)
			{
				this.vector3_0 = vector;
				this.int_1 = 0;
				this.bool_0 = true;
			}
		}
		else
		{
			this.int_1 = 0;
		}
		this.vector3_1 = vector;
	}

	// Token: 0x060031B3 RID: 12723 RVA: 0x003372F8 File Offset: 0x003354F8
	public int method_5(Vector3 desiredPoint, bool updateNeighbours, bool doSnapToGround, out Vector3 resolvedPoint, out bool feelingTightMain)
	{
		int num = 0;
		feelingTightMain = false;
		resolvedPoint = desiredPoint;
		for (int i = 0; i < this._colliders.Length; i++)
		{
			Collider collider = this._colliders[i];
			Vector3 desiredPoint2 = resolvedPoint + (collider.transform.position - this._movementTransform.position);
			float snapGroundDenepentrationToUp = 0f;
			if (doSnapToGround && collider == this._mainCollider)
			{
				snapGroundDenepentrationToUp = this._snapGroundDenepentrationToUp;
			}
			SimpleCharacterController.GClass755 neighboursColliders = this.gclass755_0[i];
			Vector3 vector;
			bool flag;
			int num2 = this.method_6(collider, neighboursColliders, desiredPoint2, snapGroundDenepentrationToUp, updateNeighbours, out resolvedPoint, out vector, out flag);
			num += num2;
			if (collider == this._mainCollider)
			{
				this.vector3_3 = vector;
				if (flag)
				{
					feelingTightMain = true;
				}
			}
		}
		if (num > 0)
		{
			this.vector3_3 = this.vector3_3.normalized;
		}
		else
		{
			this.vector3_3 = Vector3.up;
		}
		return num;
	}

	// Token: 0x060031B4 RID: 12724 RVA: 0x003373E4 File Offset: 0x003355E4
	public int method_6(Collider collider, SimpleCharacterController.GClass755 neighboursColliders, Vector3 desiredPoint, float snapGroundDenepentrationToUp, bool updateNeighbours, out Vector3 resolvedPoint, out Vector3 surfaceNormal, out bool feelingTight)
	{
		int num = 0;
		Vector3 a = Vector3.zero;
		feelingTight = false;
		resolvedPoint = desiredPoint;
		if (updateNeighbours)
		{
			this.method_7(collider, neighboursColliders, desiredPoint);
			this.method_9(neighboursColliders);
		}
		surfaceNormal = Vector3.zero;
		for (int i = 0; i < neighboursColliders.count; i++)
		{
			Collider collider2 = neighboursColliders.colliders[i];
			if (!this.method_8(collider2))
			{
				Vector3 up;
				float num2;
				bool flag = Physics.ComputePenetration(collider, resolvedPoint, collider.transform.rotation, collider2, collider2.transform.position, collider2.transform.rotation, out up, out num2);
				neighboursColliders.collisionInfos[i] = new SimpleCharacterController.GClass755.GStruct36
				{
					IsOverlapped = flag
				};
				bool flag2 = neighboursColliders.seepColliders.Contains(collider2);
				if (flag)
				{
					if (!flag2)
					{
						float num3 = Vector3.Dot(up, Vector3.up);
						if (num3 >= this._groundDotThreshold)
						{
							if (up.y > surfaceNormal.y)
							{
								surfaceNormal = up;
							}
							if (collider2.gameObject.layer == LayerMaskClass.PlayerLayer)
							{
								num2 *= EFTHardSettings.Instance.HumanPyramidExtraDepenetration;
							}
							else if (snapGroundDenepentrationToUp > 0f && num3 >= snapGroundDenepentrationToUp)
							{
								up = Vector3.up;
								if (num3 > 0f)
								{
									num2 /= num3;
								}
							}
							this.isGrounded = true;
						}
						if (num > 0 && Vector3.Dot(a.normalized, up) < this._tightDotThreshold)
						{
							feelingTight = true;
						}
						num++;
						Vector3 b = num2 * up;
						a += up;
						if (!this.bool_1)
						{
							b.y = 0f;
						}
						resolvedPoint += b;
					}
				}
				else if (flag2)
				{
					neighboursColliders.seepColliders.Remove(collider2);
				}
			}
		}
		return num;
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x003375BC File Offset: 0x003357BC
	public void method_7(Collider collider, SimpleCharacterController.GClass755 neighboursColliders, Vector3 desiredPoint)
	{
		Vector3 position = desiredPoint + (collider.bounds.center - collider.transform.position);
		float radius = Mathf.Max(Mathf.Max(collider.bounds.extents.x, collider.bounds.extents.y), collider.bounds.extents.z) + this._castHalo;
		neighboursColliders.count = Physics.OverlapSphereNonAlloc(position, radius, neighboursColliders.colliders, this._collisionMask, QueryTriggerInteraction.Ignore);
	}

	// Token: 0x060031B6 RID: 12726 RVA: 0x00337658 File Offset: 0x00335858
	public bool method_8(Collider collider)
	{
		for (int i = 0; i < this._colliders.Length; i++)
		{
			Collider collider2 = this._colliders[i];
			if (collider2 == collider || EFTPhysicsClass.GetIgnoreCollision(collider2, collider))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x00337698 File Offset: 0x00335898
	public void method_9(SimpleCharacterController.GClass755 neighboursColliders)
	{
		int i = neighboursColliders.seepColliders.Count - 1;
		IL_5B:
		while (i >= 0)
		{
			Collider x = neighboursColliders.seepColliders[i];
			bool flag = false;
			for (int j = 0; j < neighboursColliders.count; j++)
			{
				Collider y = neighboursColliders.colliders[j];
				if (x == y)
				{
					flag = true;
					IL_48:
					if (!flag)
					{
						neighboursColliders.seepColliders.RemoveAt(i);
					}
					i--;
					goto IL_5B;
				}
			}
			goto IL_48;
		}
	}

	// Token: 0x060031B8 RID: 12728 RVA: 0x00337704 File Offset: 0x00335904
	public void method_10()
	{
		for (int i = 0; i < this.gclass755_0.Length; i++)
		{
			SimpleCharacterController.GClass755 collidersArray = this.gclass755_0[i];
			this.method_11(collidersArray);
		}
	}

	// Token: 0x060031B9 RID: 12729 RVA: 0x00337734 File Offset: 0x00335934
	public void method_11(SimpleCharacterController.GClass755 collidersArray)
	{
		int num = int.MaxValue;
		bool flag = false;
		for (int i = 0; i < collidersArray.count; i++)
		{
			Collider collider = collidersArray.colliders[i];
			if (!this.method_8(collider))
			{
				int num2 = this.method_12(collider);
				if (num2 >= 0 && num2 <= num)
				{
					if (!collidersArray.seepColliders.Contains(collider))
					{
						collidersArray.seepColliders.Add(collider);
					}
					if (num2 < num)
					{
						flag = true;
					}
					num = num2;
				}
			}
		}
		if (flag)
		{
			for (int j = collidersArray.seepColliders.Count - 1; j >= 0; j--)
			{
				Collider collider2 = collidersArray.seepColliders[j];
				if (this.method_12(collider2) > num)
				{
					collidersArray.seepColliders.RemoveAt(j);
				}
			}
		}
	}

	// Token: 0x060031BA RID: 12730 RVA: 0x00197C86 File Offset: 0x00195E86
	public int method_12(Collider collider)
	{
		return this.func_0(collider);
	}

	// Token: 0x060031BB RID: 12731 RVA: 0x00197C94 File Offset: 0x00195E94
	public void method_13(Vector3 currentPoint, Vector3 destinationPoint, float deltaTime)
	{
		this.vector3_2 = (destinationPoint - currentPoint) / deltaTime;
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x003377EC File Offset: 0x003359EC
	public Vector3 method_14(Vector3 startPoint, Vector3 motion, Vector3 desiredPoint)
	{
		Vector3 vector = desiredPoint;
		Vector3 vector2 = new Vector3(motion.x, 0f, motion.z);
		Vector3 normalized = vector2.normalized;
		float magnitude = vector2.magnitude;
		RaycastHit raycastHit;
		if (magnitude > 0f && this.method_15(startPoint, normalized, magnitude, out raycastHit))
		{
			float num = 1f - Vector3.Dot(-normalized, raycastHit.normal);
			if (this._slopLimitDot <= num && num <= 1f)
			{
				float num2 = raycastHit.point.y - vector.y;
				if (num2 > 0f && this.method_17(raycastHit.point))
				{
					vector.y += num2 * this._stepUpDumpPercent;
				}
			}
		}
		return vector;
	}

	// Token: 0x060031BD RID: 12733 RVA: 0x003378A8 File Offset: 0x00335AA8
	public bool method_15(Vector3 startPoint, Vector3 forwardDirection, float forwardDistance, out RaycastHit bestHit)
	{
		float num = this.radius / 2f;
		bool flag = false;
		if (!this.bool_5)
		{
			flag = true;
		}
		else if (Physics.Raycast(new Ray(startPoint + Vector3.up * (this.height * this._canStandUpObstacleHeight), forwardDirection), this.radius * 1.1f, this._collisionMask, QueryTriggerInteraction.Ignore))
		{
			flag = true;
		}
		bool result;
		if (flag)
		{
			Vector3 vector = startPoint + forwardDirection * (forwardDistance + this._canStepUpExpanse + this.radius) + Vector3.up * this._stepOffsetInternal;
			Ray ray = new Ray(vector, Vector3.down);
			if ((result = this.method_16(ray, this.raycastHit_0, this._stepOffsetInternal, this._collisionMask, out bestHit)) && !this.bool_5)
			{
				float num2 = this.radius * 0.5f;
				Ray ray2 = new Ray(vector + Vector3.up * num2, forwardDirection.normalized * num2);
				RaycastHit[] results = new RaycastHit[5];
				RaycastHit raycastHit;
				result = !this.method_16(ray2, results, num2, this._collisionMask, out raycastHit);
			}
		}
		else
		{
			Vector3 vector2 = startPoint + forwardDirection * forwardDistance + Vector3.up * (num + this._canStandUpRising + this._stepOffsetInternal);
			result = Physics.CapsuleCast(vector2, vector2, num, Vector3.down, out bestHit, this._stepOffsetInternal, this._collisionMask, QueryTriggerInteraction.Ignore);
		}
		return result;
	}

	// Token: 0x060031BE RID: 12734 RVA: 0x00337A38 File Offset: 0x00335C38
	public bool method_16(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, out RaycastHit bestHit)
	{
		int num = Physics.RaycastNonAlloc(ray, results, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
		float num2 = float.MaxValue;
		bestHit = default(RaycastHit);
		bool result = false;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = results[i];
			if (!this.method_8(raycastHit.collider) && raycastHit.distance < num2)
			{
				num2 = raycastHit.distance;
				bestHit = raycastHit;
				result = true;
			}
		}
		return result;
	}

	// Token: 0x060031BF RID: 12735 RVA: 0x00337AA4 File Offset: 0x00335CA4
	public bool method_17(Vector3 point)
	{
		int count = Physics.RaycastNonAlloc(new Ray(point + Vector3.up * this._canStandUpRising, Vector3.up), this.raycastHit_0, this.height, this._collisionMask, QueryTriggerInteraction.Ignore);
		return !this.method_19(count, this.raycastHit_0);
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x00337B00 File Offset: 0x00335D00
	public Vector3 method_18(Vector3 point)
	{
		Vector3 result = point;
		float radius = this.radius;
		Vector3 center = this._mainCollider.bounds.center;
		center.y = center.y - this.height / 2f + this.radius;
		Ray ray = new Ray(center, Vector3.down);
		RaycastHit raycastHit;
		bool flag = this.method_16(ray, this.raycastHit_0, radius + this._depenetrationBugRayAddition, this._collisionMask, out raycastHit);
		UnityEngine.Debug.DrawRay(center, Vector3.down * (radius + this._depenetrationBugRayAddition), Color.blue);
		if (flag)
		{
			result = raycastHit.point;
		}
		return result;
	}

	// Token: 0x060031C1 RID: 12737 RVA: 0x00337BA4 File Offset: 0x00335DA4
	public bool method_19(int count, RaycastHit[] colliders)
	{
		bool result = false;
		for (int i = 0; i < count; i++)
		{
			RaycastHit raycastHit = colliders[i];
			if (!this.method_8(raycastHit.collider))
			{
				result = true;
				return result;
			}
		}
		return result;
	}

	// Token: 0x060031C2 RID: 12738 RVA: 0x00337BDC File Offset: 0x00335DDC
	public bool method_20(int count, Collider[] colliders)
	{
		bool result = false;
		for (int i = 0; i < count; i++)
		{
			Collider collider = colliders[i];
			if (!this.method_8(collider))
			{
				result = true;
				return result;
			}
		}
		return result;
	}

	// Token: 0x060031C3 RID: 12739 RVA: 0x00197CA9 File Offset: 0x00195EA9
	public void SetEnableVerticalDepenetration(bool enable)
	{
		this.bool_1 = enable;
	}

	// Token: 0x060031C4 RID: 12740 RVA: 0x00197CB2 File Offset: 0x00195EB2
	public bool SimpleMove(Vector3 motion)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x00197CB9 File Offset: 0x00195EB9
	public void CopyFields(ICharacterController characterController)
	{
		GClass779.CopyFields(this, characterController);
	}

	// Token: 0x060031C6 RID: 12742 RVA: 0x00197CC2 File Offset: 0x00195EC2
	public void CopyFields(CharacterStruct footprint)
	{
		GClass779.CopyFields(this, footprint);
	}

	// Token: 0x060031C7 RID: 12743 RVA: 0x00197CCB File Offset: 0x00195ECB
	public CharacterStruct GetFootprint()
	{
		return GClass779.GetFootprint(this);
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x00197CD3 File Offset: 0x00195ED3
	public Collider GetCollider()
	{
		return this._mainCollider;
	}

	// Token: 0x17000848 RID: 2120
	// (get) Token: 0x060031C9 RID: 12745 RVA: 0x00197CDB File Offset: 0x00195EDB
	public bool ShouldStickToGround
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060031CA RID: 12746 RVA: 0x00197CDE File Offset: 0x00195EDE
	[Conditional("UNITY_EDITOR")]
	public void method_21(string message, params object[] args)
	{
	}

	// Token: 0x060031CB RID: 12747 RVA: 0x00197CE0 File Offset: 0x00195EE0
	[Conditional("UNITY_EDITOR")]
	public void method_22<T>(string name, T msg)
	{
	}

	// Token: 0x060031CC RID: 12748 RVA: 0x00197CE2 File Offset: 0x00195EE2
	public void SeTightDotThreshold(float degrees)
	{
		this._tightDotThreshold = Mathf.Cos(degrees * 0.017453292f);
	}

	// Token: 0x060031CD RID: 12749 RVA: 0x00197CF6 File Offset: 0x00195EF6
	public void SetSnapGroundDenepentrationToUpInDegrees(float degrees)
	{
		this._snapGroundDenepentrationToUp = Mathf.Cos(degrees * 0.017453292f);
	}

	// Token: 0x060031CE RID: 12750 RVA: 0x00197D0A File Offset: 0x00195F0A
	public void SeGroundDotThreshold(float degrees)
	{
		this._groundDotThreshold = Mathf.Cos(degrees * 0.017453292f);
	}

	// Token: 0x060031CF RID: 12751 RVA: 0x00197D1E File Offset: 0x00195F1E
	public void SeSlotLimitDot(float degrees)
	{
		this.slopeLimit = degrees;
	}

	// Token: 0x060031D0 RID: 12752 RVA: 0x00337C0C File Offset: 0x00335E0C
	public void OnDrawGizmos()
	{
		Color green = Color.green;
		for (int i = 0; i < this._colliders.Length; i++)
		{
			Collider collider = this._colliders[i];
			Matrix4x4 rhs = Matrix4x4.TRS(collider.transform.position, collider.transform.rotation, collider.transform.lossyScale);
			Matrix4x4 matrix = Gizmos.matrix;
			Gizmos.matrix *= rhs;
			CapsuleCollider capsuleCollider = collider as CapsuleCollider;
			SphereCollider sphereCollider = collider as SphereCollider;
			if (capsuleCollider != null)
			{
				Vector3 b = new Vector3(0f, capsuleCollider.height / 2f, 0f);
				GClass810.DrawCapsule(capsuleCollider.center - b, capsuleCollider.center + b, green, capsuleCollider.radius);
			}
			else if (sphereCollider != null)
			{
				Gizmos.color = green;
				Gizmos.DrawWireSphere(sphereCollider.center, sphereCollider.radius);
			}
			else
			{
				Gizmos.color = green;
				Gizmos.DrawWireCube(collider.transform.InverseTransformPoint(collider.bounds.center), collider.bounds.size);
			}
			Gizmos.matrix = matrix;
		}
	}

	// Token: 0x04002723 RID: 10019
	[SerializeField]
	private Transform _movementTransform;

	// Token: 0x04002724 RID: 10020
	[SerializeField]
	private CapsuleCollider _mainCollider;

	// Token: 0x04002725 RID: 10021
	[SerializeField]
	private Collider[] _colliders;

	// Token: 0x04002726 RID: 10022
	[SerializeField]
	private LayerMask _collisionMask;

	// Token: 0x04002727 RID: 10023
	private const int int_0 = 64;

	// Token: 0x04002728 RID: 10024
	[Header("Settings")]
	[SerializeField]
	private float _castHalo = 0.05f;

	// Token: 0x04002729 RID: 10025
	[SerializeField]
	private float _groundDotThreshold = 0.0871558f;

	// Token: 0x0400272A RID: 10026
	[SerializeField]
	private float _maxDepenetrationDistance = 0.2f;

	// Token: 0x0400272B RID: 10027
	[SerializeField]
	private float _maxDepenetrationDistanceResolve = 0.05f;

	// Token: 0x0400272C RID: 10028
	[SerializeField]
	private float _snapGroundDenepentrationToUp = 0.64f;

	// Token: 0x0400272D RID: 10029
	[SerializeField]
	private float _fixedDeltaDistance;

	// Token: 0x0400272E RID: 10030
	[Header("Speed Limit")]
	[SerializeField]
	private float _speedLimit = -1f;

	// Token: 0x0400272F RID: 10031
	[SerializeField]
	private float _sqrSpeedLimit = -1f;

	// Token: 0x04002730 RID: 10032
	[Header("Resolve Tightness")]
	[SerializeField]
	private float _tightDotThreshold = -0.6f;

	// Token: 0x04002731 RID: 10033
	[SerializeField]
	private int _maxIterationsToResolveTightness = 3;

	// Token: 0x04002732 RID: 10034
	[SerializeField]
	private float _feelingTightMaxMotion = 0.2f;

	// Token: 0x04002733 RID: 10035
	[SerializeField]
	private int _finePositionsToRemember = 8;

	// Token: 0x04002734 RID: 10036
	[SerializeField]
	private bool _isSeepingActive = true;

	// Token: 0x04002735 RID: 10037
	[Header("Stepping")]
	[SerializeField]
	private float _canStandUpRising = 0.005f;

	// Token: 0x04002736 RID: 10038
	[SerializeField]
	private float _canStepUpExpanse = 0.005f;

	// Token: 0x04002737 RID: 10039
	[SerializeField]
	private float _stepUpDumpPercent = 0.5f;

	// Token: 0x04002738 RID: 10040
	[SerializeField]
	private float _canStandUpObstacleHeight = 0.15f;

	// Token: 0x04002739 RID: 10041
	private const float float_0 = 0.17f;

	// Token: 0x0400273A RID: 10042
	[Header("Huunity Depenetration Bug")]
	[SerializeField]
	private bool _resolveHuunityDepenetrationBug = true;

	// Token: 0x0400273B RID: 10043
	[SerializeField]
	private float _depenetrationBugRayAddition = -0.001f;

	// Token: 0x0400273C RID: 10044
	[Header("Alerts")]
	[SerializeField]
	private int _maxCycleCountToHalt = 1000;

	// Token: 0x0400273D RID: 10045
	private Vector3 vector3_0;

	// Token: 0x0400273E RID: 10046
	private int int_1;

	// Token: 0x0400273F RID: 10047
	private bool bool_0;

	// Token: 0x04002740 RID: 10048
	private bool bool_1 = true;

	// Token: 0x04002741 RID: 10049
	private HashSet<Collider> hashSet_0 = new HashSet<Collider>();

	// Token: 0x04002742 RID: 10050
	[CompilerGenerated]
	private bool bool_2;

	// Token: 0x04002743 RID: 10051
	[CompilerGenerated]
	private bool bool_3;

	// Token: 0x04002744 RID: 10052
	private SimpleCharacterController.GClass755[] gclass755_0;

	// Token: 0x04002745 RID: 10053
	private RaycastHit[] raycastHit_0 = new RaycastHit[64];

	// Token: 0x04002746 RID: 10054
	private Vector3 vector3_1;

	// Token: 0x04002747 RID: 10055
	[CompilerGenerated]
	private Action<float> action_0;

	// Token: 0x04002748 RID: 10056
	private bool bool_4;

	// Token: 0x04002749 RID: 10057
	private bool bool_5;

	// Token: 0x0400274A RID: 10058
	private float float_1;

	// Token: 0x0400274B RID: 10059
	private float float_2;

	// Token: 0x0400274C RID: 10060
	[Header("Other")]
	[SerializeField]
	private float _slopLimitDot;

	// Token: 0x0400274D RID: 10061
	private float float_3;

	// Token: 0x0400274E RID: 10062
	[SerializeField]
	private float _stepOffsetInternal;

	// Token: 0x0400274F RID: 10063
	private Vector3 vector3_2;

	// Token: 0x04002750 RID: 10064
	private Vector3 vector3_3;

	// Token: 0x04002751 RID: 10065
	private Func<Collider, int> func_0;

	// Token: 0x020023C3 RID: 9155
	public class GClass755
	{
		// Token: 0x0601122D RID: 70189 RVA: 0x002322E4 File Offset: 0x002304E4
		public GClass755(int capacity)
		{
			this.colliders = new Collider[capacity];
			this.collisionInfos = new SimpleCharacterController.GClass755.GStruct36[capacity];
		}

		// Token: 0x0400D554 RID: 54612
		public Collider[] colliders;

		// Token: 0x0400D555 RID: 54613
		public SimpleCharacterController.GClass755.GStruct36[] collisionInfos;

		// Token: 0x0400D556 RID: 54614
		public int count;

		// Token: 0x0400D557 RID: 54615
		public List<Collider> seepColliders = new List<Collider>(2);

		// Token: 0x0200393A RID: 14650
		public struct GStruct36
		{
			// Token: 0x040126A2 RID: 75426
			public bool IsOverlapped;
		}
	}
}
