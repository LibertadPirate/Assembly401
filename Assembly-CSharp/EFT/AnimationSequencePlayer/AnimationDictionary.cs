using System;
using System.Collections.Generic;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021AA RID: 8618
	public class AnimationDictionary : SerializedDictionary<AnimationElement>
	{
		// Token: 0x06010BDA RID: 68570 RVA: 0x0063A960 File Offset: 0x00638B60
		public List<GClass4063> GetKeysWithMinDurations()
		{
			List<GClass4063> list = new List<GClass4063>();
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			foreach (KeyValuePair<string, AnimationElement> keyValuePair in this._dictionary)
			{
				string text;
				AnimationElement animationElement;
				keyValuePair.Deconstruct(out text, out animationElement);
				string key = text;
				AnimationElement animationElement2 = animationElement;
				list.Add(new GClass4063
				{
					key = key,
					duration = animationElement2.minDuration,
					info = animationElement2.info
				});
			}
			return list;
		}
	}
}
