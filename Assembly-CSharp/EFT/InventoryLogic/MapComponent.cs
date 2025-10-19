using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x020018E1 RID: 6369
	public class MapComponent : GClass3379
	{
		// Token: 0x17002000 RID: 8192
		// (get) Token: 0x0600C698 RID: 50840 RVA: 0x001FB140 File Offset: 0x001F9340
		public string ConfigPathStr
		{
			get
			{
				return this.Ginterface398_0.ConfigPathStr;
			}
		}

		// Token: 0x17002001 RID: 8193
		// (get) Token: 0x0600C699 RID: 50841 RVA: 0x001FB14D File Offset: 0x001F934D
		public int MaxMarkersCount
		{
			get
			{
				return this.Ginterface398_0.MaxMarkersCount;
			}
		}

		// Token: 0x17002002 RID: 8194
		// (get) Token: 0x0600C69A RID: 50842 RVA: 0x001FB15A File Offset: 0x001F935A
		public float ScaleMin
		{
			get
			{
				return this.Ginterface398_0.ScaleMin;
			}
		}

		// Token: 0x17002003 RID: 8195
		// (get) Token: 0x0600C69B RID: 50843 RVA: 0x001FB167 File Offset: 0x001F9367
		public float ScaleMax
		{
			get
			{
				return this.Ginterface398_0.ScaleMax;
			}
		}

		// Token: 0x0600C69C RID: 50844 RVA: 0x001FB174 File Offset: 0x001F9374
		public MapComponent(Item item, GInterface398 template) : base(item)
		{
			this.Ginterface398_0 = template;
		}

		// Token: 0x0600C69D RID: 50845 RVA: 0x0054F214 File Offset: 0x0054D414
		[CanBeNull]
		public MapMarker GetMarker(int x, int y)
		{
			foreach (MapMarker mapMarker in this.Markers)
			{
				if (mapMarker.X == x && mapMarker.Y == y)
				{
					return mapMarker;
				}
			}
			return null;
		}

		// Token: 0x0600C69E RID: 50846 RVA: 0x0054F27C File Offset: 0x0054D47C
		public GStruct154<GClass3438> CreateMarker(MapMarker marker, bool simulate)
		{
			if (this.Markers.Count + 1 >= this.MaxMarkersCount)
			{
				return new GClass1522("cannot add new marker: map limit reached");
			}
			if (!simulate)
			{
				this.Markers.Add(marker);
			}
			return new GClass3438(this, marker);
		}

		// Token: 0x0600C69F RID: 50847 RVA: 0x0054F2CC File Offset: 0x0054D4CC
		public GStruct154<GClass3440> DeleteMarker(int x, int y, bool simulate)
		{
			MapMarker marker = this.GetMarker(x, y);
			if (marker == null)
			{
				return new GClass1522(string.Format("cant find pocket map marker at {0}x{1}", x, y));
			}
			if (!simulate)
			{
				this.Markers.Remove(marker);
			}
			return new GClass3440(this, x, y, marker);
		}

		// Token: 0x0600C6A0 RID: 50848 RVA: 0x0054F324 File Offset: 0x0054D524
		public GStruct154<GClass3439> EditMarker(MapMarker marker, int x, int y, bool simulate)
		{
			MapMarker marker2 = this.GetMarker(x, y);
			if (marker2 == null)
			{
				return new GClass1522(string.Format("cannot find pocket map marker at {0}x{1}", x, y));
			}
			MapMarker originalMarker = simulate ? marker2 : marker2.Clone();
			if (!simulate)
			{
				marker2.CopyFieldsFrom(marker);
			}
			return new GClass3439(this, marker, x, y, originalMarker);
		}

		// Token: 0x04009C33 RID: 39987
		[GAttribute25]
		public List<MapMarker> Markers = new List<MapMarker>();

		// Token: 0x04009C34 RID: 39988
		[NonSerialized]
		public GInterface398 Ginterface398_0;
	}
}
