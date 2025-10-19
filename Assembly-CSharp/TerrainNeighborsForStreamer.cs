using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000962 RID: 2402
[RequireComponent(typeof(Terrain))]
public class TerrainNeighborsForStreamer : MonoBehaviour
{
	// Token: 0x17000B84 RID: 2948
	// (get) Token: 0x06004E25 RID: 20005 RVA: 0x001AC24F File Offset: 0x001AA44F
	// (set) Token: 0x06004E24 RID: 20004 RVA: 0x001AC246 File Offset: 0x001AA446
	public Terrain Left { get; set; }

	// Token: 0x17000B85 RID: 2949
	// (get) Token: 0x06004E27 RID: 20007 RVA: 0x001AC260 File Offset: 0x001AA460
	// (set) Token: 0x06004E26 RID: 20006 RVA: 0x001AC257 File Offset: 0x001AA457
	public Terrain Right { get; set; }

	// Token: 0x17000B86 RID: 2950
	// (get) Token: 0x06004E29 RID: 20009 RVA: 0x001AC271 File Offset: 0x001AA471
	// (set) Token: 0x06004E28 RID: 20008 RVA: 0x001AC268 File Offset: 0x001AA468
	public Terrain Top { get; set; }

	// Token: 0x17000B87 RID: 2951
	// (get) Token: 0x06004E2B RID: 20011 RVA: 0x001AC282 File Offset: 0x001AA482
	// (set) Token: 0x06004E2A RID: 20010 RVA: 0x001AC279 File Offset: 0x001AA479
	public Terrain Bottom { get; set; }

	// Token: 0x06004E2C RID: 20012 RVA: 0x001AC28A File Offset: 0x001AA48A
	public void Awake()
	{
		if (TerrainNeighborsForStreamer.terrainNeighborsForStreamer_0 == null)
		{
			TerrainNeighborsForStreamer.terrainNeighborsForStreamer_0 = new TerrainNeighborsForStreamer[this.ArrayWidth, this.ArrayHeight];
		}
		this.terrain_4 = base.GetComponent<Terrain>();
		this.method_0(false);
	}

	// Token: 0x06004E2D RID: 20013 RVA: 0x001AC2BC File Offset: 0x001AA4BC
	public void OnDestroy()
	{
		this.method_0(true);
	}

	// Token: 0x06004E2E RID: 20014 RVA: 0x003B74F8 File Offset: 0x003B56F8
	public void method_0(bool remove)
	{
		TerrainNeighborsForStreamer.terrainNeighborsForStreamer_0[this.X, this.Y] = (remove ? null : this);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer = this.method_1(this.X - 1, this.Y);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer2 = this.method_1(this.X + 1, this.Y);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer3 = this.method_1(this.X, this.Y + 1);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer4 = this.method_1(this.X, this.Y - 1);
		Terrain terrain = remove ? null : this.terrain_4;
		if (terrainNeighborsForStreamer != null)
		{
			terrainNeighborsForStreamer.Right = terrain;
			terrainNeighborsForStreamer.UpdateNeighbors();
			this.Left = terrainNeighborsForStreamer.terrain_4;
		}
		if (terrainNeighborsForStreamer2 != null)
		{
			terrainNeighborsForStreamer2.Left = terrain;
			terrainNeighborsForStreamer2.UpdateNeighbors();
			this.Right = terrainNeighborsForStreamer2.terrain_4;
		}
		if (terrainNeighborsForStreamer3 != null)
		{
			terrainNeighborsForStreamer3.Bottom = terrain;
			terrainNeighborsForStreamer3.UpdateNeighbors();
			this.Top = terrainNeighborsForStreamer3.terrain_4;
		}
		if (terrainNeighborsForStreamer4 != null)
		{
			terrainNeighborsForStreamer4.Top = terrain;
			terrainNeighborsForStreamer4.UpdateNeighbors();
			this.Bottom = terrainNeighborsForStreamer4.terrain_4;
		}
		if (!remove)
		{
			this.UpdateNeighbors();
		}
	}

	// Token: 0x06004E2F RID: 20015 RVA: 0x001AC2C5 File Offset: 0x001AA4C5
	public TerrainNeighborsForStreamer method_1(int x, int y)
	{
		if (x >= 0 && y >= 0 && x < this.ArrayWidth && y < this.ArrayHeight)
		{
			return TerrainNeighborsForStreamer.terrainNeighborsForStreamer_0[x, y];
		}
		return null;
	}

	// Token: 0x06004E30 RID: 20016 RVA: 0x001AC2EF File Offset: 0x001AA4EF
	public void UpdateNeighbors()
	{
		this.terrain_4.SetNeighbors(this.Left, this.Top, this.Right, this.Bottom);
	}

	// Token: 0x0400451A RID: 17690
	public int X;

	// Token: 0x0400451B RID: 17691
	public int Y;

	// Token: 0x0400451C RID: 17692
	public int ArrayWidth;

	// Token: 0x0400451D RID: 17693
	public int ArrayHeight;

	// Token: 0x0400451E RID: 17694
	[CompilerGenerated]
	private Terrain terrain_0;

	// Token: 0x0400451F RID: 17695
	[CompilerGenerated]
	private Terrain terrain_1;

	// Token: 0x04004520 RID: 17696
	[CompilerGenerated]
	private Terrain terrain_2;

	// Token: 0x04004521 RID: 17697
	[CompilerGenerated]
	private Terrain terrain_3;

	// Token: 0x04004522 RID: 17698
	private Terrain terrain_4;

	// Token: 0x04004523 RID: 17699
	private static TerrainNeighborsForStreamer[,] terrainNeighborsForStreamer_0;
}
