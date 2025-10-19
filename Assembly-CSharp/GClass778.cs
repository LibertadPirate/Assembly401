using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x0200063A RID: 1594
public class GClass778 : ICharacterController
{
	// Token: 0x170008B2 RID: 2226
	// (get) Token: 0x060035B4 RID: 13748 RVA: 0x0019A9AE File Offset: 0x00198BAE
	public bool SupportDepenetration
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060035B5 RID: 13749 RVA: 0x0019A9B1 File Offset: 0x00198BB1
	public void SetSteerDirection(Vector3 steerDirection)
	{
	}

	// Token: 0x170008B3 RID: 2227
	// (get) Token: 0x060035B6 RID: 13750 RVA: 0x0019A9B3 File Offset: 0x00198BB3
	// (set) Token: 0x060035B7 RID: 13751 RVA: 0x0019A9BB File Offset: 0x00198BBB
	public float SpeedLimit { get; set; }

	// Token: 0x170008B4 RID: 2228
	// (get) Token: 0x060035B8 RID: 13752 RVA: 0x0019A9C4 File Offset: 0x00198BC4
	// (set) Token: 0x060035B9 RID: 13753 RVA: 0x0019A9CC File Offset: 0x00198BCC
	public bool IsSpeedLimitWasEnabledAtTheFrame { get; set; }

	// Token: 0x170008B5 RID: 2229
	// (get) Token: 0x060035BA RID: 13754 RVA: 0x0019A9D5 File Offset: 0x00198BD5
	// (set) Token: 0x060035BB RID: 13755 RVA: 0x0019A9DD File Offset: 0x00198BDD
	public bool IsMoveIgnored { get; set; }

	// Token: 0x140000AD RID: 173
	// (add) Token: 0x060035BC RID: 13756 RVA: 0x003447D0 File Offset: 0x003429D0
	// (remove) Token: 0x060035BD RID: 13757 RVA: 0x00344808 File Offset: 0x00342A08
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

	// Token: 0x060035BE RID: 13758 RVA: 0x0019A9E6 File Offset: 0x00198BE6
	public GClass778(CharacterController cc)
	{
		this.CharacterController_0 = cc;
	}

	// Token: 0x170008B6 RID: 2230
	// (get) Token: 0x060035BF RID: 13759 RVA: 0x0019A9F5 File Offset: 0x00198BF5
	// (set) Token: 0x060035C0 RID: 13760 RVA: 0x0019AA02 File Offset: 0x00198C02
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

	// Token: 0x170008B7 RID: 2231
	// (get) Token: 0x060035C1 RID: 13761 RVA: 0x0019AA10 File Offset: 0x00198C10
	// (set) Token: 0x060035C2 RID: 13762 RVA: 0x0019AA1D File Offset: 0x00198C1D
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

	// Token: 0x170008B8 RID: 2232
	// (get) Token: 0x060035C3 RID: 13763 RVA: 0x0019AA2B File Offset: 0x00198C2B
	public CollisionFlags collisionFlags
	{
		get
		{
			return this.CharacterController_0.collisionFlags;
		}
	}

	// Token: 0x170008B9 RID: 2233
	// (get) Token: 0x060035C4 RID: 13764 RVA: 0x0019AA38 File Offset: 0x00198C38
	// (set) Token: 0x060035C5 RID: 13765 RVA: 0x0019AA45 File Offset: 0x00198C45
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

	// Token: 0x170008BA RID: 2234
	// (get) Token: 0x060035C6 RID: 13766 RVA: 0x0019AA53 File Offset: 0x00198C53
	// (set) Token: 0x060035C7 RID: 13767 RVA: 0x0019AA60 File Offset: 0x00198C60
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

	// Token: 0x170008BB RID: 2235
	// (get) Token: 0x060035C8 RID: 13768 RVA: 0x0019AA82 File Offset: 0x00198C82
	public bool isGrounded
	{
		get
		{
			return this.CharacterController_0.isGrounded;
		}
	}

	// Token: 0x170008BC RID: 2236
	// (get) Token: 0x060035C9 RID: 13769 RVA: 0x0019AA8F File Offset: 0x00198C8F
	// (set) Token: 0x060035CA RID: 13770 RVA: 0x0019AA9C File Offset: 0x00198C9C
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

