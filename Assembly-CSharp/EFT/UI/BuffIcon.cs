using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EA0 RID: 7840
	public class BuffIcon : BuffThumb, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F1BF RID: 61887 RVA: 0x0021A5A6 File Offset: 0x002187A6
		[CanBeNull]
		public static Sprite smethod_0(SkillManager.SkillBuffAbstractClass buff)
		{
			if (buff.Id == EBuffId.None)
			{
				return null;
			}
			return EFTHardSettings.Instance.StaticIcons.BuffIdSprites.GetValueOrDefault(buff.Id);
		}

		// Token: 0x0600F1C0 RID: 61888 RVA: 0x005D878C File Offset: 0x005D698C
		public static string GetBuffDescription(SkillManager.SkillBuffAbstractClass buff)
		{
			string text = buff.Id.ToString().Localized(null).Replace("[", "<color=#54c1ff>").Replace("]", "</color>");
			if (text.Contains("{0"))
			{
				return string.Format(text, buff.ValueObj);
			}
			return text;
		}

		// Token: 0x0600F1C1 RID: 61889 RVA: 0x0021A5CC File Offset: 0x002187CC
		public void Show(SkillManager.SkillBuffAbstractClass buff, SkillClass skill)
		{
			this.Buff = buff;
			this.Skill = skill;
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this._icon.sprite = BuffIcon.smethod_0(buff);
			this.UpdateBuff();
		}

		// Token: 0x0600F1C2 RID: 61890 RVA: 0x005D87EC File Offset: 0x005D69EC
		public void UpdateBuff()
		{
			bool isEliteLevel = this.Skill.IsEliteLevel;
			bool flag = this.Buff.BuffType > SkillManager.EBuffType.Simple && isEliteLevel;
			this._background.sprite = (flag ? this._eliteBackgroundSprite : this._normalBackgroundSprite);
		}

		// Token: 0x0600F1C3 RID: 61891 RVA: 0x005D8834 File Offset: 0x005D6A34
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			bool flag = this.Buff.BuffType != SkillManager.EBuffType.Simple && this.Skill.IsEliteLevel;
			this.simpleTooltip_0.Show((flag ? "<color=#c78b2c>ELITE</color> " : "") + BuffIcon.GetBuffDescription(this.Buff), null, 0f, null);
		}

		// Token: 0x0600F1C4 RID: 61892 RVA: 0x0021A603 File Offset: 0x00218803
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x0400B858 RID: 47192
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B859 RID: 47193
		[SerializeField]
		private Image _background;

		// Token: 0x0400B85A RID: 47194
		[SerializeField]
		private Sprite _normalBackgroundSprite;

		// Token: 0x0400B85B RID: 47195
		[SerializeField]
		private Sprite _eliteBackgroundSprite;

		// Token: 0x0400B85C RID: 47196
		private SimpleTooltip simpleTooltip_0;
	}
}
