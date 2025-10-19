using System;
using System.Collections.Generic;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021AE RID: 8622
	public class LipSyncDictionary : SerializedDictionary<LipSyncElement>
	{
		// Token: 0x06010BDF RID: 68575 RVA: 0x0063AA00 File Offset: 0x00638C00
		public List<GClass4063> GetKeysWithMinDurations()
		{
			List<GClass4063> list = new List<GClass4063>();
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			foreach (KeyValuePair<string, LipSyncElement> keyValuePair in this._dictionary)
			{
				string text;
				LipSyncElement lipSyncElement;
				keyValuePair.Deconstruct(out text, out lipSyncElement);
				string key = text;
				LipSyncElement lipSyncElement2 = lipSyncElement;
				list.Add(new GClass4063
				{
					key = key,
					duration = lipSyncElement2.bakedData.duration,
					info = lipSyncElement2.info
				});
			}
			return list;
		}
	}
}
