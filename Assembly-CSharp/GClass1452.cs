using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000D72 RID: 3442
public class GClass1452 : GInterface133
{
	// Token: 0x17000EF2 RID: 3826
	// (get) Token: 0x060069B1 RID: 27057 RVA: 0x001BE6CF File Offset: 0x001BC8CF
	public string Name
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x17000EF3 RID: 3827
	// (get) Token: 0x060069B2 RID: 27058 RVA: 0x001BE6D7 File Offset: 0x001BC8D7
	public GClass1452.EBlendType Type
	{
		get
		{
			return this.EblendType_0;
		}
	}

	// Token: 0x17000EF4 RID: 3828
	// (get) Token: 0x060069B3 RID: 27059 RVA: 0x001BE6DF File Offset: 0x001BC8DF
	public int ParameterXHash
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000EF5 RID: 3829
	// (get) Token: 0x060069B4 RID: 27060 RVA: 0x001BE6E7 File Offset: 0x001BC8E7
	public int ParameterYHash
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x17000EF6 RID: 3830
	// (get) Token: 0x060069B5 RID: 27061 RVA: 0x001BE6EF File Offset: 0x001BC8EF
	public float MaxClipTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000EF7 RID: 3831
	// (get) Token: 0x060069B6 RID: 27062 RVA: 0x001BE6F6 File Offset: 0x001BC8F6
	public bool IsLooping { get; }

	// Token: 0x17000EF8 RID: 3832
	// (get) Token: 0x060069B7 RID: 27063 RVA: 0x001BE6FE File Offset: 0x001BC8FE
	public Vector3 PosMotion
	{
		get
		{
			return Vector3.zero;
		}
	}

	// Token: 0x17000EF9 RID: 3833
	// (get) Token: 0x060069B8 RID: 27064 RVA: 0x001BE705 File Offset: 0x001BC905
	public Quaternion PosRotation
	{
		get
		{
			return Quaternion.identity;
		}
	}

	// Token: 0x17000EFA RID: 3834
	// (get) Token: 0x060069B9 RID: 27065 RVA: 0x001BE70C File Offset: 0x001BC90C
	public int ChildrenCount
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x060069BA RID: 27066 RVA: 0x001BE714 File Offset: 0x001BC914
	public GClass1452()
	{
	}

	// Token: 0x060069BB RID: 27067 RVA: 0x0042AF60 File Offset: 0x00429160
	public GClass1452(string name, GClass1452.EBlendType blendType, int childrenLength, int parameterXHash, int parameterYHash)
	{
		this.String_0 = name;
		this.EblendType_0 = blendType;
		this.Int_2 = childrenLength;
		this.Int_0 = parameterXHash;
		this.Int_1 = parameterYHash;
		this.Float_3 = new float[childrenLength];
		this.Float_2 = new float[childrenLength];
		this.Vector3_1 = new Vector3[childrenLength];
		this.Quaternion_0 = new Quaternion[childrenLength];
		this.Float_4 = new float[childrenLength];
		this.Vector2_0 = new Vector2[childrenLength];
		this.Int_3 = new int[childrenLength];
		this.Vector2_1 = new Vector2[childrenLength];
		this.Float_5 = new float[childrenLength];
		this.Vector2_2 = new Vector2[childrenLength * childrenLength];
		this.Float_6 = new float[childrenLength * childrenLength];
		this.Int_4 = new int[childrenLength];
		this.Bool_0 = new bool[childrenLength * childrenLength];
		this.Int_5 = new int[childrenLength][];
	}

	// Token: 0x060069BC RID: 27068 RVA: 0x0042B060 File Offset: 0x00429260
	public void Serialize(BinaryWriter writer)
	{
		writer.Write((byte)this.EblendType_0);
		writer.Write(this.Int_0);
		writer.Write(this.Int_1);
		writer.Write(this.Int_2);
		writer.Write(this.Float_2.Length);
		for (int i = 0; i < this.Float_2.Length; i++)
		{
			writer.Write(this.Float_2[i]);
		}
		writer.Write(this.Vector2_0.Length);
		for (int j = 0; j < this.Vector2_0.Length; j++)
		{
			writer.Write(this.Vector2_0[j].x);
			writer.Write(this.Vector2_0[j].y);
		}
		writer.Write(this.Int_3.Length);
		for (int k = 0; k < this.Int_3.Length; k++)
		{
			writer.Write(this.Int_3[k]);
		}
	}

