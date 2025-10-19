using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DA0 RID: 7584
	[CreateAssetMenu(fileName = "ChatSpecialIconSettings", menuName = "EFT/Create ChatSpecialIconSettings object", order = 0)]
	public class ChatSpecialIconSettings : ScriptableObject
	{
		// Token: 0x0600E83E RID: 59454 RVA: 0x005B23A0 File Offset: 0x005B05A0
		public ChatSpecialIconSettings.IconsData GetDataByMemberCategory(EMemberCategory category)
		{
			ChatSpecialIconSettings.Class2778 @class = new ChatSpecialIconSettings.Class2778();
			this.sortedList_0.Clear();
			foreach (EMemberCategory value in ChatSpecialIconSettings.ememberCategory_0)
			{
				if (category.Is(value))
				{
					int num = Array.IndexOf<EMemberCategory>(this.Priority, value);
					if (num >= 0)
					{
						this.sortedList_0.Add(num, value);
					}
				}
			}
			@class.targetCategory = ((this.sortedList_0.Count > 0) ? this.sortedList_0.Values[0] : category);
			return this.IconsSettings.SingleOrDefault(new Func<ChatSpecialIconSettings.IconsData, bool>(@class.method_0));
		}

		// Token: 0x0600E83F RID: 59455 RVA: 0x005B2440 File Offset: 0x005B0640
		public static int GetAtlasIconId(EMemberCategory category)
		{
			if (category <= EMemberCategory.Sherpa)
			{
				switch (category)
				{
				case EMemberCategory.Default:
					return 3;
				case EMemberCategory.Developer:
					return 5;
				case EMemberCategory.UniqueId:
					return 2;
				default:
					if (category == EMemberCategory.Sherpa)
					{
						return 0;
					}
					break;
				}
			}
			else
			{
				if (category == EMemberCategory.Emissary)
				{
					return 1;
				}
				if (category == EMemberCategory.Unheard)
				{
					return 4;
				}
			}
			return 3;
		}

		// Token: 0x0600E840 RID: 59456 RVA: 0x005B2490 File Offset: 0x005B0690
		public PrestigeIconsData GetPrestigeLevelIconData(int prestigeLevel)
		{
			PrestigeIconsData result;
			if (this.PrestigeIcons.TryGetValue(prestigeLevel, out result))
			{
				return result;
			}
			Debug.LogError(string.Format("There is no icon for prestige level {0}", prestigeLevel));
			return null;
		}

		// Token: 0x0400AFDA RID: 45018
		public const string ASSET_NAME = "ChatSpecialIconSettings";

		// Token: 0x0400AFDB RID: 45019
		private static readonly EMemberCategory[] ememberCategory_0 = (EMemberCategory[])Enum.GetValues(typeof(EMemberCategory));

		// Token: 0x0400AFDC RID: 45020
		public EMemberCategory[] Priority;

		// Token: 0x0400AFDD RID: 45021
		public ChatSpecialIconSettings.IconsData[] IconsSettings;

		// Token: 0x0400AFDE RID: 45022
		public PrestigeIconsDataDictionary PrestigeIcons = new PrestigeIconsDataDictionary();

		// Token: 0x0400AFDF RID: 45023
		private readonly SortedList<int, EMemberCategory> sortedList_0 = new SortedList<int, EMemberCategory>();

		// Token: 0x020033EB RID: 13291
		[Serializable]
		public class IconsData
		{
			// Token: 0x040114A0 RID: 70816
			public string Name = "Write name here";

			// Token: 0x040114A1 RID: 70817
			public EMemberCategory Category;

			// Token: 0x040114A2 RID: 70818
			public Sprite IconSprite;

			// Token: 0x040114A3 RID: 70819
			public Color IconColor = Color.white;
		}

		// Token: 0x020033EC RID: 13292
		[CompilerGenerated]
		public class Class2778
		{
			// Token: 0x06014A16 RID: 84502 RVA: 0x0025804C File Offset: 0x0025624C
			public bool method_0(ChatSpecialIconSettings.IconsData t)
			{
				return t.Category == this.targetCategory;
			}

			// Token: 0x040114A4 RID: 70820
			public EMemberCategory targetCategory;
		}
	}
}
