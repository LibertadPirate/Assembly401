using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F30 RID: 7984
	[Serializable]
	public class ColorMap
	{
		// Token: 0x1700294B RID: 10571
		public Color this[string key]
		{
			get
			{
				foreach (ColorMap.Data data in this._items)
				{
					if (data.Id == key)
					{
						return data.Item;
					}
				}
				return Color.black;
			}
		}

		// Token: 0x1700294C RID: 10572
		public Color this[Enum key]
		{
			get
			{
				return this[key.ToString()];
			}
		}

		// Token: 0x0600F621 RID: 63009 RVA: 0x0021DD42 File Offset: 0x0021BF42
		public ColorMap(ColorMap.Data[] items)
		{
			this._items = items;
		}

		// Token: 0x0400BCD2 RID: 48338
		[SerializeField]
		public ColorMap.Data[] _items;

		// Token: 0x0200364B RID: 13899
		[Serializable]
		public class Data
		{
			// Token: 0x060150EB RID: 86251 RVA: 0x0025CD4E File Offset: 0x0025AF4E
			public Data(string id, Color color)
			{
				this.Id = id;
				this.Item = color;
			}

			// Token: 0x04011CDE RID: 72926
			public string Id;

			// Token: 0x04011CDF RID: 72927
			public Color Item;
		}
	}
}
