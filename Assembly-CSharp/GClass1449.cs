using System;
using System.Collections.Generic;
using System.IO;
using AnimationSystem.RootMotionTable;
using UnityEngine;

// Token: 0x02000D6E RID: 3438
public class GClass1449 : GClass1448
{
	// Token: 0x17000EE6 RID: 3814
	// (get) Token: 0x0600697D RID: 27005 RVA: 0x001BE53F File Offset: 0x001BC73F
	public override GClass1448.EComputedNodeType NodeType
	{
		get
		{
			return GClass1448.EComputedNodeType.Clip;
		}
	}

	// Token: 0x0600697E RID: 27006 RVA: 0x001BE542 File Offset: 0x001BC742
	public GClass1449(GInterface135 blendParametersKeeper) : base(blendParametersKeeper)
	{
	}

	// Token: 0x0600697F RID: 27007 RVA: 0x0042A108 File Offset: 0x00428308
	public GClass1449(GInterface133 originalNode, int clipIndex, float timeScale, bool useCurvesForDP, AnimationCurve[] rootCurves) : base(originalNode)
	{
		this.Int_3 = clipIndex;
		this.Float_1 = timeScale;
		this.Bool_1 = useCurvesForDP;
		this.Bool_2 = (rootCurves.Length == 7);
		if (!this.Bool_2)
		{
			if (this.Bool_1)
			{
				this.AnimationCurve_0 = new AnimationCurve[]
				{
					rootCurves[0],
					rootCurves[1],
					rootCurves[2]
				};
			}
			return;
		}
		if (this.Bool_1)
		{
			this.AnimationCurve_0 = new AnimationCurve[]
			{
				rootCurves[0],
				rootCurves[1],
				rootCurves[2],
				rootCurves[3],
				rootCurves[4],
				rootCurves[5],
				rootCurves[6]
			};
			return;
		}
		this.AnimationCurve_0 = new AnimationCurve[]
		{
			rootCurves[3],
			rootCurves[4],
			rootCurves[5],
			rootCurves[6]
		};
	}

	// Token: 0x06006980 RID: 27008 RVA: 0x0042A1EC File Offset: 0x004283EC
	public override void StoreAllVariants(RootMotionBlendTable rootMotionTable)
	{
		base.StoreAllVariants(rootMotionTable);
		this.String_0 = this.Ginterface133_0.Name;
		this.Vector3_0 = this.Ginterface133_0.PosMotion / this.Ginterface133_0.MaxClipTime;
		this.Float_2 = this.Ginterface133_0.MaxClipTime;
		base.IsLooping = this.Ginterface133_0.IsLooping;
	}

