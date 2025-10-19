using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200064C RID: 1612
public class GClass785 : ICharacterController
{
	// Token: 0x170008FC RID: 2300
	// (get) Token: 0x06003667 RID: 13927 RVA: 0x0019AF14 File Offset: 0x00199114
	public bool SupportDepenetration
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003668 RID: 13928 RVA: 0x0019AF17 File Offset: 0x00199117
	public void SetSteerDirection(Vector3 steerDirection)
	{
	}

	// Token: 0x170008FD RID: 2301
	// (get) Token: 0x06003669 RID: 13929 RVA: 0x0019AF19 File Offset: 0x00199119
	// (set) Token: 0x0600366A RID: 13930 RVA: 0x0019AF21 File Offset: 0x00199121
	public float SpeedLimit { get; set; }

	// Token: 0x170008FE RID: 2302
	// (get) Token: 0x0600366B RID: 13931 RVA: 0x0019AF2A File Offset: 0x0019912A
	// (set) Token: 0x0600366C RID: 13932 RVA: 0x0019AF32 File Offset: 0x00199132
	public bool IsSpeedLimitWasEnabledAtTheFrame { get; set; }

	// Token: 0x170008FF RID: 2303
	// (get) Token: 0x0600366D RID: 13933 RVA: 0x0019AF3B File Offset: 0x0019913B
	// (set) Token: 0x0600366E RID: 13934 RVA: 0x0019AF43 File Offset: 0x00199143
	public bool IsMoveIgnored { get; set; }

	// Token: 0x140000B0 RID: 176
	// (add) Token: 0x0600366F RID: 13935 RVA: 0x0034510C File Offset: 0x0034330C
	// (remove) Token: 0x06003670 RID: 13936 RVA: 0x00345144 File Offset: 0x00343344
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

	// Token: 0x06003671 RID: 13937 RVA: 0x0019AF4C File Offset: 0x0019914C
	public GClass785(CharacterController cc)
	{
		this.CharacterController_0 = cc;
	}

	// Token: 0x17000900 RID: 2304
	// (get) Token: 0x06003672 RID: 13938 RVA: 0x0019AF5B File Offset: 0x0019915B
	// (set) Token: 0x06003673 RID: 13939 RVA: 0x0019AF68 File Offset: 0x00199168
	public bool isEnabled
	{
		get
		{
			return this.CharacterController_0.enabled;
		}
		set
		{
			this.CharacterController_0.enabled = value;
		}
	}

	// Token: 0x17000901 RID: 2305
	// (get) Token: 0x06003674 RID: 13940 RVA: 0x0019AF76 File Offset: 0x00199176
	// (set) Token: 0x06003675 RID: 13941 RVA: 0x0019AF83 File Offset: 0x00199183
	public Vector3 center
	{
		get
		{
			return this.CharacterController_0.center;
		}
		set
		{
			this.CharacterController_0.center = value;
		}
	}

	// Token: 0x17000902 RID: 2306
	// (get) Token: 0x06003676 RID: 13942 RVA: 0x0019AF91 File Offset: 0x00199191
	public CollisionFlags collisionFlags
	{
		get
		{
			return this.CharacterController_0.collisionFlags;
		}
	}

	// Token: 0x17000903 RID: 2307
	// (get) Token: 0x06003677 RID: 13943 RVA: 0x0019AF9E File Offset: 0x0019919E
	// (set) Token: 0x06003678 RID: 13944 RVA: 0x0019AFAB File Offset: 0x001991AB
	public bool detectCollisions
	{
		get
		{
			return this.CharacterController_0.detectCollisions;
		}
		set
		{
			this.CharacterController_0.detectCollisions = value;
		}
	}

	// Token: 0x17000904 RID: 2308
	// (get) Token: 0x06003679 RID: 13945 RVA: 0x0019AFB9 File Offset: 0x001991B9
	// (set) Token: 0x0600367A RID: 13946 RVA: 0x0019AFC6 File Offset: 0x001991C6
	public float height
	{
		get
		{
			return this.CharacterController_0.height;
		}
		set
		{
			this.CharacterController_0.height = value;
			if (this.action_0 != null)
			{
				this.action_0(value);
			}
		}
	}

	// Token: 0x17000905 RID: 2309
	// (get) Token: 0x0600367B RID: 13947 RVA: 0x0019AFE8 File Offset: 0x001991E8
	public bool isGrounded
	{
		get
		{
			return this.CharacterController_0.isGrounded;
		}
	}

	// Token: 0x17000906 RID: 2310
	// (get) Token: 0x0600367C RID: 13948 RVA: 0x0019AFF5 File Offset: 0x001991F5
	// (set) Token: 0x0600367D RID: 13949 RVA: 0x0019B002 File Offset: 0x00199202
	public float skinWidth
	{
		get
		{
			return this.CharacterController_0.skinWidth;
		}
		set
		{
			this.CharacterController_0.skinWidth = value;
		}
	}

