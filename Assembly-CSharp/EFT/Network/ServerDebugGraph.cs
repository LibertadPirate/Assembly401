using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Network
{
	// Token: 0x02001887 RID: 6279
	public class ServerDebugGraph : MonoBehaviour
	{
		// Token: 0x17001F5B RID: 8027
		// (get) Token: 0x0600C490 RID: 50320 RVA: 0x001F9BAC File Offset: 0x001F7DAC
		public static ServerDebugGraph Instance
		{
			get
			{
				if (ServerDebugGraph.serverDebugGraph_0 == null)
				{
					ServerDebugGraph serverDebugGraph = new GameObject().AddComponent<ServerDebugGraph>();
					serverDebugGraph.name = "ServerDebugGraph";
					ServerDebugGraph.serverDebugGraph_0 = serverDebugGraph;
				}
				return ServerDebugGraph.serverDebugGraph_0;
			}
		}

		// Token: 0x0600C491 RID: 50321 RVA: 0x001F9BDA File Offset: 0x001F7DDA
		public void AddValue(int value, Color color, Vector3 position, Vector2 size)
		{
			this.AddValue(value, color, position, size, int.MinValue, int.MaxValue);
		}

		// Token: 0x0600C492 RID: 50322 RVA: 0x001F9BF1 File Offset: 0x001F7DF1
		public void AddValue(int value, Color color, Vector3 position, Vector2 size, int min, int max)
		{
			this.gclass3094_0.PushFront(new ValueTuple<int, Color>(value, color));
			this.vector3_0 = position;
			this.vector2_0 = size;
			this.int_0 = min;
			this.int_1 = max;
		}

		// Token: 0x0600C493 RID: 50323 RVA: 0x005497CC File Offset: 0x005479CC
		public void OnDrawGizmos()
		{
			Gizmos.color = Color.white;
			Vector3 vector = this.vector3_0;
			Vector3 vector2 = vector + Vector3.right * this.vector2_0.x;
			Vector3 vector3 = vector2 + Vector3.back * this.vector2_0.y;
			Vector3 vector4 = vector3 + Vector3.left * this.vector2_0.x;
			Gizmos.DrawLine(vector, vector2);
			Gizmos.DrawLine(vector2, vector3);
			Gizmos.DrawLine(vector3, vector4);
			Gizmos.DrawLine(vector4, vector);
			if (this.gclass3094_0.IsEmpty)
			{
				return;
			}
			int num;
			if (this.int_0 != -2147483648)
			{
				num = this.int_0;
			}
			else
			{
				num = this.gclass3094_0.Min(new Func<ValueTuple<int, Color>, int>(ServerDebugGraph.Class2270.class2270_0.method_0));
			}
			int num2 = num;
			int num3;
			if (this.int_1 != 2147483647)
			{
				num3 = this.int_1;
			}
			else
			{
				num3 = this.gclass3094_0.Max(new Func<ValueTuple<int, Color>, int>(ServerDebugGraph.Class2270.class2270_0.method_1));
			}
			int num4 = num3;
			if (num2 == num4)
			{
				return;
			}
			float num5 = -this.vector2_0.y / (float)(num4 - num2);
			float d = this.vector2_0.x / (float)(this.gclass3094_0.Count<ValueTuple<int, Color>>() - 1);
			this.list_0.Clear();
			for (int i = 0; i < this.gclass3094_0.Count<ValueTuple<int, Color>>(); i++)
			{
				this.list_0.Add(new ValueTuple<Vector3, Color>(vector4 + Vector3.back * ((float)(this.gclass3094_0[i].Item1 - num2) * num5) + Vector3.right * (float)i * d, this.gclass3094_0[i].Item2));
			}
			ValueTuple<Vector3, Color> valueTuple = this.list_0.First<ValueTuple<Vector3, Color>>();
			for (int j = 1; j < this.list_0.Count; j++)
			{
				Gizmos.color = valueTuple.Item2;
				Gizmos.DrawLine(valueTuple.Item1, this.list_0[j].Item1);
				valueTuple = this.list_0[j];
			}
		}

		// Token: 0x04009B18 RID: 39704
		private static ServerDebugGraph serverDebugGraph_0;

		// Token: 0x04009B19 RID: 39705
		private GClass3094<ValueTuple<int, Color>> gclass3094_0 = new GClass3094<ValueTuple<int, Color>>(512);

		// Token: 0x04009B1A RID: 39706
		private List<ValueTuple<Vector3, Color>> list_0 = new List<ValueTuple<Vector3, Color>>(512);

		// Token: 0x04009B1B RID: 39707
		private Vector3 vector3_0;

		// Token: 0x04009B1C RID: 39708
		private Vector2 vector2_0;

		// Token: 0x04009B1D RID: 39709
		private Color color_0;

		// Token: 0x04009B1E RID: 39710
		private int int_0;

		// Token: 0x04009B1F RID: 39711
		private int int_1;

		// Token: 0x020030C3 RID: 12483
		[CompilerGenerated]
		[Serializable]
		public class Class2270
		{
			// Token: 0x06013D89 RID: 81289 RVA: 0x0024F87D File Offset: 0x0024DA7D
			public int method_0(ValueTuple<int, Color> v)
			{
				return v.Item1;
			}

			// Token: 0x06013D8A RID: 81290 RVA: 0x0024F885 File Offset: 0x0024DA85
			public int method_1(ValueTuple<int, Color> v)
			{
				return v.Item1;
			}

			// Token: 0x040108E4 RID: 67812
			public static readonly ServerDebugGraph.Class2270 class2270_0 = new ServerDebugGraph.Class2270();

			// Token: 0x040108E5 RID: 67813
			public static Func<ValueTuple<int, Color>, int> func_0;

			// Token: 0x040108E6 RID: 67814
			public static Func<ValueTuple<int, Color>, int> func_1;
		}
	}
}
