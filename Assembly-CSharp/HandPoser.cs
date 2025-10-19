using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

// Token: 0x02000754 RID: 1876
public class HandPoser : Poser
{
	// Token: 0x06003E46 RID: 15942 RVA: 0x001A0F60 File Offset: 0x0019F160
	[ContextMenu("Save as left")]
	public void method_0()
	{
		EFTHardSettings.Instance.LEFT_HAND_QTS = base.GetComponentsInChildren<Transform>().Select(new Func<Transform, Quaternion>(HandPoser.Class538.class538_0.method_0)).ToArray<Quaternion>();
	}

	// Token: 0x06003E47 RID: 15943 RVA: 0x001A0F9B File Offset: 0x0019F19B
	[ContextMenu("Save as right")]
	public void method_1()
	{
		EFTHardSettings.Instance.RIGHT_HAND_QTS = base.GetComponentsInChildren<Transform>().Select(new Func<Transform, Quaternion>(HandPoser.Class538.class538_0.method_1)).ToArray<Quaternion>();
	}

	// Token: 0x170009CA RID: 2506
	// (get) Token: 0x06003E48 RID: 15944 RVA: 0x001A0FD6 File Offset: 0x0019F1D6
	public Transform[] Transform_0
	{
		get
		{
			if (this.transform_0 == null)
			{
				this.InitChildren();
			}
			return this.transform_0;
		}
	}

	// Token: 0x06003E49 RID: 15945 RVA: 0x001A0FEC File Offset: 0x0019F1EC
	public void InitChildren()
	{
		this.transform_0 = base.GetComponentsInChildren<Transform>();
	}

	// Token: 0x06003E4A RID: 15946 RVA: 0x001A0FFA File Offset: 0x0019F1FA
	public IEnumerator Lerp2TargetRoutine(Quaternion[] qts, float t = 2f, float str = 0.5f)
	{
		HandPoser.Class539 @class = new HandPoser.Class539(0);
		@class.handPoser_0 = this;
		@class.qts = qts;
		@class.t = t;
		@class.str = str;
		return @class;
	}

	// Token: 0x06003E4B RID: 15947 RVA: 0x001A101E File Offset: 0x0019F21E
	public void Lerp2Target(Quaternion[] qts, float t = 2f, float str = 0.5f)
	{
		base.StartCoroutine(this.Lerp2TargetRoutine(qts, t, 0.5f));
	}

	// Token: 0x06003E4C RID: 15948 RVA: 0x001A1034 File Offset: 0x0019F234
	public static int NumParents(Transform child, Transform parent, int index = 0)
	{
		if (!(child == null) && !(child == parent))
		{
			return HandPoser.NumParents(child.parent, parent, ++index);
		}
		return index;
	}

	// Token: 0x06003E4D RID: 15949 RVA: 0x001A105E File Offset: 0x0019F25E
	public override void FixTransforms()
	{
	}

	// Token: 0x06003E4E RID: 15950 RVA: 0x001A1060 File Offset: 0x0019F260
	public void Start()
	{
		this.InitChildren();
	}

	// Token: 0x06003E4F RID: 15951 RVA: 0x001A1068 File Offset: 0x0019F268
	public void MapGrip(Transform t)
	{
		this.transform_1 = t.GetComponentsInChildren<Transform>();
	}

	// Token: 0x06003E50 RID: 15952 RVA: 0x001A1076 File Offset: 0x0019F276
	public void MapIkPalm(GripPose t)
	{
		this.ginterface26_0 = t;
		if (this.ginterface26_0 == null)
		{
			this.transform_2 = null;
			return;
		}
		if (!this.ginterface26_0.IsCached)
		{
			this.transform_2 = t.GetComponentsInChildren<Transform>();
		}
	}

	// Token: 0x06003E51 RID: 15953 RVA: 0x001A10A8 File Offset: 0x0019F2A8
	public void ClearMap()
	{
		this.transform_1 = null;
	}

	// Token: 0x06003E52 RID: 15954 RVA: 0x001A10B1 File Offset: 0x0019F2B1
	public void SetGrip(GInterface26 grip)
	{
		this.ginterface26_1 = grip;
	}