	// Token: 0x060069BD RID: 27069 RVA: 0x0042B14C File Offset: 0x0042934C
	public void Deserialize(BinaryReader reader)
	{
		this.EblendType_0 = (GClass1452.EBlendType)reader.ReadByte();
		this.Int_0 = reader.ReadInt32();
		this.Int_1 = reader.ReadInt32();
		this.Int_2 = reader.ReadInt32();
		int num = reader.ReadInt32();
		this.Float_2 = new float[num];
		for (int i = 0; i < this.Float_2.Length; i++)
		{
			this.Float_2[i] = reader.ReadSingle();
		}
		int num2 = reader.ReadInt32();
		this.Vector2_0 = new Vector2[num2];
		for (int j = 0; j < num2; j++)
		{
			this.Vector2_0[j] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		}
		int num3 = reader.ReadInt32();
		this.Int_3 = new int[num3];
		for (int k = 0; k < num3; k++)
		{
			this.Int_3[k] = reader.ReadInt32();
		}
		this.Float_3 = new float[this.Int_2];
		this.Vector3_1 = new Vector3[this.Int_2];
		this.Quaternion_0 = new Quaternion[this.Int_2];
		this.Float_4 = new float[this.Int_2];
	}

	// Token: 0x060069BE RID: 27070 RVA: 0x001BE734 File Offset: 0x001BC934
	public void InitChilds(IEnumerable<GInterface133> nodes)
	{
		this.List_0.Clear();
		this.List_0.AddRange(nodes);
	}

	// Token: 0x060069BF RID: 27071 RVA: 0x001BE74D File Offset: 0x001BC94D
	public void InitBlend1DParameters(float[] childrenThresholds)
	{
		this.Float_2 = childrenThresholds;
	}

	// Token: 0x060069C0 RID: 27072 RVA: 0x001BE756 File Offset: 0x001BC956
	public void InitDirectBlendParameters(int[] directBlendHashes)
	{
		this.Int_3 = directBlendHashes;
	}

	// Token: 0x060069C1 RID: 27073 RVA: 0x001BE75F File Offset: 0x001BC95F
	public void InitBlend2DParameters(Vector2[] childrenPositions)
	{
		this.Vector2_0 = childrenPositions;
		this.method_0();
	}

