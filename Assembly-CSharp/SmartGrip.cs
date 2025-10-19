using System;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000758 RID: 1880
public class SmartGrip : GripPose
{
	// Token: 0x06003E69 RID: 15977 RVA: 0x001A1245 File Offset: 0x0019F445
	public override void CacheAndDestroy()
	{
	}

	// Token: 0x06003E6A RID: 15978 RVA: 0x00366608 File Offset: 0x00364808
	public override void Awake()
	{
		if (this.Pivot == null)
		{
			Debug.LogFormat(this.Pivot, "Pivot is null, would you be so kind and set it? {0}", new object[]
			{
				base.name
			});
			return;
		}
		base.transform.parent = this.Pivot;
		this._initial = this.Pivot.localRotation;
		this.limbIK_0 = base.GetComponentsInChildren<LimbIK>();
		if (this.limbIK_0.Length < 5)
		{
			Debug.LogFormat(this, "{0} grip has only {1} fingers", new object[]
			{
				base.name,
				this.limbIK_0.Length
			});
		}
		if (this.Targets.childCount < 5)
		{
			Debug.LogFormat(this, "{0} grip has only {1} IK targets", new object[]
			{
				base.name,
				this.Targets.childCount
			});
		}
		for (int i = 0; i < this.Targets.childCount; i++)
		{
			this.limbIK_0[i].solver.target = this.Targets.GetChild(i);
		}
		this.Reset();
	}

	// Token: 0x06003E6B RID: 15979 RVA: 0x0036671C File Offset: 0x0036491C
	public void LookAt(Vector3 target, bool debug = false)
	{
		if (!this.IkEnabled)
		{
			this.EnableIK();
		}
		this.Pivot.LookAt(target);
		this.Pivot.localRotation = Quaternion.Lerp(this._initial, this.Pivot.localRotation, this.Weight);
	}

	// Token: 0x06003E6C RID: 15980 RVA: 0x0036676C File Offset: 0x0036496C
	public void EnableIK()
	{
		LimbIK[] array = this.limbIK_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = true;
		}
	}

	// Token: 0x06003E6D RID: 15981 RVA: 0x00366798 File Offset: 0x00364998
	public void Reset()
	{
		this.Pivot.localRotation = this._initial;
		LimbIK[] array = this.limbIK_0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
		this.IkEnabled = false;
	}

	// Token: 0x040032C2 RID: 12994
	public Quaternion _initial;

	// Token: 0x040032C3 RID: 12995
	public Transform Targets;

	// Token: 0x040032C4 RID: 12996
	public Transform Pivot;

	// Token: 0x040032C5 RID: 12997
	public bool IkEnabled;

	// Token: 0x040032C6 RID: 12998
	private LimbIK[] limbIK_0;

	// Token: 0x040032C7 RID: 12999
	public Transform DEBUG_TARGET;

	// Token: 0x040032C8 RID: 13000
	public float Weight = 1f;
}
