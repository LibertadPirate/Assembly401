using System;
using UnityEngine;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FAB RID: 8107
	public class KillListVictim : UIElement
	{
		// Token: 0x0600FA46 RID: 64070 RVA: 0x005F8410 File Offset: 0x005F6610
		public void Show(GClass2201 victim, bool knownName, int number)
		{
			base.ShowGameObject();
			this._separator.SetActive(number > 1);
			bool flag = victim.Side == EPlayerSide.Savage;
			knownName = (knownName || flag);
			this._number.text = number.ToString();
			this._locationName.text = victim.Location.Localized(null);
			this._timestamp.text = victim.Time.ToString("hh\\:mm\\:ss");
			this._name.text = (knownName ? victim.GetCorrectedNickname() : "???");
			this._level.text = ((!flag) ? (knownName ? victim.Level.ToString() : "?") : "--");
			if (flag)
			{
				this._faction.text = victim.Role.GetScavRoleKey().Localized(EStringCase.Upper);
				this._faction.color = this._scavColor;
			}
			else
			{
				this._faction.text = victim.Side.LocalizedShort(EStringCase.Upper);
				this._faction.color = this._pmcColor;
			}
			string text = (string.IsNullOrEmpty(victim.Weapon) ? "Unknown weapon" : victim.Weapon).Localized(null);
			string text2 = (!victim.Distance.IsZero()) ? (", " + victim.Distance.ToString("0.#") + "UI/ProfileStats/Meters".Localized(null)) : string.Empty;
			this._status.text = ((!knownName) ? "???" : ((victim.BodyPart == EBodyPart.Head) ? string.Concat(new string[]
			{
				"<b>",
				"Headshot".Localized(null),
				"</b> (",
				text,
				text2,
				")"
			}) : string.Concat(new string[]
			{
				"<b>",
				"Killed".Localized(null),
				"</b> (",
				text,
				", ",
				victim.BodyPart.LocalizedShort(EStringCase.Lower),
				text2,
				")"
			})));
		}

		// Token: 0x0400C00F RID: 49167
		private const string string_0 = "Headshot";

		// Token: 0x0400C010 RID: 49168
		private const string string_1 = "Killed";

		// Token: 0x0400C011 RID: 49169
		private const string string_2 = "Unknown weapon";

		// Token: 0x0400C012 RID: 49170
		[SerializeField]
		private CustomTextMeshProUGUI _number;

		// Token: 0x0400C013 RID: 49171
		[SerializeField]
		private CustomTextMeshProUGUI _locationName;

		// Token: 0x0400C014 RID: 49172
		[SerializeField]
		private CustomTextMeshProUGUI _timestamp;

		// Token: 0x0400C015 RID: 49173
		[SerializeField]
		private CustomTextMeshProUGUI _name;

		// Token: 0x0400C016 RID: 49174
		[SerializeField]
		private CustomTextMeshProUGUI _level;

		// Token: 0x0400C017 RID: 49175
		[SerializeField]
		private CustomTextMeshProUGUI _faction;

		// Token: 0x0400C018 RID: 49176
		[SerializeField]
		private CustomTextMeshProUGUI _status;

		// Token: 0x0400C019 RID: 49177
		[SerializeField]
		private GameObject _separator;

		// Token: 0x0400C01A RID: 49178
		[SerializeField]
		private Color _pmcColor;

		// Token: 0x0400C01B RID: 49179
		[SerializeField]
		private Color _scavColor;
	}
}