	// Token: 0x06006981 RID: 27009 RVA: 0x0042A254 File Offset: 0x00428454
	public override Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, GInterface134 parametersCache)
	{
		if (this.Bool_1)
		{
			if (!base.IsLooping && stateNormalizedTime >= 1f)
			{
				return Vector3.zero;
			}
			if (stateNormalizedTime >= 1f)
			{
				stateNormalizedTime -= Mathf.Floor(stateNormalizedTime);
			}
			float time = stateNormalizedTime * this.Float_2;
			float num = stateNormalizedTime * this.Float_2 - Time.deltaTime;
			float num2 = this.AnimationCurve_0[0].Evaluate(time);
			float num3 = this.AnimationCurve_0[1].Evaluate(time);
			float num4 = this.AnimationCurve_0[2].Evaluate(time);
			if (num < 0f)
			{
				return new Vector3(num2, num3, num4);
			}
			float num5 = this.AnimationCurve_0[0].Evaluate(num);
			float num6 = this.AnimationCurve_0[1].Evaluate(num);
			float num7 = this.AnimationCurve_0[2].Evaluate(num);
			return new Vector3(num2 - num5, num3 - num6, num4 - num7);
		}
		else
		{
			if (!base.IsLooping && stateNormalizedTime >= 1f)
			{
				return Vector3.zero;
			}
			return this.Vector3_0 * deltaTime;
		}
	}

	// Token: 0x06006982 RID: 27010 RVA: 0x0042A354 File Offset: 0x00428554
	public override Quaternion ComputeDeltaRotation(float deltaTime, GInterface134 parametersCache)
	{
		if (!this.Bool_2)
		{
			return Quaternion.identity;
		}
		if (this.Bool_1)
		{
			float x = this.AnimationCurve_0[3].Evaluate(deltaTime);
			float y = this.AnimationCurve_0[4].Evaluate(deltaTime);
			float z = this.AnimationCurve_0[5].Evaluate(deltaTime);
			float w = this.AnimationCurve_0[6].Evaluate(deltaTime);
			return new Quaternion(x, y, z, w);
		}
		float x2 = this.AnimationCurve_0[0].Evaluate(deltaTime);
		float y2 = this.AnimationCurve_0[1].Evaluate(deltaTime);
		float z2 = this.AnimationCurve_0[2].Evaluate(deltaTime);
		float w2 = this.AnimationCurve_0[3].Evaluate(deltaTime);
		return new Quaternion(x2, y2, z2, w2);
	}

	// Token: 0x06006983 RID: 27011 RVA: 0x001BE556 File Offset: 0x001BC756
	public override float ComputeClipTime(GInterface134 parametersCache)
	{
		return this.Float_2;
	}

	// Token: 0x06006984 RID: 27012 RVA: 0x001BE55E File Offset: 0x001BC75E
	public override void ComputeActiveClips(List<GStruct141> nodes, GInterface134 parametersCache)
	{
		this.Gstruct141_0.Weight = 1f;
		this.Gstruct141_0.RawWeight = 1f;
		this.Gstruct141_0.TimeScale = this.Float_1;
		nodes.Add(this.Gstruct141_0);
	}

	// Token: 0x06006985 RID: 27013 RVA: 0x0042A404 File Offset: 0x00428604
	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(this.String_0);
		writer.Write(this.Float_1);
		writer.Write(this.Float_2);
		writer.Write(this.Int_3);
		writer.Write(this.Vector3_0.x);
		writer.Write(this.Vector3_0.y);
		writer.Write(this.Vector3_0.z);
		writer.Write(this.Bool_2);
		writer.Write(this.Bool_1);
		if (this.Bool_2 || this.Bool_1)
		{
			writer.Write((short)this.AnimationCurve_0.Length);
			for (int i = 0; i < this.AnimationCurve_0.Length; i++)
			{
				this.method_0(writer, this.AnimationCurve_0[i]);
			}
		}
	}

	// Token: 0x06006986 RID: 27014 RVA: 0x0042A4D4 File Offset: 0x004286D4
	public override void Deserialize(BinaryReader reader)
	{
		base.Deserialize(reader);
		this.String_0 = reader.ReadString();
		this.Float_1 = reader.ReadSingle();
		this.Float_2 = reader.ReadSingle();
		this.Int_3 = reader.ReadInt32();
		this.Vector3_0 = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		this.Bool_2 = reader.ReadBoolean();
		this.Bool_1 = reader.ReadBoolean();
		if (this.Bool_2 || this.Bool_1)
		{
			short num = reader.ReadInt16();
			this.AnimationCurve_0 = new AnimationCurve[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				this.method_1(reader, out this.AnimationCurve_0[i]);
			}
		}
		this.Gstruct141_0 = new GStruct141
		{
			ClipIndex = this.Int_3,
			Weight = 1f,
			RawWeight = 1f,
			TimeScale = this.Float_1
		};
	}

	// Token: 0x06006987 RID: 27015 RVA: 0x0042A5D0 File Offset: 0x004287D0
	public void method_0(BinaryWriter writer, AnimationCurve curve)
	{
		writer.Write(curve.length);
		writer.Write((short)curve.postWrapMode);
		writer.Write((short)curve.preWrapMode);
		foreach (Keyframe keyframe in curve.keys)
		{
			writer.Write(keyframe.time);
			writer.Write(keyframe.value);
			writer.Write(keyframe.inTangent);
			writer.Write(keyframe.outTangent);
			writer.Write(keyframe.inWeight);
			writer.Write(keyframe.outWeight);
			writer.Write((short)keyframe.weightedMode);
		}
	}

	// Token: 0x06006988 RID: 27016 RVA: 0x0042A67C File Offset: 0x0042887C
	public void method_1(BinaryReader reader, out AnimationCurve curve)
	{
		int num = reader.ReadInt32();
		Keyframe[] array = new Keyframe[num];
		WrapMode postWrapMode = (WrapMode)reader.ReadInt16();
		WrapMode preWrapMode = (WrapMode)reader.ReadInt16();
		for (int i = 0; i < num; i++)
		{
			array[i] = new Keyframe(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle())
			{
				weightedMode = (WeightedMode)reader.ReadInt16()
			};
		}
		curve = new AnimationCurve(array)
		{
			postWrapMode = postWrapMode,
			preWrapMode = preWrapMode
		};
	}

	// Token: 0x04005CF8 RID: 23800
	[NonSerialized]
	public const int Int_2 = 7;

	// Token: 0x04005CF9 RID: 23801
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04005CFA RID: 23802
	[NonSerialized]
	public float Float_1;

	// Token: 0x04005CFB RID: 23803
	[NonSerialized]
	public float Float_2;

	// Token: 0x04005CFC RID: 23804
	[NonSerialized]
	public int Int_3;

	// Token: 0x04005CFD RID: 23805
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04005CFE RID: 23806
	[NonSerialized]
	public GStruct141 Gstruct141_0;

	// Token: 0x04005CFF RID: 23807
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04005D00 RID: 23808
	[NonSerialized]
	public AnimationCurve[] AnimationCurve_0;
}