	// Token: 0x060069C2 RID: 27074 RVA: 0x0042B274 File Offset: 0x00429474
	public void method_0()
	{
		if (this.EblendType_0 == GClass1452.EBlendType.FreeformDirectional2D)
		{
			for (int i = 0; i < this.Int_2; i++)
			{
				this.Float_5[i] = this.Vector2_0[i].magnitude;
			}
			for (int j = 0; j < this.Int_2; j++)
			{
				for (int k = 0; k < this.Int_2; k++)
				{
					int num = j + k * this.Int_2;
					float num2 = this.Float_5[k] + this.Float_5[j];
					if (num2 > 0f)
					{
						this.Float_6[num] = 2f / num2;
					}
					else
					{
						this.Float_6[num] = 2f / num2;
					}
					float y = (this.Float_5[k] - this.Float_5[j]) * this.Float_6[num];
					if (Math.Abs(this.Float_5[k]) >= Mathf.Epsilon && Math.Abs(this.Float_5[j]) >= Mathf.Epsilon)
					{
						float num3 = this.method_12(this.Vector2_0[j], this.Vector2_0[k]);
						if (this.Vector2_0[j].x * this.Vector2_0[k].y - this.Vector2_0[j].y * this.Vector2_0[k].x < 0f)
						{
							num3 = -num3;
						}
						this.Vector2_2[num] = new Vector2(num3, y);
					}
					else
					{
						this.Vector2_2[num] = new Vector2(0f, y);
					}
				}
			}
		}
		else if (this.EblendType_0 == GClass1452.EBlendType.FreeformCartesian2D)
		{
			for (int l = 0; l < this.Int_2; l++)
			{
				for (int m = 0; m < this.Int_2; m++)
				{
					int num4 = l + m * this.Int_2;
					this.Float_6[num4] = 1f / Vector2.SqrMagnitude(this.Vector2_0[m] - this.Vector2_0[l]);
					this.Vector2_2[num4] = this.Vector2_0[m] - this.Vector2_0[l];
				}
			}
		}
		for (int n = 0; n < this.Int_2 * this.Int_2; n++)
		{
			this.Bool_0[n] = false;
		}
		float num5 = 10000f;
		float num6 = -10000f;
		float num7 = 10000f;
		float num8 = -10000f;
		for (int num9 = 0; num9 < this.Int_2; num9++)
		{
			num5 = Mathf.Min(num5, this.Vector2_0[num9].x);
			num6 = Mathf.Max(num6, this.Vector2_0[num9].x);
			num7 = Mathf.Min(num7, this.Vector2_0[num9].y);
			num8 = Mathf.Max(num8, this.Vector2_0[num9].y);
		}
		float num10 = (num6 - num5) * 0.5f;
		float num11 = (num8 - num7) * 0.5f;
		num5 -= num10;
		num6 += num10;
		num7 -= num11;
		num8 += num11;
		for (int num12 = 0; num12 <= 100; num12++)
		{
			for (int num13 = 0; num13 <= 100; num13++)
			{
				float num14 = (float)num12 * 0.01f;
				float num15 = (float)num13 * 0.01f;
				if (this.EblendType_0 == GClass1452.EBlendType.FreeformDirectional2D)
				{
					this.method_3(num5 * (1f - num14) + num6 * num14, num7 * (1f - num15) + num8 * num15, true);
				}
				else if (this.EblendType_0 == GClass1452.EBlendType.FreeformCartesian2D)
				{
					this.method_4(num5 * (1f - num14) + num6 * num14, num7 * (1f - num15) + num8 * num15, true);
				}
				for (int num16 = 0; num16 < this.Int_2; num16++)
				{
					if (this.Int_4[num16] >= 0)
					{
						this.Bool_0[num16 * this.Int_2 + this.Int_4[num16]] = true;
					}
				}
			}
		}
		for (int num17 = 0; num17 < this.Int_2; num17++)
		{
			List<int> list = new List<int>();
			for (int num18 = 0; num18 < this.Int_2; num18++)
			{
				if (this.Bool_0[num17 * this.Int_2 + num18])
				{
					list.Add(num18);
				}
			}
			this.Int_5[num17] = new int[list.Count];
			for (int num19 = 0; num19 < list.Count; num19++)
			{
				this.Int_5[num17][num19] = list[num19];
			}
		}
	}

