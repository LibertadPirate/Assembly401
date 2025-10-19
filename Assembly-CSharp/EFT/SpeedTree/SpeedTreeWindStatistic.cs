using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.SpeedTree
{
	// Token: 0x02001541 RID: 5441
	public class SpeedTreeWindStatistic : MonoBehaviour
	{
		// Token: 0x17001A37 RID: 6711
		// (get) Token: 0x0600ACB4 RID: 44212 RVA: 0x001EAC96 File Offset: 0x001E8E96
		// (set) Token: 0x0600ACB5 RID: 44213 RVA: 0x001EAC9E File Offset: 0x001E8E9E
		public TreeWind.BaseTreeData BaseMinWindData { get; set; }

		// Token: 0x17001A38 RID: 6712
		// (get) Token: 0x0600ACB6 RID: 44214 RVA: 0x001EACA7 File Offset: 0x001E8EA7
		// (set) Token: 0x0600ACB7 RID: 44215 RVA: 0x001EACAF File Offset: 0x001E8EAF
		public TreeWind.BaseTreeData BaseMaxWindData { get; set; }

		// Token: 0x17001A39 RID: 6713
		// (get) Token: 0x0600ACB8 RID: 44216 RVA: 0x001EACB8 File Offset: 0x001E8EB8
		// (set) Token: 0x0600ACB9 RID: 44217 RVA: 0x001EACC0 File Offset: 0x001E8EC0
		public TreeWind.FactorTreeData MinWindData { get; set; }

		// Token: 0x17001A3A RID: 6714
		// (get) Token: 0x0600ACBA RID: 44218 RVA: 0x001EACC9 File Offset: 0x001E8EC9
		// (set) Token: 0x0600ACBB RID: 44219 RVA: 0x001EACD1 File Offset: 0x001E8ED1
		public TreeWind.FactorTreeData MaxWindData { get; set; }

		// Token: 0x0600ACBC RID: 44220 RVA: 0x001EACDA File Offset: 0x001E8EDA
		public void RecordTick()
		{
			if (this.renderer_0 == null)
			{
				this.renderer_0 = base.GetComponent<Renderer>();
				this.materialPropertyBlock_0 = new MaterialPropertyBlock();
			}
			this.renderer_0.GetPropertyBlock(this.materialPropertyBlock_0);
			this.method_2();
		}

		// Token: 0x0600ACBD RID: 44221 RVA: 0x001EAD18 File Offset: 0x001E8F18
		public void SaveAsMinWindData()
		{
			this.BaseMinWindData = this.method_0();
			this.MinWindData = this.method_1();
		}

		// Token: 0x0600ACBE RID: 44222 RVA: 0x001EAD32 File Offset: 0x001E8F32
		public void SaveAsMaxWindData()
		{
			this.BaseMaxWindData = this.method_0();
			this.MaxWindData = this.method_1();
		}

		// Token: 0x0600ACBF RID: 44223 RVA: 0x00503BB8 File Offset: 0x00501DB8
		public TreeWind.BaseTreeData method_0()
		{
			this.method_4();
			TreeWind.BaseTreeData result = new TreeWind.BaseTreeData
			{
				_ST_WindGlobal = this.list_1.First<Vector4>(),
				_ST_WindBranch = this.list_2.First<Vector4>(),
				_ST_WindBranchTwitch = this.list_3.First<Vector4>(),
				_ST_WindBranchWhip = this.list_4.First<Vector4>(),
				_ST_WindBranchAnchor = this.list_5.First<Vector4>(),
				_ST_WindBranchAdherences = this.list_6.First<Vector4>(),
				_ST_WindTurbulences = this.list_7.First<Vector4>(),
				_ST_WindLeaf1Ripple = this.list_8.First<Vector4>(),
				_ST_WindLeaf1Tumble = this.list_9.First<Vector4>(),
				_ST_WindLeaf1Twitch = this.list_10.First<Vector4>(),
				_ST_WindLeaf2Ripple = this.list_11.First<Vector4>(),
				_ST_WindLeaf2Tumble = this.list_12.First<Vector4>(),
				_ST_WindLeaf2Twitch = this.list_13.First<Vector4>(),
				_ST_WindFrondRipple = this.list_14.First<Vector4>()
			};
			if (this.renderer_0 is BillboardRenderer)
			{
				result._ST_WindGlobal.x = 1f;
				result._ST_WindGlobal.y = 1f;
			}
			return result;
		}

		// Token: 0x0600ACC0 RID: 44224 RVA: 0x00503D04 File Offset: 0x00501F04
		public TreeWind.FactorTreeData method_1()
		{
			this.method_4();
			TreeWind.FactorTreeData result = default(TreeWind.FactorTreeData);
			float d = this.list_15.Last<float>() - this.list_15.First<float>();
			Vector4 vector = (this.list_1.Last<Vector4>() - this.list_1.First<Vector4>()) / d;
			result._ST_WindGlobal_B = vector;
			vector = (this.list_2.Last<Vector4>() - this.list_2.First<Vector4>()) / d;
			result._ST_WindBranch_B = vector;
			vector = (this.list_8.Last<Vector4>() - this.list_8.First<Vector4>()) / d;
			result._ST_WindLeaf1Ripple_B = vector;
			vector = (this.list_9.Last<Vector4>() - this.list_9.First<Vector4>()) / d;
			result._ST_WindLeaf1Tumble_B = vector;
			vector = (this.list_10.Last<Vector4>() - this.list_10.First<Vector4>()) / d;
			result._ST_WindLeaf1Twitch_B = vector;
			vector = (this.list_11.Last<Vector4>() - this.list_11.First<Vector4>()) / d;
			result._ST_WindLeaf2Ripple_B = vector;
			vector = (this.list_12.Last<Vector4>() - this.list_12.First<Vector4>()) / d;
			result._ST_WindLeaf2Tumble_B = vector;
			vector = (this.list_13.Last<Vector4>() - this.list_13.First<Vector4>()) / d;
			result._ST_WindLeaf2Twitch_B = vector;
			vector = (this.list_14.Last<Vector4>() - this.list_14.First<Vector4>()) / d;
			result._ST_WindFrondRipple_B = vector;
			return result;
		}

		// Token: 0x0600ACC1 RID: 44225 RVA: 0x00503EB4 File Offset: 0x005020B4
		public void method_2()
		{
			this.list_0.Add(this.materialPropertyBlock_0.GetVector("_ST_WindVector"));
			this.list_1.Add(this.materialPropertyBlock_0.GetVector("_ST_WindGlobal"));
			this.list_2.Add(this.materialPropertyBlock_0.GetVector("_ST_WindBranch"));
			this.list_3.Add(this.materialPropertyBlock_0.GetVector("_ST_WindBranchTwitch"));
			this.list_4.Add(this.materialPropertyBlock_0.GetVector("_ST_WindBranchWhip"));
			this.list_5.Add(this.materialPropertyBlock_0.GetVector("_ST_WindBranchAnchor"));
			this.list_6.Add(this.materialPropertyBlock_0.GetVector("_ST_WindBranchAdherences"));
			this.list_7.Add(this.materialPropertyBlock_0.GetVector("_ST_WindTurbulences"));
			this.list_8.Add(this.materialPropertyBlock_0.GetVector("_ST_WindLeaf1Ripple"));
			this.list_9.Add(this.materialPropertyBlock_0.GetVector("_ST_WindLeaf1Tumble"));
			this.list_10.Add(this.materialPropertyBlock_0.GetVector("_ST_WindLeaf1Twitch"));
			this.list_11.Add(this.materialPropertyBlock_0.GetVector("_ST_WindLeaf2Ripple"));
			this.list_12.Add(this.materialPropertyBlock_0.GetVector("_ST_WindLeaf2Tumble"));
			this.list_13.Add(this.materialPropertyBlock_0.GetVector("_ST_WindLeaf2Twitch"));
			this.list_14.Add(this.materialPropertyBlock_0.GetVector("_ST_WindFrondRipple"));
			this.list_15.Add(Time.time);
		}

		// Token: 0x0600ACC2 RID: 44226 RVA: 0x00504068 File Offset: 0x00502268
		public void ExportToFile(string path)
		{
			StreamWriter streamWriter = new StreamWriter(path, true);
			streamWriter.Write(Environment.NewLine + Environment.NewLine + "Name: " + base.gameObject.name);
			this.method_3(streamWriter, this.list_0, "_ST_WindVector");
			this.method_3(streamWriter, this.list_1, "_ST_WindGlobal");
			this.method_3(streamWriter, this.list_2, "_ST_WindBranch");
			this.method_3(streamWriter, this.list_3, "_ST_WindBranchTwitch");
			this.method_3(streamWriter, this.list_4, "_ST_WindBranchWhip");
			this.method_3(streamWriter, this.list_5, "_ST_WindBranchAnchor");
			this.method_3(streamWriter, this.list_6, "_ST_WindBranchAdherences");
			this.method_3(streamWriter, this.list_7, "_ST_WindTurbulences");
			this.method_3(streamWriter, this.list_8, "_ST_WindLeaf1Ripple");
			this.method_3(streamWriter, this.list_9, "_ST_WindLeaf1Tumble");
			this.method_3(streamWriter, this.list_10, "_ST_WindLeaf1Twitch");
			this.method_3(streamWriter, this.list_11, "_ST_WindLeaf2Ripple");
			this.method_3(streamWriter, this.list_12, "_ST_WindLeaf2Tumble");
			this.method_3(streamWriter, this.list_13, "_ST_WindLeaf2Twitch");
			this.method_3(streamWriter, this.list_14, "_ST_WindFrondRipple");
			streamWriter.WriteLine(Environment.NewLine + base.gameObject.name + " Factors:");
			float d = this.list_15.Last<float>() - this.list_15.First<float>();
			Vector4 vector = (this.list_0.Last<Vector4>() - this.list_0.First<Vector4>()) / d;
			TextWriter textWriter = streamWriter;
			string str = "_ST_WindVector:";
			Vector4 vector2 = vector;
			textWriter.WriteLine(str + vector2.ToString());
			vector = (this.list_1.Last<Vector4>() - this.list_1.First<Vector4>()) / d;
			TextWriter textWriter2 = streamWriter;
			string str2 = "_ST_WindGlobal:";
			vector2 = vector;
			textWriter2.WriteLine(str2 + vector2.ToString());
			vector = (this.list_2.Last<Vector4>() - this.list_2.First<Vector4>()) / d;
			TextWriter textWriter3 = streamWriter;
			string str3 = "_ST_WindBranch:";
			vector2 = vector;
			textWriter3.WriteLine(str3 + vector2.ToString());
			vector = (this.list_3.Last<Vector4>() - this.list_3.First<Vector4>()) / d;
			TextWriter textWriter4 = streamWriter;
			string str4 = "_ST_WindBranchTwitch:";
			vector2 = vector;
			textWriter4.WriteLine(str4 + vector2.ToString());
			vector = (this.list_4.Last<Vector4>() - this.list_4.First<Vector4>()) / d;
			TextWriter textWriter5 = streamWriter;
			string str5 = "_ST_WindBranchWhip:";
			vector2 = vector;
			textWriter5.WriteLine(str5 + vector2.ToString());
			vector = (this.list_6.Last<Vector4>() - this.list_6.First<Vector4>()) / d;
			TextWriter textWriter6 = streamWriter;
			string str6 = "_ST_WindBranchAdherences:";
			vector2 = vector;
			textWriter6.WriteLine(str6 + vector2.ToString());
			vector = (this.list_7.Last<Vector4>() - this.list_7.First<Vector4>()) / d;
			TextWriter textWriter7 = streamWriter;
			string str7 = "_ST_WindTurbulences:";
			vector2 = vector;
			textWriter7.WriteLine(str7 + vector2.ToString());
			vector = (this.list_8.Last<Vector4>() - this.list_8.First<Vector4>()) / d;
			TextWriter textWriter8 = streamWriter;
			string str8 = "_ST_WindLeaf1Ripple:";
			vector2 = vector;
			textWriter8.WriteLine(str8 + vector2.ToString());
			vector = (this.list_9.Last<Vector4>() - this.list_9.First<Vector4>()) / d;
			TextWriter textWriter9 = streamWriter;
			string str9 = "_ST_WindLeaf1Tumble:";
			vector2 = vector;
			textWriter9.WriteLine(str9 + vector2.ToString());
			vector = (this.list_10.Last<Vector4>() - this.list_10.First<Vector4>()) / d;
			TextWriter textWriter10 = streamWriter;
			string str10 = "_ST_WindLeaf1Twitch:";
			vector2 = vector;
			textWriter10.WriteLine(str10 + vector2.ToString());
			vector = (this.list_11.Last<Vector4>() - this.list_11.First<Vector4>()) / d;
			TextWriter textWriter11 = streamWriter;
			string str11 = "_ST_WindLeaf2Ripple:";
			vector2 = vector;
			textWriter11.WriteLine(str11 + vector2.ToString());
			vector = (this.list_12.Last<Vector4>() - this.list_12.First<Vector4>()) / d;
			TextWriter textWriter12 = streamWriter;
			string str12 = "_ST_WindLeaf2Tumble:";
			vector2 = vector;
			textWriter12.WriteLine(str12 + vector2.ToString());
			vector = (this.list_13.Last<Vector4>() - this.list_13.First<Vector4>()) / d;
			TextWriter textWriter13 = streamWriter;
			string str13 = "_ST_WindLeaf2Twitch:";
			vector2 = vector;
			textWriter13.WriteLine(str13 + vector2.ToString());
			vector = (this.list_14.Last<Vector4>() - this.list_14.First<Vector4>()) / d;
			TextWriter textWriter14 = streamWriter;
			string str14 = "_ST_WindFrondRipple:";
			vector2 = vector;
			textWriter14.WriteLine(str14 + vector2.ToString());
			streamWriter.Close();
		}

		// Token: 0x0600ACC3 RID: 44227 RVA: 0x0050457C File Offset: 0x0050277C
		public void method_3(StreamWriter writer, List<Vector4> data, string varName)
		{
			writer.WriteLine(Environment.NewLine + varName + ":");
			writer.Write("x:");
			float a = 0f;
			for (int i = 0; i < this.list_15.Count; i++)
			{
				float x = data[i].x;
				if (!Mathf.Approximately(a, x))
				{
					a = x;
					writer.Write(string.Format("{0}; ", x));
				}
			}
			writer.Write(Environment.NewLine + "y:");
			a = 0f;
			for (int j = 0; j < this.list_15.Count; j++)
			{
				float y = data[j].y;
				if (!Mathf.Approximately(a, y))
				{
					a = y;
					writer.Write(string.Format("{0}; ", y));
				}
			}
			writer.Write(Environment.NewLine + "z:");
			a = 0f;
			for (int k = 0; k < this.list_15.Count; k++)
			{
				float z = data[k].z;
				if (!Mathf.Approximately(a, z))
				{
					a = z;
					writer.Write(string.Format("{0}; ", z));
				}
			}
			writer.Write(Environment.NewLine + "w:");
			a = 0f;
			for (int l = 0; l < this.list_15.Count; l++)
			{
				float w = data[l].w;
				if (!Mathf.Approximately(a, w))
				{
					a = w;
					writer.Write(string.Format("{0}; ", w));
				}
			}
		}

		// Token: 0x0600ACC4 RID: 44228 RVA: 0x00504728 File Offset: 0x00502928
		public void method_4()
		{
			for (int i = 0; i < this.list_15.Count; i++)
			{
				this.list_0[i] = this.method_5(this.list_0[i]);
				this.list_1[i] = this.method_5(this.list_1[i]);
				this.list_2[i] = this.method_5(this.list_2[i]);
				this.list_3[i] = this.method_5(this.list_3[i]);
				this.list_4[i] = this.method_5(this.list_4[i]);
				this.list_5[i] = this.method_5(this.list_5[i]);
				this.list_6[i] = this.method_5(this.list_6[i]);
				this.list_7[i] = this.method_5(this.list_7[i]);
				this.list_8[i] = this.method_5(this.list_8[i]);
				this.list_9[i] = this.method_5(this.list_9[i]);
				this.list_10[i] = this.method_5(this.list_10[i]);
				this.list_11[i] = this.method_5(this.list_11[i]);
				this.list_12[i] = this.method_5(this.list_12[i]);
				this.list_13[i] = this.method_5(this.list_13[i]);
				this.list_14[i] = this.method_5(this.list_14[i]);
			}
		}

		// Token: 0x0600ACC5 RID: 44229 RVA: 0x00504914 File Offset: 0x00502B14
		public Vector4 method_5(Vector4 vec)
		{
			float num = 1E-05f;
			if (float.IsNaN(vec.x))
			{
				vec = new Vector4(num, vec.y, vec.z, vec.w);
				Debug.LogWarning("isNan");
			}
			if (float.IsNaN(vec.y))
			{
				vec = new Vector4(vec.x, num, vec.z, vec.w);
				Debug.LogWarning("isNan");
			}
			if (float.IsNaN(vec.z))
			{
				vec = new Vector4(vec.x, vec.y, num, vec.w);
				Debug.LogWarning("isNan");
			}
			if (float.IsNaN(vec.w))
			{
				vec = new Vector4(vec.x, vec.y, vec.z, num);
				Debug.LogWarning("isNan");
			}
			return vec;
		}

		// Token: 0x0600ACC6 RID: 44230 RVA: 0x005049EC File Offset: 0x00502BEC
		public void ClearStatisticData()
		{
			this.list_1.Clear();
			this.list_2.Clear();
			this.list_3.Clear();
			this.list_4.Clear();
			this.list_5.Clear();
			this.list_6.Clear();
			this.list_7.Clear();
			this.list_8.Clear();
			this.list_9.Clear();
			this.list_10.Clear();
			this.list_11.Clear();
			this.list_12.Clear();
			this.list_13.Clear();
			this.list_14.Clear();
			this.list_15.Clear();
		}

		// Token: 0x04008AED RID: 35565
		[CompilerGenerated]
		private TreeWind.BaseTreeData baseTreeData_0;

		// Token: 0x04008AEE RID: 35566
		[CompilerGenerated]
		private TreeWind.BaseTreeData baseTreeData_1;

		// Token: 0x04008AEF RID: 35567
		[CompilerGenerated]
		private TreeWind.FactorTreeData factorTreeData_0;

		// Token: 0x04008AF0 RID: 35568
		[CompilerGenerated]
		private TreeWind.FactorTreeData factorTreeData_1;

		// Token: 0x04008AF1 RID: 35569
		private List<Vector4> list_0 = new List<Vector4>();

		// Token: 0x04008AF2 RID: 35570
		private List<Vector4> list_1 = new List<Vector4>();

		// Token: 0x04008AF3 RID: 35571
		private List<Vector4> list_2 = new List<Vector4>();

		// Token: 0x04008AF4 RID: 35572
		private List<Vector4> list_3 = new List<Vector4>();

		// Token: 0x04008AF5 RID: 35573
		private List<Vector4> list_4 = new List<Vector4>();

		// Token: 0x04008AF6 RID: 35574
		private List<Vector4> list_5 = new List<Vector4>();

		// Token: 0x04008AF7 RID: 35575
		private List<Vector4> list_6 = new List<Vector4>();

		// Token: 0x04008AF8 RID: 35576
		private List<Vector4> list_7 = new List<Vector4>();

		// Token: 0x04008AF9 RID: 35577
		private List<Vector4> list_8 = new List<Vector4>();

		// Token: 0x04008AFA RID: 35578
		private List<Vector4> list_9 = new List<Vector4>();

		// Token: 0x04008AFB RID: 35579
		private List<Vector4> list_10 = new List<Vector4>();

		// Token: 0x04008AFC RID: 35580
		private List<Vector4> list_11 = new List<Vector4>();

		// Token: 0x04008AFD RID: 35581
		private List<Vector4> list_12 = new List<Vector4>();

		// Token: 0x04008AFE RID: 35582
		private List<Vector4> list_13 = new List<Vector4>();

		// Token: 0x04008AFF RID: 35583
		private List<Vector4> list_14 = new List<Vector4>();

		// Token: 0x04008B00 RID: 35584
		private List<float> list_15 = new List<float>();

		// Token: 0x04008B01 RID: 35585
		private MaterialPropertyBlock materialPropertyBlock_0;

		// Token: 0x04008B02 RID: 35586
		private Renderer renderer_0;
	}
}
