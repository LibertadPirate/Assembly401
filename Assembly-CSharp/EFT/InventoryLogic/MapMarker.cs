using System;

namespace EFT.InventoryLogic
{
	// Token: 0x020018E3 RID: 6371
	[GAttribute29]
	[Serializable]
	public class MapMarker
	{
		// Token: 0x0600C6A1 RID: 50849 RVA: 0x001FB18F File Offset: 0x001F938F
		public MapMarker()
		{
		}

		// Token: 0x0600C6A2 RID: 50850 RVA: 0x001FB197 File Offset: 0x001F9397
		public MapMarker(MapMarkerType type, int x, int y, string note)
		{
			this.Type = type;
			this.X = x;
			this.Y = y;
			this.Note = note;
		}

		// Token: 0x0600C6A3 RID: 50851 RVA: 0x001FB1BC File Offset: 0x001F93BC
		public void CopyFieldsFrom(MapMarker marker)
		{
			this.Type = marker.Type;
			this.X = marker.X;
			this.Y = marker.Y;
			this.Note = marker.Note;
		}

		// Token: 0x04009C3A RID: 39994
		public MapMarkerType Type;

		// Token: 0x04009C3B RID: 39995
		public int X;

		// Token: 0x04009C3C RID: 39996
		public int Y;

		// Token: 0x04009C3D RID: 39997
		public string Note;

		// Token: 0x04009C3E RID: 39998
		[NonSerialized]
		public const int CHARACTER_LIMIT = 75;
	}
}
