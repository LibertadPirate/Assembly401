using System;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001208 RID: 4616
	public class PhraseSounds : ScriptableObject
	{
		// Token: 0x060090E1 RID: 37089 RVA: 0x001D8FD9 File Offset: 0x001D71D9
		public bool TryGetVoice(string voice, out TagBank[] result)
		{
			result = this.method_0(voice);
			return result != null;
		}

		// Token: 0x060090E2 RID: 37090 RVA: 0x004AFE54 File Offset: 0x004AE054
		public TagBank[] GetVoice(string voice, EPlayerSide side)
		{
			TagBank[] array = this.method_0(voice);
			if (array == null)
			{
				Debug.LogError("Cannot find voice banks for " + voice);
				return this.method_0((side == EPlayerSide.Bear) ? "Bear_1" : ((side == EPlayerSide.Usec) ? "Usec_1" : "Scav_1"));
			}
			return array;
		}

		// Token: 0x060090E3 RID: 37091 RVA: 0x004AFEA0 File Offset: 0x004AE0A0
		[CanBeNull]
		public TagBank[] method_0(string voice)
		{
			PhraseSounds.Class1461 @class = new PhraseSounds.Class1461();
			@class.voice = voice;
			Voice voice2 = this.Voices.FirstOrDefault(new Func<Voice, bool>(@class.method_0));
			if (!(voice2 == null))
			{
				return voice2.Banks;
			}
			return null;
		}

		// Token: 0x04007967 RID: 31079
		public Voice[] Voices;

		// Token: 0x02002A8E RID: 10894
		[CompilerGenerated]
		public class Class1461
		{
			// Token: 0x06012A5E RID: 76382 RVA: 0x00242EDD File Offset: 0x002410DD
			public bool method_0(Voice x)
			{
				return x.Name == this.voice;
			}

			// Token: 0x0400F1B8 RID: 61880
			public string voice;
		}
	}
}
