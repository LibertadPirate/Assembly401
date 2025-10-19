using System;
using System.Collections.Generic;
using System.IO;
using AnimationSystem.RootMotionTable;
using UnityEngine;

// Token: 0x02000D71 RID: 3441
public class GClass1450 : GClass1448
{
	// Token: 0x17000EEF RID: 3823
	// (get) Token: 0x060069A1 RID: 27041 RVA: 0x001BE696 File Offset: 0x001BC896
	public override int ParameterXHash
	{
		get
		{
			return this.Gclass1452_0.ParameterXHash;
		}
	}

	// Token: 0x17000EF0 RID: 3824
	// (get) Token: 0x060069A2 RID: 27042 RVA: 0x001BE6A3 File Offset: 0x001BC8A3
	public override int ParameterYHash
	{
		get
		{
			return this.Gclass1452_0.ParameterYHash;
		}
	}

	// Token: 0x17000EF1 RID: 3825
	// (get) Token: 0x060069A3 RID: 27043 RVA: 0x001BE6B0 File Offset: 0x001BC8B0
	public override GClass1448.EComputedNodeType NodeType
	{
		get
		{
			return GClass1448.EComputedNodeType.Tree;
		}
	}

	// Token: 0x060069A4 RID: 27044 RVA: 0x001BE6B3 File Offset: 0x001BC8B3
	public GClass1450(GInterface135 blendParamsKeeper) : base(blendParamsKeeper)
	{
	}

	// Token: 0x060069A5 RID: 27045 RVA: 0x0042A8E0 File Offset: 0x00428AE0
	public override void StoreAllVariants(RootMotionBlendTable rootMotionTable)
	{
		base.StoreAllVariants(rootMotionTable);
		if (this.Gclass1452_0.Type != GClass1452.EBlendType.Simple1D)
		{
			if (this.Gclass1452_0.Type != GClass1452.EBlendType.Direct)
			{
				RootMotionBlendTable.ParameterSettings parameter = rootMotionTable.GetParameter(this.Gclass1452_0.ParameterXHash);
				RootMotionBlendTable.ParameterSettings parameter2 = rootMotionTable.GetParameter(this.Gclass1452_0.ParameterYHash);
				int totalSteps = parameter.TotalSteps;
				int totalSteps2 = parameter2.TotalSteps;
				this.Int_2 = totalSteps;
				this.Int_3 = totalSteps2;
				this.Int_4 = this.Gclass1452_0.ChildrenCount;
				this.method_0();
				for (int i = 0; i < this.Int_2; i++)
				{
					float value = parameter.GetValue(i);
					for (int j = 0; j < this.Int_3; j++)
					{
						float value2 = parameter2.GetValue(j);
						this.Gclass1452_0.ComputeWeights(value, value2, ref this.Float_3[i][j]);
					}
				}
				return;
			}
		}
	}

	// Token: 0x060069A6 RID: 27046 RVA: 0x0042A9D0 File Offset: 0x00428BD0
	public void method_0()
	{
		this.Float_3 = new float[this.Int_2][][];
		for (int i = 0; i < this.Int_2; i++)
		{
			this.Float_3[i] = new float[this.Int_3][];
			for (int j = 0; j < this.Int_3; j++)
			{
				this.Float_3[i][j] = new float[this.Int_4];
			}
		}
	}

	// Token: 0x060069A7 RID: 27047 RVA: 0x0042AA38 File Offset: 0x00428C38
	public GClass1450(GClass1452 customBlendTree, GInterface133 originalNode, GInterface135 blendParamsKeeper, bool storeRotations) : base(originalNode)
	{
		this.Gclass1452_0 = customBlendTree;
		this.Bool_1 = storeRotations;
		base.IsLooping = originalNode.IsLooping;
		this.String_0 = customBlendTree.Name;
		this.Float_1 = new float[this.Gclass1452_0.ChildrenCount];
		this.Float_2 = new float[this.Gclass1452_0.ChildrenCount];
		this.ParameterSettings_0 = blendParamsKeeper.GetParameter(this.Gclass1452_0.ParameterXHash);
		if (this.Gclass1452_0.Type == GClass1452.EBlendType.FreeformCartesian2D || this.Gclass1452_0.Type == GClass1452.EBlendType.FreeformDirectional2D || this.Gclass1452_0.Type == GClass1452.EBlendType.SimpleDirectional2D)
		{
			this.ParameterSettings_1 = blendParamsKeeper.GetParameter(this.Gclass1452_0.ParameterYHash);
		}
	}