	// Token: 0x170008BD RID: 2237
	// (get) Token: 0x060035CB RID: 13771 RVA: 0x0019AAAA File Offset: 0x00198CAA
	// (set) Token: 0x060035CC RID: 13772 RVA: 0x0019AAB7 File Offset: 0x00198CB7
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

	// Token: 0x170008BE RID: 2238
	// (get) Token: 0x060035CD RID: 13773 RVA: 0x0019AAC5 File Offset: 0x00198CC5
	// (set) Token: 0x060035CE RID: 13774 RVA: 0x0019AAD2 File Offset: 0x00198CD2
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

	// Token: 0x170008BF RID: 2239
	// (get) Token: 0x060035CF RID: 13775 RVA: 0x0019AAE0 File Offset: 0x00198CE0
	// (set) Token: 0x060035D0 RID: 13776 RVA: 0x0019AAED File Offset: 0x00198CED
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

	// Token: 0x170008C0 RID: 2240
	// (get) Token: 0x060035D1 RID: 13777 RVA: 0x0019AAFB File Offset: 0x00198CFB
	public Vector3 velocity
	{
		get
		{
			return this.CharacterController_0.velocity;
		}
	}

	// Token: 0x170008C1 RID: 2241
	// (get) Token: 0x060035D2 RID: 13778 RVA: 0x0019AB08 File Offset: 0x00198D08
	public Rigidbody attachedRigidbody
	{
		get
		{
			return this.CharacterController_0.attachedRigidbody;
		}
	}

	// Token: 0x170008C2 RID: 2242
	// (get) Token: 0x060035D3 RID: 13779 RVA: 0x0019AB15 File Offset: 0x00198D15
	public Bounds bounds
	{
		get
		{
			return this.CharacterController_0.bounds;
		}
	}

	// Token: 0x170008C3 RID: 2243
	// (get) Token: 0x060035D4 RID: 13780 RVA: 0x0019AB22 File Offset: 0x00198D22
	// (set) Token: 0x060035D5 RID: 13781 RVA: 0x0019AB2F File Offset: 0x00198D2F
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

	// Token: 0x060035D6 RID: 13782 RVA: 0x0019AB3D File Offset: 0x00198D3D
	public CollisionFlags Move(Vector3 motion, float deltaTime)
	{
		return this.CharacterController_0.Move(motion);
	}

	// Token: 0x060035D7 RID: 13783 RVA: 0x0019AB4B File Offset: 0x00198D4B
	public bool SimpleMove(Vector3 motion)
	{
		return this.CharacterController_0.SimpleMove(motion);
	}

	// Token: 0x060035D8 RID: 13784 RVA: 0x0019AB59 File Offset: 0x00198D59
	public void CopyFields(ICharacterController characterController)
	{
		GClass779.CopyFields(this, characterController);
	}

	// Token: 0x060035D9 RID: 13785 RVA: 0x0019AB62 File Offset: 0x00198D62
	public void CopyFields(CharacterStruct footprint)
	{
		GClass779.CopyFields(this, footprint);
	}

	// Token: 0x060035DA RID: 13786 RVA: 0x0019AB6B File Offset: 0x00198D6B
	public CharacterStruct GetFootprint()
	{
		return GClass779.GetFootprint(this);
	}

	// Token: 0x060035DB RID: 13787 RVA: 0x0019AB73 File Offset: 0x00198D73
	public Collider GetCollider()
	{
		return this.CharacterController_0;
	}

	// Token: 0x060035DC RID: 13788 RVA: 0x0019AB7B File Offset: 0x00198D7B
	public void SetEnableVerticalDepenetration(bool enable)
	{
	}

	// Token: 0x170008C4 RID: 2244
	// (get) Token: 0x060035DD RID: 13789 RVA: 0x0019AB7D File Offset: 0x00198D7D
	public bool ShouldStickToGround
	{
		get
		{
			return true;
		}
	}

	// Token: 0x040029E6 RID: 10726
	[NonSerialized]
	public CharacterController CharacterController_0;

	// Token: 0x040029E7 RID: 10727
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040029E8 RID: 10728
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040029E9 RID: 10729
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040029EA RID: 10730
	[CompilerGenerated]
	private Action<float> action_0;
}