	// Token: 0x060069C3 RID: 27075 RVA: 0x001BE76E File Offset: 0x001BC96E
	public Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, GInterface134 parametersCache)
	{
		this.method_1(parametersCache);
		return this.ComputeRootPosition(deltaTime, stateNormalizedTime, parametersCache, this.Float_3);
	}

	// Token: 0x060069C4 RID: 27076 RVA: 0x001BE786 File Offset: 0x001BC986
	public Quaternion ComputeDeltaRotation(float deltaTime, GInterface134 parametersCache)
	{
		this.method_1(parametersCache);
		return this.ComputeDeltaRotation(deltaTime, parametersCache, this.Float_3);
	}

	// Token: 0x060069C5 RID: 27077 RVA: 0x001BE79D File Offset: 0x001BC99D
	public float ComputeClipTime(GInterface134 parametersCache)
	{
		this.method_1(parametersCache);
		return this.ComputeClipTime(parametersCache, this.Float_3);
	}

	// Token: 0x060069C6 RID: 27078 RVA: 0x001BE7B3 File Offset: 0x001BC9B3
	public void ComputeActiveClips(List<GStruct141> nodes, GInterface134 parametersCache)
	{
		this.method_1(parametersCache);
		this.ComputeActiveNodes(nodes, parametersCache, this.Float_3);
	}

	// Token: 0x060069C7 RID: 27079 RVA: 0x0042B740 File Offset: 0x00429940
	public Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, GInterface134 parametersCache, float[] weights)
	{
		for (int i = 0; i < this.Vector3_1.Length; i++)
		{
			if (weights[i] < 0.01f)
			{
				Vector3 vector3_ = GClass1452.Vector3_0;
				this.Vector3_1[i] = vector3_;
			}
			else
			{
				this.Vector3_1[i] = this.List_0[i].ComputeRootPosition(deltaTime, stateNormalizedTime, parametersCache);
			}
		}
		return this.method_9(weights, this.Vector3_1);
	}

	// Token: 0x060069C8 RID: 27080 RVA: 0x0042B7B0 File Offset: 0x004299B0
	public Quaternion ComputeDeltaRotation(float deltaTime, GInterface134 parametersCache, float[] weights)
	{
		for (int i = 0; i < this.Quaternion_0.Length; i++)
		{
			if (Math.Abs(weights[i]) < 0.01f)
			{
				this.Quaternion_0[i] = Quaternion.identity;
			}
			else
			{
				this.Quaternion_0[i] = this.List_0[i].ComputeDeltaRotation(deltaTime, parametersCache);
			}
		}
		return this.method_10(weights, this.Quaternion_0);
	}

	// Token: 0x060069C9 RID: 27081 RVA: 0x0042B820 File Offset: 0x00429A20
	public float ComputeClipTime(GInterface134 parametersCache, float[] weights)
	{
		for (int i = 0; i < this.Float_4.Length; i++)
		{
			if (Math.Abs(weights[i]) < 0.01f)
			{
				this.Float_4[i] = 0f;
			}
			else
			{
				this.Float_4[i] = ((i < this.List_0.Count) ? this.List_0[i].ComputeClipTime(parametersCache) : 0f);
			}
		}
		return this.method_11(weights, this.Float_4);
	}

	// Token: 0x060069CA RID: 27082 RVA: 0x0042B89C File Offset: 0x00429A9C
	public void ComputeActiveNodes(List<GStruct141> nodes, GInterface134 parametersCache, float[] weights)
	{
		for (int i = 0; i < this.Float_4.Length; i++)
		{
			if (weights[i] >= 0.01f)
			{
				this.List_1.Clear();
				float num = weights[i];
				this.List_0[i].ComputeActiveClips(this.List_1, parametersCache);
				for (int j = 0; j < this.List_1.Count; j++)
				{
					GStruct141 gstruct = this.List_1[j];
					gstruct.Weight *= num;
					gstruct.RawWeight = gstruct.Weight;
					this.List_1[j] = gstruct;
				}
				nodes.AddRange(this.List_1);
			}
		}
	}

	// Token: 0x060069CB RID: 27083 RVA: 0x0042B948 File Offset: 0x00429B48
	public void ComputeWeights(float blendValueX, float blendValueY, ref float[] weights)
	{
		switch (this.EblendType_0)
		{
		case GClass1452.EBlendType.Simple1D:
			this.method_6(blendValueX);
			break;
		case GClass1452.EBlendType.FreeformDirectional2D:
			this.method_3(blendValueX, blendValueY, false);
			break;
		case GClass1452.EBlendType.FreeformCartesian2D:
			this.method_4(blendValueX, blendValueY, false);
			break;
		case GClass1452.EBlendType.SimpleDirectional2D:
			this.method_5(blendValueX, blendValueY);
			break;
		case GClass1452.EBlendType.Direct:
			throw new NotImplementedException();
		}
		for (int i = 0; i < this.Int_2; i++)
		{
			weights[i] = this.Float_3[i];
		}
	}

	// Token: 0x060069CC RID: 27084 RVA: 0x0042B9C8 File Offset: 0x00429BC8
	public void method_1(GInterface134 parametersCache)
	{
		switch (this.EblendType_0)
		{
		case GClass1452.EBlendType.Simple1D:
		{
			float parameter = parametersCache.GetParameter(this.ParameterXHash);
			this.method_6(parameter);
			return;
		}
		case GClass1452.EBlendType.FreeformDirectional2D:
		{
			float parameter2 = parametersCache.GetParameter(this.ParameterXHash);
			float parameter3 = parametersCache.GetParameter(this.ParameterYHash);
			this.method_3(parameter2, parameter3, false);
			return;
		}
		case GClass1452.EBlendType.FreeformCartesian2D:
		{
			float parameter4 = parametersCache.GetParameter(this.ParameterXHash);
			float parameter5 = parametersCache.GetParameter(this.ParameterYHash);
			this.method_4(parameter4, parameter5, false);
			return;
		}
		case GClass1452.EBlendType.SimpleDirectional2D:
		{
			float parameter6 = parametersCache.GetParameter(this.ParameterXHash);
			float parameter7 = parametersCache.GetParameter(this.ParameterYHash);
			this.method_5(parameter6, parameter7);
			return;
		}
		case GClass1452.EBlendType.Direct:
			this.method_8(parametersCache);
			return;
		default:
			return;
		}
	}

	// Token: 0x060069CD RID: 27085 RVA: 0x0042BA88 File Offset: 0x00429C88
	public float method_2(int i, int j, Vector2 blendPosition)
	{
		int num = i + j * this.Int_2;
		Vector2 vector = this.Vector2_2[num];
		Vector2 rhs = this.Vector2_1[i];
		rhs.y *= this.Float_6[num];
		if (this.Vector2_0[i] == Vector2.zero)
		{
			vector.x = this.Vector2_1[j].x;
		}
		else if (this.Vector2_0[j] == Vector2.zero)
		{
			vector.x = this.Vector2_1[i].x;
		}
		else if (vector.x == 0f || blendPosition == Vector2.zero)
		{
			rhs.x = vector.x;
		}
		return 1f - Vector2.Dot(vector, rhs) / Vector2.SqrMagnitude(vector);
	}

	// Token: 0x060069CE RID: 27086 RVA: 0x0042BB6C File Offset: 0x00429D6C
	public void method_3(float blendValueX, float blendValueY, bool preCompute = false)
	{
		Vector2 vector = new Vector2(blendValueX, blendValueY);
		float magnitude = vector.magnitude;
		if (vector == Vector2.zero)
		{
			for (int i = 0; i < this.Int_2; i++)
			{
				this.Vector2_1[i] = new Vector2(0f, magnitude - this.Float_5[i]);
			}
		}
		else
		{
			for (int j = 0; j < this.Int_2; j++)
			{
				if (this.Vector2_0[j] == Vector2.zero)
				{
					this.Vector2_1[j] = new Vector2(0f, magnitude - this.Float_5[j]);
				}
				else
				{
					float num = this.method_12(this.Vector2_0[j], vector);
					if (this.Vector2_0[j].x * vector.y - this.Vector2_0[j].y * vector.x < 0f)
					{
						num = -num;
					}
					this.Vector2_1[j] = new Vector2(num, magnitude - this.Float_5[j]);
				}
			}
		}
		if (preCompute)
		{
			int k = 0;
			IL_1BC:
			while (k < this.Int_2)
			{
				float num2 = 1f - Mathf.Abs(this.Vector2_1[k].x) * 0.31830987f;
				this.Int_4[k] = -1;
				for (int l = 0; l < this.Int_2; l++)
				{
					if (k != l)
					{
						float num3 = this.method_2(k, l, vector);
						if (num3 <= 0f)
						{
							this.Int_4[k] = -1;
							IL_1B6:
							k++;
							goto IL_1BC;
						}
						if (num3 < num2)
						{
							this.Int_4[k] = l;
						}
						num2 = Mathf.Min(num2, num3);
					}
				}
				goto IL_1B6;
			}
			return;
		}
		int m = 0;
		IL_25A:
		while (m < this.Int_2)
		{
			float num4 = 1f - Mathf.Abs(this.Vector2_1[m].x) * 0.31830987f;
			for (int n = 0; n < this.Int_5[m].Length; n++)
			{
				int j2 = this.Int_5[m][n];
				float num5 = this.method_2(m, j2, vector);
				if (num5 <= 0f)
				{
					num4 = 0f;
					IL_249:
					this.Float_3[m] = num4;
					m++;
					goto IL_25A;
				}
				num4 = Mathf.Min(num4, num5);
			}
			goto IL_249;
		}
		float num6 = 0f;
		for (int num7 = 0; num7 < this.Int_2; num7++)
		{
			num6 += this.Float_3[num7];
		}
		if (num6 > 0f)
		{
			num6 = 1f / num6;
			for (int num8 = 0; num8 < this.Int_2; num8++)
			{
				this.Float_3[num8] *= num6;
			}
			return;
		}
		float num9 = 1f / (float)this.Int_2;
		for (int num10 = 0; num10 < this.Int_2; num10++)
		{
			this.Float_3[num10] = num9;
		}
	}

	// Token: 0x060069CF RID: 27087 RVA: 0x0042BE70 File Offset: 0x0042A070
	public void method_4(float blendValueX, float blendValueY, bool preCompute = false)
	{
		Vector2 a = new Vector2(blendValueX, blendValueY);
		for (int i = 0; i < this.Int_2; i++)
		{
			this.Vector2_1[i] = a - this.Vector2_0[i];
		}
		if (preCompute)
		{
			int j = 0;
			IL_E7:
			while (j < this.Int_2)
			{
				Vector2 rhs = this.Vector2_1[j];
				float num = 1f;
				this.Int_4[j] = -1;
				for (int k = 0; k < this.Int_2; k++)
				{
					if (j != k)
					{
						int num2 = j + k * this.Int_2;
						Vector2 lhs = this.Vector2_2[num2];
						float num3 = 1f - Vector2.Dot(lhs, rhs) * this.Float_6[num2];
						if (num3 <= 0f)
						{
							this.Int_4[j] = -1;
							IL_E3:
							j++;
							goto IL_E7;
						}
						if (num3 < num)
						{
							this.Int_4[j] = k;
						}
						num = Mathf.Min(num, num3);
					}
				}
				goto IL_E3;
			}
			return;
		}
		int l = 0;
		IL_1A6:
		while (l < this.Int_2)
		{
			Vector2 rhs2 = this.Vector2_1[l];
			float num4 = 1f;
			for (int m = 0; m < this.Int_5[l].Length; m++)
			{
				int num5 = this.Int_5[l][m];
				if (l != num5)
				{
					int num6 = l + num5 * this.Int_2;
					Vector2 lhs2 = this.Vector2_2[num6];
					float num7 = 1f - Vector2.Dot(lhs2, rhs2) * this.Float_6[num6];
					if (num7 < 0f)
					{
						num4 = 0f;
						IL_195:
						this.Float_3[l] = num4;
						l++;
						goto IL_1A6;
					}
					num4 = Mathf.Min(num4, num7);
				}
			}
			goto IL_195;
		}
		float num8 = 0f;
		for (int n = 0; n < this.Int_2; n++)
		{
			num8 += this.Float_3[n];
		}
		num8 = 1f / num8;
		for (int num9 = 0; num9 < this.Int_2; num9++)
		{
			this.Float_3[num9] *= num8;
		}
	}

	// Token: 0x060069D0 RID: 27088 RVA: 0x0042C088 File Offset: 0x0042A288
	public void method_5(float blendValueX, float blendValueY)
	{
		Vector2 vector = new Vector2(blendValueX, blendValueY);
		for (int i = 0; i < this.Int_2; i++)
		{
			this.Float_3[i] = 0f;
		}
		if (this.Int_2 < 2)
		{
			if (this.Int_2 == 1)
			{
				this.Float_3[0] = 1f;
			}
			return;
		}
		if (vector == Vector2.zero)
		{
			for (int j = 0; j < this.Int_2; j++)
			{
				if (!(this.Vector2_0[j] != Vector2.zero))
				{
					this.Float_3[j] = 1f;
					return;
				}
			}
			float num = 1f / (float)this.Int_2;
			for (int k = 0; k < this.Int_2; k++)
			{
				this.Float_3[k] = num;
			}
			return;
		}
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		float num5 = -100000f;
		float num6 = -100000f;
		for (int l = 0; l < this.Int_2; l++)
		{
			if (this.Vector2_0[l] == Vector2.zero)
			{
				if (num4 >= 0)
				{
					return;
				}
				num4 = l;
			}
			else
			{
				Vector2 normalized = this.Vector2_0[l].normalized;
				float num7 = Vector2.Dot(normalized, vector);
				if (normalized.x * vector.y - normalized.y * vector.x > 0f)
				{
					if (num7 > num6)
					{
						num6 = num7;
						num2 = l;
					}
				}
				else if (num7 > num5)
				{
					num5 = num7;
					num3 = l;
				}
			}
		}
		float num11;
		if (num2 >= 0 && num3 >= 0)
		{
			Vector2 vector2 = this.Vector2_0[num2];
			Vector2 vector3 = this.Vector2_0[num3];
			float num8 = vector3.y * vector2.x - vector3.x * vector2.y;
			float num9 = (vector3.y * blendValueX - vector3.x * blendValueY) / num8;
			float num10 = (vector2.x * blendValueY - vector2.y * blendValueX) / num8;
			num11 = 1f - num9 - num10;
			if (num11 < 0f)
			{
				num11 = 0f;
				float num12 = num9 + num10;
				num9 /= num12;
				num10 /= num12;
			}
			else if (num11 > 1f)
			{
				num11 = 1f;
				num9 = 0f;
				num10 = 0f;
			}
			this.Float_3[num2] = num9;
			this.Float_3[num3] = num10;
		}
		else
		{
			num11 = 1f;
		}
		if (num4 >= 0)
		{
			this.Float_3[num4] = num11;
			return;
		}
		float num13 = 1f / (float)this.Int_2;
		for (int m = 0; m < this.Int_2; m++)
		{
			this.Float_3[m] += num13 * num11;
		}
	}

	// Token: 0x060069D1 RID: 27089 RVA: 0x0042C348 File Offset: 0x0042A548
	public void method_6(float blendValue)
	{
		for (int i = 0; i < this.Int_2; i++)
		{
			this.Float_3[i] = this.method_7(i, blendValue);
		}
	}

	// Token: 0x060069D2 RID: 27090 RVA: 0x0042C378 File Offset: 0x0042A578
	public float method_7(int index, float blend)
	{
		if (blend >= this.Float_2[index])
		{
			if (index + 1 == this.Int_2)
			{
				return 1f;
			}
			if (this.Float_2[index + 1] < blend)
			{
				return 0f;
			}
			if (Math.Abs(this.Float_2[index] - this.Float_2[index + 1]) > Mathf.Epsilon)
			{
				return (blend - this.Float_2[index + 1]) / (this.Float_2[index] - this.Float_2[index + 1]);
			}
			return 1f;
		}
		else
		{
			if (index == 0)
			{
				return 1f;
			}
			if (this.Float_2[index - 1] > blend)
			{
				return 0f;
			}
			if (Math.Abs(this.Float_2[index] - this.Float_2[index - 1]) > Mathf.Epsilon)
			{
				return (blend - this.Float_2[index - 1]) / (this.Float_2[index] - this.Float_2[index - 1]);
			}
			return 1f;
		}
	}

	// Token: 0x060069D3 RID: 27091 RVA: 0x0042C45C File Offset: 0x0042A65C
	public void method_8(GInterface134 allParameters)
	{
		for (int i = 0; i < this.Int_2; i++)
		{
			this.Float_3[i] = allParameters.GetParameter(this.Int_3[i]);
		}
	}

	// Token: 0x060069D4 RID: 27092 RVA: 0x0042C490 File Offset: 0x0042A690
	public Vector3 method_9(in float[] childBlends, in Vector3[] childRootPositions)
	{
		Vector3 vector3_ = GClass1452.Vector3_0;
		for (int i = 0; i < childBlends.Length; i++)
		{
			float num = childBlends[i];
			if (num >= 0.01f)
			{
				Vector3 vector = childRootPositions[i];
				vector3_.x += vector.x * num;
				vector3_.y += vector.y * num;
				vector3_.z += vector.z * num;
			}
		}
		return vector3_;
	}

	// Token: 0x060069D5 RID: 27093 RVA: 0x0042C504 File Offset: 0x0042A704
	public Quaternion method_10(in float[] childBlends, in Quaternion[] childRotations)
	{
		Quaternion quaternion = new Quaternion(0f, 0f, 0f, 0f);
		float num = 0f;
		for (int i = 0; i < childBlends.Length; i++)
		{
			float num2 = childBlends[i];
			if (num2 >= 0.01f)
			{
				Quaternion quaternion2 = childRotations[i];
				float num3 = ((Quaternion.Dot(quaternion, quaternion2) < 0f) ? -1f : 1f) * num2;
				num += num2;
				quaternion.x += quaternion2.x * num3;
				quaternion.y += quaternion2.y * num3;
				quaternion.z += quaternion2.z * num3;
				quaternion.w += quaternion2.w * num3;
			}
		}
		quaternion.w += Mathf.Clamp01(1f - num);
		return Quaternion.Normalize(quaternion);
	}

	// Token: 0x060069D6 RID: 27094 RVA: 0x0042C5F8 File Offset: 0x0042A7F8
	public float method_11(in float[] childBlends, in float[] childClipTimes)
	{
		float num = 0f;
		for (int i = 0; i < childBlends.Length; i++)
		{
			num += childClipTimes[i] * childBlends[i];
		}
		return num;
	}

	// Token: 0x060069D7 RID: 27095 RVA: 0x001BE7CA File Offset: 0x001BC9CA
	public float method_12(Vector2 lhs, Vector2 rhs)
	{
		return Mathf.Acos(Mathf.Min(1f, Mathf.Max(-1f, Vector2.Dot(lhs, rhs) / (lhs.magnitude * rhs.magnitude))));
	}

	// Token: 0x04005D13 RID: 23827
	[NonSerialized]
	public const float Float_0 = 0.31830987f;

	// Token: 0x04005D14 RID: 23828
	[NonSerialized]
	public const float Float_1 = 0.01f;

	// Token: 0x04005D15 RID: 23829
	[NonSerialized]
	public static Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04005D16 RID: 23830
	[NonSerialized]
	public string String_0;

	// Token: 0x04005D17 RID: 23831
	[NonSerialized]
	public List<GInterface133> List_0 = new List<GInterface133>();

	// Token: 0x04005D18 RID: 23832
	[NonSerialized]
	public List<GStruct141> List_1 = new List<GStruct141>(15);

	// Token: 0x04005D19 RID: 23833
	[NonSerialized]
	public GClass1452.EBlendType EblendType_0;

	// Token: 0x04005D1A RID: 23834
	[NonSerialized]
	public int Int_0;

	// Token: 0x04005D1B RID: 23835
	[NonSerialized]
	public int Int_1;

	// Token: 0x04005D1C RID: 23836
	[NonSerialized]
	public int Int_2;

	// Token: 0x04005D1D RID: 23837
	[NonSerialized]
	public float[] Float_2;

	// Token: 0x04005D1E RID: 23838
	[NonSerialized]
	public Vector2[] Vector2_0;

	// Token: 0x04005D1F RID: 23839
	[NonSerialized]
	public int[] Int_3;

	// Token: 0x04005D20 RID: 23840
	[NonSerialized]
	public float[] Float_3;

	// Token: 0x04005D21 RID: 23841
	[NonSerialized]
	public Vector3[] Vector3_1;

	// Token: 0x04005D22 RID: 23842
	[NonSerialized]
	public Quaternion[] Quaternion_0;

	// Token: 0x04005D23 RID: 23843
	[NonSerialized]
	public float[] Float_4;

	// Token: 0x04005D24 RID: 23844
	[NonSerialized]
	public Vector2[] Vector2_1;

	// Token: 0x04005D25 RID: 23845
	[NonSerialized]
	public float[] Float_5;

	// Token: 0x04005D26 RID: 23846
	[NonSerialized]
	public Vector2[] Vector2_2;

	// Token: 0x04005D27 RID: 23847
	[NonSerialized]
	public float[] Float_6;

	// Token: 0x04005D28 RID: 23848
	[NonSerialized]
	public int[] Int_4;

	// Token: 0x04005D29 RID: 23849
	[NonSerialized]
	public bool[] Bool_0;

	// Token: 0x04005D2A RID: 23850
	[NonSerialized]
	public int[][] Int_5;

	// Token: 0x04005D2B RID: 23851
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002786 RID: 10118
	public enum EBlendType : byte
	{
		// Token: 0x0400E57D RID: 58749
		None,
		// Token: 0x0400E57E RID: 58750
		Simple1D,
		// Token: 0x0400E57F RID: 58751
		FreeformDirectional2D,
		// Token: 0x0400E580 RID: 58752
		FreeformCartesian2D,
		// Token: 0x0400E581 RID: 58753
		SimpleDirectional2D,
		// Token: 0x0400E582 RID: 58754
		Direct
	}
}