	// Token: 0x060069A8 RID: 27048 RVA: 0x001BE6BC File Offset: 0x001BC8BC
	public override void ChildrensInitialized()
	{
		this.Gclass1452_0.InitChilds(this.Childs);
	}

	// Token: 0x060069A9 RID: 27049 RVA: 0x0042AAF8 File Offset: 0x00428CF8
	public override Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, GInterface134 allParameters)
	{
		if (this.Gclass1452_0.Type != GClass1452.EBlendType.Simple1D)
		{
			if (this.Gclass1452_0.Type != GClass1452.EBlendType.Direct)
			{
				this.method_1(allParameters);
				return this.Gclass1452_0.ComputeRootPosition(deltaTime, stateNormalizedTime, allParameters, this.Float_1);
			}
		}
		return this.Gclass1452_0.ComputeRootPosition(deltaTime, stateNormalizedTime, allParameters);
	}

	// Token: 0x060069AA RID: 27050 RVA: 0x0042AB50 File Offset: 0x00428D50
	public override Quaternion ComputeDeltaRotation(float deltaTime, GInterface134 allParameters)
	{
		if (!this.Bool_1)
		{
			return Quaternion.identity;
		}
		if (this.Gclass1452_0.Type != GClass1452.EBlendType.Simple1D)
		{
			if (this.Gclass1452_0.Type != GClass1452.EBlendType.Direct)
			{
				this.method_1(allParameters);
				return this.Gclass1452_0.ComputeDeltaRotation(deltaTime, allParameters, this.Float_1);
			}
		}
		return this.Gclass1452_0.ComputeDeltaRotation(deltaTime, allParameters);
	}

	// Token: 0x060069AB RID: 27051 RVA: 0x0042ABB4 File Offset: 0x00428DB4
	public override float ComputeClipTime(GInterface134 allParameters)
	{
		if (this.Gclass1452_0.Type != GClass1452.EBlendType.Simple1D)
		{
			if (this.Gclass1452_0.Type != GClass1452.EBlendType.Direct)
			{
				this.method_1(allParameters);
				return this.Gclass1452_0.ComputeClipTime(allParameters, this.Float_1);
			}
		}
		return this.Gclass1452_0.ComputeClipTime(allParameters);
	}

	// Token: 0x060069AC RID: 27052 RVA: 0x0042AC08 File Offset: 0x00428E08
	public override void ComputeActiveClips(List<GStruct141> nodes, GInterface134 parametersCache)
	{
		if (this.Gclass1452_0.Type != GClass1452.EBlendType.Simple1D)
		{
			if (this.Gclass1452_0.Type != GClass1452.EBlendType.Direct)
			{
				this.method_1(parametersCache);
				this.Gclass1452_0.ComputeActiveNodes(nodes, parametersCache, this.Float_1);
				return;
			}
		}
		this.Gclass1452_0.ComputeActiveClips(nodes, parametersCache);
	}

	// Token: 0x060069AD RID: 27053 RVA: 0x0042AC5C File Offset: 0x00428E5C
	public void method_1(GInterface134 allParameters)
	{
		float parameter = allParameters.GetParameter(this.Gclass1452_0.ParameterXHash);
		float parameter2 = allParameters.GetParameter(this.Gclass1452_0.ParameterYHash);
		int stepX;
		int stepX2;
		float num;
		this.ParameterSettings_0.GetStep(out stepX, out stepX2, out num, parameter);
		int stepY;
		int stepY2;
		float t;
		this.ParameterSettings_1.GetStep(out stepY, out stepY2, out t, parameter2);
		this.method_2(stepX, stepY, stepY2, t, this.Float_1);
		this.method_2(stepX2, stepY, stepY2, t, this.Float_2);
		if (num < 0f)
		{
			num = 0f;
		}
		else if (num > 1f)
		{
			num = 1f;
		}
		for (int i = 0; i < this.Int_4; i++)
		{
			float num2 = this.Float_1[i];
			this.Float_1[i] = num2 + (this.Float_2[i] - num2) * num;
		}
	}

	// Token: 0x060069AE RID: 27054 RVA: 0x0042AD34 File Offset: 0x00428F34
	public void method_2(int stepX, int stepY1, int stepY2, float t, float[] weightsBuffer)
	{
		if (t < 0f)
		{
			t = 0f;
		}
		if (t > 1f)
		{
			t = 1f;
		}
		for (int i = 0; i < this.Int_4; i++)
		{
			float num = this.Float_3[stepX][stepY1][i];
			float num2 = this.Float_3[stepX][stepY2][i];
			weightsBuffer[i] = num + (num2 - num) * t;
		}
	}

	// Token: 0x060069AF RID: 27055 RVA: 0x0042AD9C File Offset: 0x00428F9C
	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		this.Gclass1452_0.Serialize(writer);
		writer.Write(this.Int_2);
		writer.Write(this.Int_3);
		writer.Write(this.Int_4);
		writer.Write(this.Bool_1);
		for (int i = 0; i < this.Int_2; i++)
		{
			for (int j = 0; j < this.Int_3; j++)
			{
				for (int k = 0; k < this.Int_4; k++)
				{
					writer.Write(this.Float_3[i][j][k]);
				}
			}
		}
	}

	// Token: 0x060069B0 RID: 27056 RVA: 0x0042AE34 File Offset: 0x00429034
	public override void Deserialize(BinaryReader reader)
	{
		base.Deserialize(reader);
		this.Gclass1452_0 = new GClass1452();
		this.Gclass1452_0.Deserialize(reader);
		this.Int_2 = reader.ReadInt32();
		this.Int_3 = reader.ReadInt32();
		this.Int_4 = reader.ReadInt32();
		this.Bool_1 = reader.ReadBoolean();
		this.ParameterSettings_0 = this.Ginterface135_0.GetParameter(this.Gclass1452_0.ParameterXHash);
		if (this.Gclass1452_0.Type == GClass1452.EBlendType.FreeformCartesian2D || this.Gclass1452_0.Type == GClass1452.EBlendType.FreeformDirectional2D || this.Gclass1452_0.Type == GClass1452.EBlendType.SimpleDirectional2D)
		{
			this.ParameterSettings_1 = this.Ginterface135_0.GetParameter(this.Gclass1452_0.ParameterYHash);
		}
		this.Float_1 = new float[this.Int_4];
		this.Float_2 = new float[this.Int_4];
		this.method_0();
		for (int i = 0; i < this.Int_2; i++)
		{
			for (int j = 0; j < this.Int_3; j++)
			{
				for (int k = 0; k < this.Int_4; k++)
				{
					this.Float_3[i][j][k] = reader.ReadSingle();
				}
			}
		}
	}

	// Token: 0x04005D09 RID: 23817
	[NonSerialized]
	public GClass1452 Gclass1452_0;

	// Token: 0x04005D0A RID: 23818
	[NonSerialized]
	public float[] Float_1;

	// Token: 0x04005D0B RID: 23819
	[NonSerialized]
	public float[] Float_2;

	// Token: 0x04005D0C RID: 23820
	[NonSerialized]
	public float[][][] Float_3;

	// Token: 0x04005D0D RID: 23821
	[NonSerialized]
	public int Int_2;

	// Token: 0x04005D0E RID: 23822
	[NonSerialized]
	public int Int_3;

	// Token: 0x04005D0F RID: 23823
	[NonSerialized]
	public int Int_4;

	// Token: 0x04005D10 RID: 23824
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04005D11 RID: 23825
	[NonSerialized]
	public RootMotionBlendTable.ParameterSettings ParameterSettings_0;

	// Token: 0x04005D12 RID: 23826
	[NonSerialized]
	public RootMotionBlendTable.ParameterSettings ParameterSettings_1;
}
