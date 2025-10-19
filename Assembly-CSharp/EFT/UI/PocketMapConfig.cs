using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EBB RID: 7867
	[CreateAssetMenu(fileName = "New PocketMapConfig", menuName = "Scriptable objects/PocketMapConfig")]
	public class PocketMapConfig : ScriptableObject
	{
		// Token: 0x0600F270 RID: 62064 RVA: 0x005DB7F0 File Offset: 0x005D99F0
		public Texture GetTexture(int x, int y, int scale)
		{
			for (int i = 0; i < this.Tiles.Length; i++)
			{
				PocketMapConfig.TileInfo tileInfo = this.Tiles[i];
				if (tileInfo.X == x && tileInfo.Y == y && tileInfo.Scale == scale)
				{
					return tileInfo.Tile;
				}
			}
			return null;
		}

		// Token: 0x0600F271 RID: 62065 RVA: 0x005DB844 File Offset: 0x005D9A44
		public void ConvertTexturesToTiles()
		{
			List<PocketMapConfig.TileInfo> list = new List<PocketMapConfig.TileInfo>();
			for (int i = 0; i < this.Textures.Length; i++)
			{
				Texture texture = this.Textures[i];
				string[] array = texture.name.Replace("map_tile_", string.Empty).Replace("x", "_").Split('_', StringSplitOptions.None);
				int num = Convert.ToInt32(array[2]);
				if (num == this.ScalePreset)
				{
					list.Add(new PocketMapConfig.TileInfo
					{
						Tile = texture,
						X = Convert.ToInt32(array[0]),
						Y = Convert.ToInt32(array[1]),
						Scale = num
					});
				}
			}
			this.Tiles = list.ToArray();
			this.Textures = new Texture[0];
		}

		// Token: 0x0400B93A RID: 47418
		public int ScalePreset;

		// Token: 0x0400B93B RID: 47419
		public Texture[] Textures;

		// Token: 0x0400B93C RID: 47420
		public PocketMapConfig.TileInfo[] Tiles;

		// Token: 0x020035B1 RID: 13745
		[Serializable]
		public struct TileInfo
		{
			// Token: 0x04011ACD RID: 72397
			public Texture Tile;

			// Token: 0x04011ACE RID: 72398
			public int X;

			// Token: 0x04011ACF RID: 72399
			public int Y;

			// Token: 0x04011AD0 RID: 72400
			public int Scale;
		}
	}
}
