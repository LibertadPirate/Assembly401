using System;
using System.Collections.Generic;
using UnityEngine;

namespace TerrainStitch
{
	// Token: 0x0200097B RID: 2427
	public class TerrainNeighbours : MonoBehaviour
	{
		// Token: 0x06004FC5 RID: 20421 RVA: 0x001AD090 File Offset: 0x001AB290
		public void Start()
		{
			this.CreateNeighbours();
		}

		// Token: 0x06004FC6 RID: 20422 RVA: 0x003C5110 File Offset: 0x003C3310
		public void CreateNeighbours()
		{
			if (this.dictionary_0 == null)
			{
				this.dictionary_0 = new Dictionary<int[], Terrain>(new GClass1010());
			}
			else
			{
				this.dictionary_0.Clear();
			}
			this.terrain_0 = Terrain.activeTerrains;
			if (this.terrain_0.Length != 0)
			{
				this.firstPosition = new Vector2(this.terrain_0[0].transform.position.x, this.terrain_0[0].transform.position.z);
				int num = (int)this.terrain_0[0].terrainData.size.x;
				int num2 = (int)this.terrain_0[0].terrainData.size.z;
				foreach (Terrain terrain in this.terrain_0)
				{
					int[] key = new int[]
					{
						Mathf.RoundToInt((terrain.transform.position.x - this.firstPosition.x) / (float)num),
						Mathf.RoundToInt((terrain.transform.position.z - this.firstPosition.y) / (float)num2)
					};
					this.dictionary_0.Add(key, terrain);
				}
				foreach (KeyValuePair<int[], Terrain> keyValuePair in this.dictionary_0)
				{
					int[] key2 = keyValuePair.Key;
					Terrain top = null;
					Terrain left = null;
					Terrain right = null;
					Terrain bottom = null;
					this.dictionary_0.TryGetValue(new int[]
					{
						key2[0],
						key2[1] + 1
					}, out top);
					this.dictionary_0.TryGetValue(new int[]
					{
						key2[0] - 1,
						key2[1]
					}, out left);
					this.dictionary_0.TryGetValue(new int[]
					{
						key2[0] + 1,
						key2[1]
					}, out right);
					this.dictionary_0.TryGetValue(new int[]
					{
						key2[0],
						key2[1] - 1
					}, out bottom);
					keyValuePair.Value.SetNeighbors(left, top, right, bottom);
					keyValuePair.Value.Flush();
				}
			}
		}

		// Token: 0x04004625 RID: 17957
		private Terrain[] terrain_0;

		// Token: 0x04004626 RID: 17958
		private Dictionary<int[], Terrain> dictionary_0;

		// Token: 0x04004627 RID: 17959
		public Vector2 firstPosition;
	}
}
