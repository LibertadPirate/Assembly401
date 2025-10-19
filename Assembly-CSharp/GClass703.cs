using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020005BE RID: 1470
public class GClass703 : GInterface26
{
	// Token: 0x0600301D RID: 12317 RVA: 0x00196842 File Offset: 0x00194A42
	public void Update()
	{
		this.Float_0 = this.Blender.Value;
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x00332B40 File Offset: 0x00330D40
	public GClass703(GripPose pose1, GripPose pose2, float blendSpeed, float blendDefault)
	{
		this.Transform_0 = pose1.transform;
		this.Transform_1 = pose2.transform;
		Quaternion[][] fingers = this.Fingers;
		int num = 0;
		Quaternion[] array;
		if (!pose1.IsCached)
		{
			array = pose1.FingerTransforms.Select(new Func<Transform, Quaternion>(GClass703.Class364.class364_0.method_0)).ToArray<Quaternion>();
		}
		else
		{
			array = pose1.Fingers;
		}
		fingers[num] = array;
		Quaternion[][] fingers2 = this.Fingers;
		int num2 = 1;
		Quaternion[] array2;
		if (!pose2.IsCached)
		{
			array2 = pose2.FingerTransforms.Select(new Func<Transform, Quaternion>(GClass703.Class364.class364_0.method_1)).ToArray<Quaternion>();
		}
		else
		{
			array2 = pose2.Fingers;
		}
		fingers2[num2] = array2;
		this.Blender = new Player.ValueBlender(0)
		{
			Target = blendDefault,
			Speed = blendSpeed,
			Value = blendDefault
		};
	}

	// Token: 0x17000811 RID: 2065
	public Quaternion this[int index]
	{
		get
		{
			if (this.Float_0 <= 0f)
			{
				return this.Fingers[0][index];
			}
			if (this.Float_0 >= 1f)
			{
				return this.Fingers[1][index];
			}
			return Quaternion.Lerp(this.Fingers[0][index], this.Fingers[1][index], this.Float_0);
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17000812 RID: 2066
	// (get) Token: 0x06003021 RID: 12321 RVA: 0x0019685C File Offset: 0x00194A5C
	public bool IsAlternative
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000813 RID: 2067
	// (get) Token: 0x06003022 RID: 12322 RVA: 0x0019685F File Offset: 0x00194A5F
	public bool IsCached
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000814 RID: 2068
	// (get) Token: 0x06003023 RID: 12323 RVA: 0x00332C94 File Offset: 0x00330E94
	public Vector3 Position
	{
		get
		{
			if (this.Float_0 <= 0f)
			{
				return this.Transform_0.position;
			}
			if (this.Float_0 >= 1f)
			{
				return this.Transform_1.position;
			}
			return Vector3.Lerp(this.Transform_0.position, this.Transform_1.position, this.Float_0);
		}
	}

	// Token: 0x17000815 RID: 2069
	// (get) Token: 0x06003024 RID: 12324 RVA: 0x00332CF4 File Offset: 0x00330EF4
	public Quaternion Rotation
	{
		get
		{
			if (this.Float_0 <= 0f)
			{
				return this.Transform_0.rotation;
			}
			if (this.Float_0 >= 1f)
			{
				return this.Transform_1.rotation;
			}
			return Quaternion.Lerp(this.Transform_0.rotation, this.Transform_1.rotation, this.Float_0);
		}
	}

	// Token: 0x04002605 RID: 9733
	public Quaternion[][] Fingers = new Quaternion[2][];

	// Token: 0x04002606 RID: 9734
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04002607 RID: 9735
	[NonSerialized]
	public Transform Transform_1;

	// Token: 0x04002608 RID: 9736
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002609 RID: 9737
	public Player.ValueBlender Blender;

	// Token: 0x02002399 RID: 9113
	[CompilerGenerated]
	[Serializable]
	public class Class364
	{
		// Token: 0x0601115A RID: 69978 RVA: 0x0023193B File Offset: 0x0022FB3B
		public Quaternion method_0(Transform x)
		{
			return x.localRotation;
		}

		// Token: 0x0601115B RID: 69979 RVA: 0x00231943 File Offset: 0x0022FB43
		public Quaternion method_1(Transform x)
		{
			return x.localRotation;
		}

		// Token: 0x0400D4A6 RID: 54438
		public static readonly GClass703.Class364 class364_0 = new GClass703.Class364();

		// Token: 0x0400D4A7 RID: 54439
		public static Func<Transform, Quaternion> func_0;

		// Token: 0x0400D4A8 RID: 54440
		public static Func<Transform, Quaternion> func_1;
	}
}