	// Token: 0x06003E53 RID: 15955 RVA: 0x001A10BA File Offset: 0x0019F2BA
	public void ManualUpdate(bool skip = false)
	{
		if (this.weight <= 0.001f)
		{
			return;
		}
		this.SimpleGrip(false);
	}

	// Token: 0x06003E54 RID: 15956 RVA: 0x003660BC File Offset: 0x003642BC
	public void SimpleGrip(bool skip = false)
	{
		if (this.Transform_0 == null || this.Transform_0.Length == 0)
		{
			return;
		}
		int num = skip ? 2 : this.Transform_0.Length;
		if (this.ginterface26_0 == null)
		{
			for (int i = 1; i < num; i++)
			{
				Quaternion localRotation = Quaternion.Lerp(this.Transform_0[i].localRotation, this.method_2(i), this.weight);
				this.Transform_0[i].localRotation = localRotation;
			}
			return;
		}
		float value = Vector3.Distance(this.Transform_0[0].position, this.ginterface26_0.Position);
		float t = Mathf.InverseLerp(this.IKTresholdDistance, 0.01f, value);
		for (int j = 1; j < num; j++)
		{
			Quaternion localRotation2 = Quaternion.Lerp(this.Transform_0[j].localRotation, Quaternion.Lerp(this.method_2(j), this.ginterface26_0.IsCached ? this.ginterface26_0[j] : this.transform_2[j].localRotation, t), this.weight);
			this.Transform_0[j].localRotation = localRotation2;
		}
	}

	// Token: 0x06003E55 RID: 15957 RVA: 0x003661D8 File Offset: 0x003643D8
	public Quaternion method_2(int index)
	{
		if (this.IgnoreIndexFinger && (index == 5 || index == 6))
		{
			return this.transform_1[index].localRotation;
		}
		if (this.ginterface26_1 == null)
		{
			return this.transform_1[index].localRotation;
		}
		if (this.GripWeight >= 1f)
		{
			return this.ginterface26_1[index];
		}
		return Quaternion.Lerp(this.transform_1[index].localRotation, this.ginterface26_1[index], this.GripWeight);
	}

	// Token: 0x06003E56 RID: 15958 RVA: 0x001A10D1 File Offset: 0x0019F2D1
	public override void AutoMapping()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E57 RID: 15959 RVA: 0x001A10D8 File Offset: 0x0019F2D8
	public override void StoreDefaultState()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E58 RID: 15960 RVA: 0x001A10DF File Offset: 0x0019F2DF
	public void RemoveGripMapping()
	{
		this.transform_1 = null;
	}

	// Token: 0x040032A4 RID: 12964
	private Transform[] transform_0;

	// Token: 0x040032A5 RID: 12965
	private Transform[] transform_1;

	// Token: 0x040032A6 RID: 12966
	private GInterface26 ginterface26_0;

	// Token: 0x040032A7 RID: 12967
	private GInterface26 ginterface26_1;

	// Token: 0x040032A8 RID: 12968
	private Transform[] transform_2;

	// Token: 0x040032A9 RID: 12969
	public float GripWeight;

	// Token: 0x040032AA RID: 12970
	public float IKTresholdDistance = 0.15f;

	// Token: 0x040032AB RID: 12971
	public bool IgnoreIndexFinger;

	// Token: 0x0200249B RID: 9371
	[CompilerGenerated]
	[Serializable]
	public class Class538
	{
		// Token: 0x060114AA RID: 70826 RVA: 0x00233B3B File Offset: 0x00231D3B
		public Quaternion method_0(Transform x)
		{
			return x.localRotation;
		}

		// Token: 0x060114AB RID: 70827 RVA: 0x00233B43 File Offset: 0x00231D43
		public Quaternion method_1(Transform x)
		{
			return x.localRotation;
		}

		// Token: 0x0400D8A1 RID: 55457
		public static readonly HandPoser.Class538 class538_0 = new HandPoser.Class538();

		// Token: 0x0400D8A2 RID: 55458
		public static Func<Transform, Quaternion> func_0;

		// Token: 0x0400D8A3 RID: 55459
		public static Func<Transform, Quaternion> func_1;
	}
}
