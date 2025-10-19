using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using UnityEngine;

// Token: 0x020005BD RID: 1469
public class GripPose : MonoBehaviour, GInterface26
{
	// Token: 0x1700080C RID: 2060
	// (get) Token: 0x06003013 RID: 12307 RVA: 0x001967A3 File Offset: 0x001949A3
	public bool IsCached
	{
		get
		{
			return this._cached;
		}
	}

	// Token: 0x1700080D RID: 2061
	// (get) Token: 0x06003014 RID: 12308 RVA: 0x001967AB File Offset: 0x001949AB
	// (set) Token: 0x06003015 RID: 12309 RVA: 0x001967B8 File Offset: 0x001949B8
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
		set
		{
			base.transform.position = value;
		}
	}

	// Token: 0x1700080E RID: 2062
	// (get) Token: 0x06003016 RID: 12310 RVA: 0x001967C6 File Offset: 0x001949C6
	public Quaternion Rotation
	{
		get
		{
			return base.transform.rotation;
		}
	}

	// Token: 0x1700080F RID: 2063
	// (get) Token: 0x06003017 RID: 12311 RVA: 0x001967D3 File Offset: 0x001949D3
	public bool IsAlternative
	{
		get
		{
			return this.GripType == GripPose.EGripType.Alternative;
		}
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x001967DE File Offset: 0x001949DE
	public virtual void Awake()
	{
		if (this.DontCache)
		{
			this.FingerTransforms = base.transform.GetComponentsInChildren<Transform>();
			return;
		}
		if (!this._cached)
		{
			this.CacheAndDestroy();
		}
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x00332A90 File Offset: 0x00330C90
	public virtual void CacheAndDestroy()
	{
		this.FingerTransforms = base.transform.GetComponentsInChildren<Transform>();
		this.Fingers = this.FingerTransforms.Select(new Func<Transform, Quaternion>(GripPose.Class363.class363_0.method_0)).ToArray<Quaternion>();
		this._cached = true;
		for (int i = base.transform.childCount - 1; i >= 0; i--)
		{
			if (!Application.isPlaying)
			{
				UnityEngine.Object.DestroyImmediate(base.transform.GetChild(i).gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(base.transform.GetChild(i).gameObject);
			}
		}
		this.FingerTransforms = null;
	}

	// Token: 0x17000810 RID: 2064
	public Quaternion this[int index]
	{
		get
		{
			if (!this.IsCached)
			{
				return this.FingerTransforms[index].localRotation;
			}
			return this.Fingers[index];
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x040025FE RID: 9726
	[GAttribute10(typeof(EDoorState))]
	public EDoorState DoorState = EDoorState.Locked | EDoorState.Shut | EDoorState.Open;

	// Token: 0x040025FF RID: 9727
	public GripPose.EHand Hand;

	// Token: 0x04002600 RID: 9728
	public GripPose.EGripType GripType;

	// Token: 0x04002601 RID: 9729
	public Transform[] FingerTransforms;

	// Token: 0x04002602 RID: 9730
	public Quaternion[] Fingers;

	// Token: 0x04002603 RID: 9731
	public bool DontCache;

	// Token: 0x04002604 RID: 9732
	[SerializeField]
	private bool _cached;

	// Token: 0x02002396 RID: 9110
	public enum EGripType
	{
		// Token: 0x0400D49E RID: 54430
		Common,
		// Token: 0x0400D49F RID: 54431
		Alternative,
		// Token: 0x0400D4A0 RID: 54432
		UnderbarrelWeapon
	}

	// Token: 0x02002397 RID: 9111
	public enum EHand
	{
		// Token: 0x0400D4A2 RID: 54434
		Left,
		// Token: 0x0400D4A3 RID: 54435
		Right
	}

	// Token: 0x02002398 RID: 9112
	[CompilerGenerated]
	[Serializable]
	public class Class363
	{
		// Token: 0x06011157 RID: 69975 RVA: 0x0023191F File Offset: 0x0022FB1F
		public Quaternion method_0(Transform x)
		{
			return x.localRotation;
		}

		// Token: 0x0400D4A4 RID: 54436
		public static readonly GripPose.Class363 class363_0 = new GripPose.Class363();

		// Token: 0x0400D4A5 RID: 54437
		public static Func<Transform, Quaternion> func_0;
	}
}
