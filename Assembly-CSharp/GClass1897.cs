using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200100C RID: 4108
public class GClass1897
{
	// Token: 0x06007F55 RID: 32597 RVA: 0x00473A74 File Offset: 0x00471C74
	public void CalculateFrom(Vector3 origin, Vector3 forward)
	{
		GClass1897.Struct302 @struct = new GClass1897.Struct302
		{
			Frontier = new HashSet<GClass1897.GStruct176>(),
			Checked = new HashSet<GClass1897.GStruct176>(),
			Buffer = new HashSet<GClass1897.GStruct176>()
		};
		@struct.Frontier.Add(new GClass1897.GStruct176(origin, 0.5f, 0));
		for (int i = 0; i < GClass1897.Iterations; i++)
		{
			@struct.Proceed();
		}
		if (@struct.Checked.Count <= 0)
		{
			return;
		}
		this.HashSet_0.Clear();
		foreach (GClass1897.GStruct176 gstruct in @struct.Checked)
		{
			this.HashSet_0.Add(new GClass1897.GStruct176(gstruct.Position, 1f, gstruct.StepsTo));
		}
		ThermobaricRenderer.Instance.Push(this.HashSet_0, origin, forward);
	}

	// Token: 0x04006BAA RID: 27562
	public static GClass1897 Instance = new GClass1897();

	// Token: 0x04006BAB RID: 27563
	[NonSerialized]
	public const float Float_0 = 0.5f;

	// Token: 0x04006BAC RID: 27564
	[NonSerialized]
	public const float Float_1 = 1f;

	// Token: 0x04006BAD RID: 27565
	public static int Iterations = 30;

	// Token: 0x04006BAE RID: 27566
	public static int CellsLimit = 2000;

	// Token: 0x04006BAF RID: 27567
	[NonSerialized]
	public HashSet<GClass1897.GStruct176> HashSet_0 = new HashSet<GClass1897.GStruct176>();

	// Token: 0x02002957 RID: 10583
	public struct Struct302
	{
		// Token: 0x06012288 RID: 74376 RVA: 0x0067EA4C File Offset: 0x0067CC4C
		public void Proceed()
		{
			if (this.Checked.Count > GClass1897.CellsLimit)
			{
				return;
			}
			this.Buffer.Clear();
			foreach (GClass1897.GStruct176 item in this.Frontier)
			{
				this.Buffer.Add(item);
			}
			this.Frontier.Clear();
			foreach (GClass1897.GStruct176 gstruct in this.Buffer)
			{
				foreach (GClass1897.GStruct176 target in this.method_0(gstruct))
				{
					this.method_1(gstruct, target);
				}
			}
		}

		// Token: 0x06012289 RID: 74377 RVA: 0x0023D7AD File Offset: 0x0023B9AD
		public IEnumerable<GClass1897.GStruct176> method_0(GClass1897.GStruct176 cell)
		{
			Vector3 position = cell.Position;
			float cellSize = cell.CellSize;
			int stepsTo = cell.StepsTo + 1;
			yield return new GClass1897.GStruct176(new Vector3(position.x - 1f * cellSize, position.y, position.z), cellSize, stepsTo);
			yield return new GClass1897.GStruct176(new Vector3(position.x + 1f * cellSize, position.y, position.z), cellSize, stepsTo);
			yield return new GClass1897.GStruct176(new Vector3(position.x, position.y, position.z + 1f * cellSize), cellSize, stepsTo);
			yield return new GClass1897.GStruct176(new Vector3(position.x, position.y, position.z - 1f * cellSize), cellSize, stepsTo);
			yield return new GClass1897.GStruct176(new Vector3(position.x, position.y + 1f * cellSize, position.z), cellSize, stepsTo);
			yield return new GClass1897.GStruct176(new Vector3(position.x, position.y - 1f * cellSize, position.z), cellSize, stepsTo);
			yield break;
		}

		// Token: 0x0601228A RID: 74378 RVA: 0x0023D7C9 File Offset: 0x0023B9C9
		public void method_1(GClass1897.GStruct176 origin, GClass1897.GStruct176 target)
		{
			if (this.Checked.Contains(target))
			{
				return;
			}
			if (!this.method_2(origin, target))
			{
				return;
			}
			this.Checked.Add(target);
			this.Frontier.Add(target);
		}

		// Token: 0x0601228B RID: 74379 RVA: 0x0067EB4C File Offset: 0x0067CD4C
		public bool method_2(GClass1897.GStruct176 from, GClass1897.GStruct176 to)
		{
			LayerMask highPolyWithTerrainMask = LayerMaskClass.HighPolyWithTerrainMask;
			RaycastHit raycastHit;
			return !Physics.Raycast(from.Position, to.Position - from.Position, out raycastHit, from.CellSize * 2f, highPolyWithTerrainMask, QueryTriggerInteraction.Collide);
		}

		// Token: 0x0400ECD9 RID: 60633
		public HashSet<GClass1897.GStruct176> Frontier;

		// Token: 0x0400ECDA RID: 60634
		public HashSet<GClass1897.GStruct176> Checked;

		// Token: 0x0400ECDB RID: 60635
		public HashSet<GClass1897.GStruct176> Buffer;
	}

	// Token: 0x02002958 RID: 10584
	public struct GStruct176 : IEquatable<GClass1897.GStruct176>
	{
		// Token: 0x0601228C RID: 74380 RVA: 0x0023D7FF File Offset: 0x0023B9FF
		public GStruct176(Vector3 position, float cellSize, int stepsTo)
		{
			this.Position = position;
			this.CellSize = cellSize;
			this.StepsTo = stepsTo;
			this.NoWay = false;
		}

		// Token: 0x0601228D RID: 74381 RVA: 0x0023D81D File Offset: 0x0023BA1D
		public static int smethod_0(float f)
		{
			return (int)((double)f + 16384.0) - 16384;
		}

		// Token: 0x0601228E RID: 74382 RVA: 0x0067EB94 File Offset: 0x0067CD94
		public override int GetHashCode()
		{
			return GClass1897.GStruct176.smethod_0(this.Position.x / this.CellSize) * 73856093 ^ GClass1897.GStruct176.smethod_0(this.Position.y / this.CellSize) * 19349663 ^ GClass1897.GStruct176.smethod_0(this.Position.z / this.CellSize) * 83492791;
		}

		// Token: 0x0601228F RID: 74383 RVA: 0x0067EBFC File Offset: 0x0067CDFC
		public bool Equals(GClass1897.GStruct176 other)
		{
			return this.GetHashCode().Equals(other.GetHashCode());
		}

		// Token: 0x06012290 RID: 74384 RVA: 0x0067EC2C File Offset: 0x0067CE2C
		public override bool Equals(object obj)
		{
			if (obj is GClass1897.GStruct176)
			{
				GClass1897.GStruct176 other = (GClass1897.GStruct176)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0400ECDC RID: 60636
		public bool NoWay;

		// Token: 0x0400ECDD RID: 60637
		public Vector3 Position;

		// Token: 0x0400ECDE RID: 60638
		public float CellSize;

		// Token: 0x0400ECDF RID: 60639
		public int StepsTo;

		// Token: 0x0400ECE0 RID: 60640
		[NonSerialized]
		public const int Int_0 = 16384;

		// Token: 0x0400ECE1 RID: 60641
		[NonSerialized]
		public const double Double_0 = 16384.0;
	}
}
