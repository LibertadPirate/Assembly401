using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EC7 RID: 7879
	public class SkillClassIcon : UIElement
	{
		// Token: 0x0600F2AF RID: 62127 RVA: 0x0021B14B File Offset: 0x0021934B
		public void Set(ESkillClass skillClass)
		{
			this._background.color = SkillClassIcon.dictionary_0[skillClass];
			this._symbol.text = SkillClassIcon.dictionary_1[skillClass];
		}

		// Token: 0x0400B96F RID: 47471
		[SerializeField]
		private Image _background;

		// Token: 0x0400B970 RID: 47472
		[SerializeField]
		private CustomTextMeshProUGUI _symbol;

		// Token: 0x0400B971 RID: 47473
		private static readonly Dictionary<ESkillClass, Color> dictionary_0 = new Dictionary<ESkillClass, Color>
		{
			{
				ESkillClass.Physical,
				new Color32(103, 177, 184, byte.MaxValue)
			},
			{
				ESkillClass.Combat,
				new Color32(184, 87, 57, byte.MaxValue)
			},
			{
				ESkillClass.Mental,
				new Color32(220, 215, 185, byte.MaxValue)
			},
			{
				ESkillClass.Special,
				new Color32(184, 156, 71, byte.MaxValue)
			},
			{
				ESkillClass.Practical,
				new Color32(175, 220, 169, byte.MaxValue)
			}
		};

		// Token: 0x0400B972 RID: 47474
		private static readonly Dictionary<ESkillClass, string> dictionary_1 = new Dictionary<ESkillClass, string>
		{
			{
				ESkillClass.Physical,
				"Ph"
			},
			{
				ESkillClass.Combat,
				"C"
			},
			{
				ESkillClass.Mental,
				"M"
			},
			{
				ESkillClass.Special,
				"S"
			},
			{
				ESkillClass.Practical,
				"P"
			}
		};
	}
}
