using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001ECD RID: 7885
	public class SkillRequirementIcon : UIElement
	{
		// Token: 0x0600F2C7 RID: 62151 RVA: 0x0021B2D1 File Offset: 0x002194D1
		public void Awake()
		{
			HoverTrigger orAddComponent = this._icon.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_0;
			orAddComponent.OnHoverEnd += this.method_1;
		}

		// Token: 0x0600F2C8 RID: 62152 RVA: 0x005DD3F0 File Offset: 0x005DB5F0
		public void Show(SkillClass skill, Action<bool, PointerEventData> onHover)
		{
			base.ShowGameObject();
			this.action_0 = onHover;
			this.skillClass = skill;
			this._icon.sprite = SkillRequirementIcon.smethod_0(skill);
			this.UI.BindEvent(skill.SkillLevelChanged, new Action(this.method_2));
		}

		// Token: 0x0600F2C9 RID: 62153 RVA: 0x0021B306 File Offset: 0x00219506
		[CanBeNull]
		public static Sprite smethod_0(SkillClass skill)
		{
			return EFTHardSettings.Instance.StaticIcons.SkillIdSprites.GetValueOrDefault(skill.Id);
		}

		// Token: 0x0600F2CB RID: 62155 RVA: 0x0021B347 File Offset: 0x00219547
		[CompilerGenerated]
		public void method_0(PointerEventData eventData)
		{
			this.action_0(true, eventData);
		}

		// Token: 0x0600F2CC RID: 62156 RVA: 0x0021B356 File Offset: 0x00219556
		[CompilerGenerated]
		public void method_1(PointerEventData eventData)
		{
			this.action_0(false, eventData);
		}

		// Token: 0x0600F2CD RID: 62157 RVA: 0x005DD440 File Offset: 0x005DB640
		[CompilerGenerated]
		public void method_2()
		{
			bool isEliteLevel = this.skillClass.IsEliteLevel;
			this._border.color = (isEliteLevel ? this.color_0 : Color.white);
			this._levelPanel.SetLevel(this.skillClass);
		}

		// Token: 0x0400B998 RID: 47512
		[SerializeField]
		private Image _border;

		// Token: 0x0400B999 RID: 47513
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B99A RID: 47514
		[SerializeField]
		private SkillLevelPanel _levelPanel;

		// Token: 0x0400B99B RID: 47515
		private SkillClass skillClass;

		// Token: 0x0400B99C RID: 47516
		private Action<bool, PointerEventData> action_0;

		// Token: 0x0400B99D RID: 47517
		private readonly Color color_0 = new Color32(183, 112, 0, byte.MaxValue);
	}
}