	// Token: 0x17000907 RID: 2311
	// (get) Token: 0x0600367E RID: 13950 RVA: 0x0019B010 File Offset: 0x00199210
	// (set) Token: 0x0600367F RID: 13951 RVA: 0x0019B01D File Offset: 0x0019921D
	public float radius
	{
		get
		{
			return this.CharacterController_0.radius;
		}
		set
		{
			this.CharacterController_0.radius = value;
		}
	}

	// Token: 0x17000908 RID: 2312
	// (get) Token: 0x06003680 RID: 13952 RVA: 0x0019B02B File Offset: 0x0019922B
	// (set) Token: 0x06003681 RID: 13953 RVA: 0x0019B038 File Offset: 0x00199238
	public float slopeLimit
	{
		get
		{
			return this.CharacterController_0.slopeLimit;
		}
		set
		{
			this.CharacterController_0.slopeLimit = value;
		}
	}

	// Token: 0x17000909 RID: 2313
	// (get) Token: 0x06003682 RID: 13954 RVA: 0x0019B046 File Offset: 0x00199246
	// (set) Token: 0x06003683 RID: 13955 RVA: 0x0019B053 File Offset: 0x00199253
	public float stepOffset
	{
		get
		{
			return this.CharacterController_0.stepOffset;
		}
		set
		{
			this.CharacterController_0.stepOffset = value;
		}
	}

	// Token: 0x1700090A RID: 2314
	// (get) Token: 0x06003684 RID: 13956 RVA: 0x0019B061 File Offset: 0x00199261
	public Vector3 velocity
	{
		get
		{
			return this.CharacterController_0.velocity;
		}
	}

	// Token: 0x1700090B RID: 2315
	// (get) Token: 0x06003685 RID: 13957 RVA: 0x0019B06E File Offset: 0x0019926E
	public Rigidbody attachedRigidbody
	{
		get
		{
			return this.CharacterController_0.attachedRigidbody;
		}
	}

	// Token: 0x1700090C RID: 2316
	// (get) Token: 0x06003686 RID: 13958 RVA: 0x0019B07B File Offset: 0x0019927B
	public Bounds bounds
	{
		get
		{
			return this.CharacterController_0.bounds;
		}
	}

	// Token: 0x1700090D RID: 2317
	// (get) Token: 0x06003687 RID: 13959 RVA: 0x0019B088 File Offset: 0x00199288
	// (set) Token: 0x06003688 RID: 13960 RVA: 0x0019B095 File Offset: 0x00199295
	public float contactOffset
	{
		get
		{
			return this.CharacterController_0.stepOffset;
		}
		set
		{
			this.CharacterController_0.stepOffset = value;
		}
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x0019B0A3 File Offset: 0x001992A3
	public CollisionFlags Move(Vector3 motion, float deltaTime)
	{
		return this.CharacterController_0.Move(motion);
	}

	// Token: 0x0600368A RID: 13962 RVA: 0x0019B0B1 File Offset: 0x001992B1
	public bool SimpleMove(Vector3 motion)
	{
		return this.CharacterController_0.SimpleMove(motion);
	}

	// Token: 0x0600368B RID: 13963 RVA: 0x0019B0BF File Offset: 0x001992BF
	public void CopyFields(ICharacterController characterController)
	{
		GClass779.CopyFields(this, characterController);
	}

	// Token: 0x0600368C RID: 13964 RVA: 0x0019B0C8 File Offset: 0x001992C8
	public void CopyFields(CharacterStruct footprint)
	{
		GClass779.CopyFields(this, footprint);
	}

	// Token: 0x0600368D RID: 13965 RVA: 0x0019B0D1 File Offset: 0x001992D1
	public CharacterStruct GetFootprint()
	{
		return GClass779.GetFootprint(this);
	}

	// Token: 0x0600368E RID: 13966 RVA: 0x0019B0D9 File Offset: 0x001992D9
	public Collider GetCollider()
	{
		return this.CharacterController_0;
	}

	// Token: 0x0600368F RID: 13967 RVA: 0x0019B0E1 File Offset: 0x001992E1
	public void SetEnableVerticalDepenetration(bool enable)
	{
	}

	// Token: 0x1700090E RID: 2318
	// (get) Token: 0x06003690 RID: 13968 RVA: 0x0019B0E3 File Offset: 0x001992E3
	public bool ShouldStickToGround
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04002AFE RID: 11006
	[NonSerialized]
	public CharacterController CharacterController_0;

	// Token: 0x04002AFF RID: 11007
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002B00 RID: 11008
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002B01 RID: 11009
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002B02 RID: 11010
	[CompilerGenerated]
	private Action<float> action_0;
}
